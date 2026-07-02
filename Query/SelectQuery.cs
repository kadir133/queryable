using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Enovis.ELiteORM.Contracts;
using Enovis.ELiteORM.Enums;
using Enovis.Extensions;

namespace Enovis.ELiteORM.Query
{
    internal class SelectQuery<T> : BaseQuery<T> where T : IEntityObject
    {
        private readonly SelectExpressionVisitor selectorConverter;
        private readonly ExpressionConverter conditionConverter;

        public LambdaExpression SelectExpression { get; set; }
        public LambdaExpression WhereExpression { get; set; }
        public LambdaExpression GroupByExpression { get; set; }
        public LambdaExpression OrderByExpression { get; set; }
        public LambdaExpression OrderByDescendingExpression { get; set; }
        public LambdaExpression Max { get; set; }
        public LambdaExpression Min { get; set; }

        public bool GetFirst { get; set; }
        public bool GetLast { get; set; }
        public bool Distinct { get; set; }

        public List<Join> Joins { get; set; }

        string select;
        string joins;
        string where;
        string orderByAsc;
        string orderByDesc;
        string orderBy;
        string groupBy;

        string query;

        public string Query
        {
            get
            {
                CreateQuery();
                return query;
            }
        }

        public SelectQuery()
        {
            Joins = new List<Join>();
            selectorConverter = new SelectExpressionVisitor();
            conditionConverter = new ExpressionConverter();
        }

        protected void CreateQuery()
        {
            if (Min != null || Max != null)
            {
                var columnName = FindField((PropertyInfo)(Min ?? Max).GetMembers().First()).ColumnName;
                select = (Min != null ? "Min" : "Max") + "(" + columnName + ") as " + columnName;
            }
            else
            {
                if (SelectExpression != null)
                    select = selectorConverter.VisitSelect(SelectExpression, Joins.Any());
                else
                    select = (Alias != "" ? Alias + "." : "") + string.Join(", " + (Alias != "" ? Alias + "." : ""), fields.Select(a => a.Value.ColumnName));

                if (GetFirst || GetLast)
                {
                    //if (OrderByExpression == null && OrderByDescendingExpression == null)
                    //{
                    //    var prefix = getFirst ? "ASC" : "DESC";
                    //    var idendities = string.Join(",", fields.Where(a => a.Value.AccessType.HasFlag(FieldAccessType.Idendity)).Select(a => a.Value.ColumnName + " " + prefix).ToArray());
                    //    //select = select + ", ROW_NUMBER() OVER (ORDER BY " + idendities + ") AS rowNumber";
                    //    orderBy = idendities;
                    //}
                    //else
                    //{
                    select = "Top 1 " + select;
                    //}
                }
                else if (Distinct)
                    select = "distinct " + select;
            }

            joins = string.Join(" \r\n", Joins.Select(a => (a.JoinType == JoinType.Inner ? "INNER" : "LEFT") + " JOIN " + a.SQLTable?.TableName + " " + a.SQLTable.Alias + a.AliasIndex + " WITH(NOLOCK) ON " + conditionConverter.Convert(a.On, true).ToString()));

            where = conditionConverter.Convert(WhereExpression, Joins.Any()).ToString();

            groupBy = GroupByExpression != null ? string.Join(", ", GroupByExpression.GetMembers().Select(a => FindField((PropertyInfo)a).ColumnName)) : "";

            if (OrderByExpression == null && OrderByDescendingExpression == null && (GetFirst || GetLast))
            {
                var mode = GetFirst ? "ASC" : "DESC";
                orderBy = string.Join(",", fields.Where(a => a.Value.AccessType.HasFlag(FieldAccessType.Idendity)).Select(a => a.Value.ColumnName + " " + mode).ToArray());
                //select = select + ", ROW_NUMBER() OVER (ORDER BY " + idendities + ") AS rowNumber";
            }
            else
            {
                orderByAsc = OrderByExpression == null ? "" : selectorConverter.VisitSelect(OrderByExpression, Joins.Any()).Replace(",", " ASC, ") + " ASC ";
                orderByDesc = OrderByDescendingExpression == null ? "" : selectorConverter.VisitSelect(OrderByDescendingExpression, Joins.Any()).Replace(",", " DESC, ") + " DESC ";

                orderBy = orderByAsc;
                orderBy += orderByDesc != "" ? ((orderBy != "" ? ", " : "") + orderByDesc) : "";
            }

            //if ((getFirst || getLast) && OrderByExpression == null && OrderByDescendingExpression == null)
            //    Query = "WITH rows AS (SELECT " + select + " FROM " + TableName + " WITH(NOLOCK)" + where + ") SELECT * FROM rows WHERE rowNumber = 1 " + orderBy;
            //else
            query = $"SELECT {select} \r\nFROM {TableName}";
            if (Alias != "")
                query += $" {Alias}";
            query += " WITH(NOLOCK)";
            if (joins != "")
                query += $" \r\n{joins}";
            if (where != "")
                query += $" \r\nWHERE {where}";
            if (groupBy != "")
                query += $" \r\nGROUP BY {groupBy}";
            if (orderBy != "")
                query += $" \r\nORDER BY {orderBy}";
        }

        public void AddJoin<TJoin>(LambdaExpression on, JoinType joinType = JoinType.Inner, string aliasIndex = "") where TJoin : IEntityObject
        {
            Joins.Add(new Join { JoinType = joinType, JoinClass = typeof(TJoin), On = on, AliasIndex = aliasIndex });
        }

        public string GetQuery()
        {
            try
            {
                return Query;
            }
            finally
            {
                Clear();
            }
        }

        public void Clear()
        {
            Joins.Clear();
            SelectExpression = null;
            WhereExpression = null;
            GroupByExpression = null;
            OrderByExpression = null;
            OrderByDescendingExpression = null;
            Max = null;
            Min = null;
            GetFirst = false;
            GetLast = false;
            Distinct = false;
            CreateQuery();
        }

        public static implicit operator string(SelectQuery<T> selectQuery)
        {
            var query = selectQuery.Query;
            selectQuery.Clear();
            return query;
        }
    }
}
