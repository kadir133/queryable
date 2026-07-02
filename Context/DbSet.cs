using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Enovis.ELiteORM.Attributes;
using Enovis.ELiteORM.Contracts;
using Enovis.ELiteORM.Enums;
using Enovis.ELiteORM.Query;
using Enovis.ELiteORM.Queryable;
using Enovis.ELiteORM.Utilities;
using Enovis.Extensions;

namespace Enovis.ELiteORM.Context
{
    public sealed partial class DbSet<T> : IDbSet<T>, Queryable.IQueryable<T> where T : class, IEntityObject, new()
    {
        public DbSet()
        {
            sqlTable = typeof(T).GetCustomAttribute<SQLTableAttribute>();
            createQuery = new CreateQuery<T>();
            SelectQuery = new SelectQuery<T>();
            EntityDatabase = sqlTable?.DatabaseKey ?? "master";
            UseDateReader = sqlTable?.UseDateReader ?? false;
        }

        private readonly ExpressionConverter converter = new ExpressionConverter();

        const string update = "UPDATE {0} SET {1} ";
        const string delete = "DELETE {0} WHERE {1}";
        private readonly SQLTableAttribute sqlTable;
        private readonly CreateQuery<T> createQuery;
        internal SelectQuery<T> SelectQuery;

        public string EntityDatabase { get; }
        public bool UseDateReader { get; }

        public Action<List<T>> OnCreateCallBack { get; set; }
        public Action OnDeleteCallBack { get; set; }
        public Action<Expression<Func<T, bool>>> OnDeleteCallBackWithExpression { get; set; }
        public Action<Func<T, bool>, List<Tuple<MemberInfo, object>>> OnUpdateCallBack { get; set; }

        string QueryofDeleting(T entity)
        {
            CheckTableDeletable();
            var idendities = EntityConverter.GetColumns<T>(a => a.AccessType.HasFlag(FieldAccessType.Idendity));
            string where = string.Join(" AND ", idendities.Select(a => a.Value.ColumnName + "=" + a.Key.GetValue(entity).ToSqlValue((int)a.Value.ValueType)));

            return string.Format(delete, sqlTable.TableName, where);
        }

        string QueryofDeleting(string where)
        {
            CheckTableDeletable();
            return string.Format(delete, sqlTable.TableName, where.Replace("WHERE", ""));
        }

        public void Create(T entity)
        {
            createQuery.SetEntity(entity);
            string query = createQuery.ToString();

            if (query.IsNullOrEmpty())
                throw new Exception("Kayıt ekleme sorgusu bulunamadı.");

            var conClosed = OnCreateCallBack != null ? (stt) => { if (stt) OnCreateCallBack?.Invoke(new List<T> { entity }); } : (Action<bool>)null;
            var output = query.ToLower().Contains("output");
            if (output)
            {
                var value = DBOperations.ExecuteReaderInternal(query, EntityDatabase, conClosed);
                SetOutput(entity, value.Rows[0]);
            }
            else
            {
                DBOperations.ExecuteScalarInternal(query, EntityDatabase, conClosed);
            }
        }

        public void CreateList(List<T> entityList)
        {
            if (entityList.Count == 0) return;

            var conClosed = OnCreateCallBack != null ? (stt) => { if (stt) OnCreateCallBack?.Invoke(entityList); } : (Action<bool>)null;

            //listede binden fazla öge varsa sql server hata veriyor. o yüzden listeyi binerli gruba ayırıp insert ediyorum.
            var group = entityList.Select((a, i) => new { item = a, index = i }).GroupBy(a => a.index / 999).Select(a => a.Select(x => x.item).ToList()).ToList();
            foreach (var list in group)
            {
                createQuery.SetEntity(list);
                var query = createQuery.ToString();
                if (createQuery.Values.Length == 0)
                    throw new Exception("Kayıt ekleme sorgusu bulunamadı.");

                var output = createQuery.Outputs.Any();
                if (output)
                {
                    var value = DBOperations.ExecuteReaderInternal(query, EntityDatabase, conClosed);
                    for (int i = 0; i < list.Count; i++)
                    {
                        SetOutput(list[i], value.Rows[i]);
                    }
                }
                else
                {
                    DBOperations.ExecuteNonQueryInternal(query, EntityDatabase, conClosed);
                }
            }
        }

        private void SetOutput(T entity, DataRow values)
        {
            var outputs = EntityConverter.GetColumns<T>(a => a.AccessType.HasFlag(FieldAccessType.Output));
            if (outputs.Any())
            {
                outputs.ForEach(a =>
                {
                    object value = values[a.Value.ColumnName];
                    if (value.GetType() != a.Key.PropertyType)
                        value = value.ConvertTo(a.Key.PropertyType);
                    a.Key.SetValue(entity, value);
                });
            }
        }

        public void Delete(T entity)
        {
            var query = QueryofDeleting(entity);
            if (query.IsNullOrEmpty())
                throw new Exception("Silme sorgusu bulunamadı.");

            var conClosed = OnDeleteCallBack != null ? (stt) => { if (stt) OnDeleteCallBack.Invoke(); } : (Action<bool>)null;
            DBOperations.ExecuteNonQueryInternal(query, EntityDatabase, conClosed);
        }

        public void DeleteList(List<T> entityList)
        {
            List<string> sqlList = new List<string>(entityList.Count);
            entityList.ForEach(a => sqlList.Add(QueryofDeleting(a)));
            if (sqlList.Any(a => a == null))
                throw new Exception("Silme sorgusu bulunamadı.");

            var conClosed = OnDeleteCallBack != null ? (stt) => { if (stt) OnDeleteCallBack.Invoke(); } : (Action<bool>)null;
            DBOperations.ExecuteNonQueryInternal(sqlList, EntityDatabase, conClosed);
        }

        public void Delete(Expression<Func<T, bool>> deletePredicate)
        {
            if (deletePredicate == null)
                throw new ArgumentNullException(nameof(deletePredicate), "Silmek istediğiniz veriler için şart bildirmelisiniz.");
            var cond = new ExpressionConverter().Convert(deletePredicate).ToString();
            if (cond.IsNullOrEmpty())
                throw new ArgumentNullException(nameof(deletePredicate), "Silme işlemi gerçekleştirilemedi.");
            var query = QueryofDeleting(cond);
            if (query.IsNullOrEmpty())
                throw new Exception("Silme sorgusu bulunamadı.");

            var conClosed = OnDeleteCallBackWithExpression != null ? (stt) => { if (stt) OnDeleteCallBackWithExpression.Invoke(deletePredicate); } : (Action<bool>)null;
            DBOperations.ExecuteNonQueryInternal(query, EntityDatabase, conClosed);
        }

        public void UpdateList(List<T> entityList)
        {
            if (entityList.Count == 0) return;
            //idendity ve updatable olmayanları filtrele. update'i bozar
            var excludes = EntityConverter.GetProperties<T>(a => a == null || (!a.AccessType.HasFlag(FieldAccessType.Updatable) && !a.AccessType.HasFlag(FieldAccessType.Idendity))).Select(x => x.Name).ToList();
            Update(entityList.Select(a => a.CreateExpression(new HashSet<string>(excludes))).ToArray());
        }

        public void Update(T entity)
        {
            //idendity ve updatable olmayanları filtrele. update'i bozar
            var excludes = EntityConverter.GetProperties<T>(a => a == null || (!a.AccessType.HasFlag(FieldAccessType.Updatable) && !a.AccessType.HasFlag(FieldAccessType.Idendity))).Select(x => x.Name).ToList();
            Update(entity.CreateExpression(new HashSet<string>(excludes)));
        }

        public void Update(params Expression<Func<T>>[] updateExpressions)
        {
            List<Tuple<Func<T, bool>, List<Tuple<MemberInfo, object>>>> expressionVisits = new List<Tuple<Func<T, bool>, List<Tuple<MemberInfo, object>>>>();
            List<string> queries = updateExpressions.Select(exp =>
            {
                var visitResult = exp.Visit().Select(a => new { Prop = a.Key, Col = (a.Key as PropertyInfo).GetCustomAttribute<SQLColumnAttribute>(), a.Value });

                var unUptadable = visitResult.Where(a => !((a.Col?.AccessType.HasFlag(FieldAccessType.Updatable) ?? false) || (a.Col?.AccessType.HasFlag(FieldAccessType.Idendity) ?? false))).Select(a => a.Prop.Name).ToArray();
                if (unUptadable.Any())
                    throw new WarningException("Güncellemek istediğiniz entitynin '" + string.Join("', '", unUptadable) + "' " + (unUptadable.Length == 1 ? "alanı" : "alanları") + " güncellenemez.");

                var idSelector = exp.ConvertToPredicate(a => a.GetCustomAttribute<SQLColumnAttribute>()?.AccessType.HasFlag(FieldAccessType.Idendity) ?? false);
                var updates = visitResult.Where(a => a.Col?.AccessType.HasFlag(FieldAccessType.Updatable) ?? false).Select(a => a.Col.GetSQLUpdatePhrase(a.Value)).ToArray();
                var query = string.Format(update, sqlTable.TableName, string.Join(", ", updates)) + (idSelector != null ? "WHERE " + converter.Convert(idSelector) : "");
                if (query.IsNullOrEmpty())
                    throw new Exception("Güncelleme sorgusu bulunamadı.");

                expressionVisits.Add(Tuple.Create(idSelector.Compile(), visitResult.Select(x => Tuple.Create(x.Prop, x.Value)).ToList()));
                return query;
            }).ToList();

            var conClosed = OnUpdateCallBack != null ? (stt) => { if (stt) foreach (var item in expressionVisits) { OnUpdateCallBack.Invoke(item.Item1, item.Item2); } } : (Action<bool>)null;
            DBOperations.ExecuteNonQueryInternal(queries, EntityDatabase, conClosed);
        }

        public void Update(Expression<Func<T, bool>> idSelector, Expression<Func<T>> updateExpression)
        {
            if (updateExpression.IsEmpty()) return;
            var visitResult = updateExpression.Visit().Select(a => new { Prop = a.Key, Col = (a.Key as PropertyInfo).GetCustomAttribute<SQLColumnAttribute>(), a.Value });

            var unUptadable = visitResult.Where(a => !(a.Col?.AccessType.HasFlag(FieldAccessType.Updatable) ?? false)).Select(a => a.Prop.Name).ToArray();
            if (unUptadable.Any())
                throw new WarningException("Güncellemek istediğiniz entitynin '" + string.Join("', '", unUptadable) + "' " + (unUptadable.Length == 1 ? "alanı" : "alanları") + " güncellenemez.");

            var updates = visitResult.Select(a => a.Col.GetSQLUpdatePhrase(a.Value)).ToArray();
            var query = string.Format(update, sqlTable.TableName, string.Join(", ", updates)) + "WHERE " + converter.Convert(idSelector);
            if (query.IsNullOrEmpty())
                throw new Exception("Güncelleme sorgusu bulunamadı.");

            var conClosed = OnUpdateCallBack != null ? (stt) => { if (stt) OnUpdateCallBack.Invoke(idSelector.Compile(), visitResult.Select(x => Tuple.Create(x.Prop, x.Value)).ToList()); } : (Action<bool>)null;
            DBOperations.ExecuteNonQueryInternal(query, EntityDatabase, conClosed);
        }

        public void Update<P>(Expression<Func<T, bool>> idSelector, Expression<Func<T, P>> property, P value)
        {
            UpdateInternal(idSelector, ExpressionExtensions.GetProperty(property), value);
        }

        [Obsolete]
        public void Update(Expression<Func<T, bool>> idSelector, params (string property, object value)[] values)
        {
            if (values.IsNullOrEmpty())
                throw new ArgumentNullException(nameof(values));

            Expression<Func<T>> expression = () => new T();
            foreach (var (property, value) in values)
            {
                expression = expression.Add(property, value);
            }
            Update(idSelector, expression);
        }

        [Obsolete]
        public void Update(Expression<Func<T, bool>> idSelector, string property, object value)
        {
            UpdateInternal(idSelector, typeof(T).GetProperty(property), value);
        }

        [Obsolete]
        public void Update<P>(Expression<Func<T, bool>> idSelector, Expression<Func<T, P?>> property, object value) where P : struct
        {
            UpdateInternal(idSelector, ExpressionExtensions.GetProperty(property), value);
        }

        void UpdateInternal(Expression<Func<T, bool>> idSelector, PropertyInfo property, object value)
        {
            var cond = property.GetCustomAttribute<SQLColumnAttribute>();
            var set = cond.GetSQLUpdatePhrase(value);

            var query = string.Format(update, sqlTable.TableName, set) + (idSelector != null ? "WHERE " + converter.Convert(idSelector) : "");
            if (query.IsNullOrEmpty())
                throw new Exception("Güncelleme sorgusu bulunamadı.");

            var conClosed = OnUpdateCallBack != null ? (stt) => { if (stt) OnUpdateCallBack.Invoke(idSelector.Compile(), new List<Tuple<MemberInfo, object>> { Tuple.Create<MemberInfo, object>(property, value) }); } : (Action<bool>)null;
            DBOperations.ExecuteNonQueryInternal(query, EntityDatabase, conClosed);
        }

        DataTable getDataTable(string sql)
        {
            return DBOperations.ExecuteReaderInternal(sql, EntityDatabase, null) ?? throw new NullReferenceException();
        }

        IDataReader getDataReader(string sql)
        {
            return DBOperations.ExecuteDataReaderInternal(sql, EntityDatabase, null) ?? throw new NullReferenceException();
        }

        internal List<TType> GetEntityList<TType>(string sql) where TType : class, IEntityObject, new()
        {
            return getDataTable(sql).ToEntityList<TType>();
        }

        internal TType GetEntity<TType>(string sql) where TType : class, IEntityObject, new()
        {
            return getDataTable(sql).AsEnumerable().FirstOrDefault().ToEntity<TType>();
        }

        internal List<TType> GetSelectList<TType>(string sql)
        {
            return getDataTable(sql).ToSelectList<TType>();
        }

        internal TType GetSelect<TType>(string sql)
        {
            return getDataTable(sql).AsEnumerable().FirstOrDefault().ToSelect<TType>();
        }

        internal (bool, TType) GetValue<TType>(string sql)
        {
            return (DBOperations.ExecuteScalarInternal(sql, EntityDatabase, null).TryParse(out TType i), i);
        }

        void CheckTableAttribute()
        {
            if (sqlTable == null)
                throw new Exception(typeof(T).Name + " entitisi için tablo bilgisi bulunamadı.");
        }

        void CheckTableDeletable()
        {
            CheckTableAttribute();
            if (!sqlTable.TableAccessType.HasFlag(TableAccessType.Deletable))
                throw new Exception(typeof(T).Name + " tablosunda satır silme işlemi gerçekleştirilemez.");
        }

        //IBaseQueryable<T> implements
        public List<T> ToList()
        {
            if (UseDateReader)
                return ObjectListMaterializer<T>.Create(getDataReader(SelectQuery));
            else
                return GetEntityList<T>(SelectQuery);
        }

        public T FirstOrDefault()
        {
            SelectQuery.GetFirst = true;
            if (UseDateReader)
                return ObjectMaterializer<T>.Create(getDataReader(SelectQuery));
            else
                return GetEntity<T>(SelectQuery);
        }

        public T LastOrDefault()
        {
            SelectQuery.GetLast = true;
            if (UseDateReader)
                return ObjectMaterializer<T>.Create(getDataReader(SelectQuery));
            else
                return GetEntity<T>(SelectQuery);
        }

        //IBaseQueryable implementations
        public List<TType> ToList<TType>() where TType : class, IEntityObject, new()
        {
            return GetEntityList<TType>(SelectQuery);
        }

        public TView FirstOrDefault<TView>() where TView : class, IEntityObject, new()
        {
            SelectQuery.GetFirst = true;
            return GetEntity<TView>(SelectQuery);
        }

        public TView LastOrDefault<TView>() where TView : class, IEntityObject, new()
        {
            SelectQuery.GetLast = true;
            return GetEntity<TView>(SelectQuery);
        }

        //IOrderableQueryable<T> implementations
        public Queryable.IOrderedQueryable<T> OrderBy<TKey>(Expression<Func<T, TKey>> orderBySelector)
        {
            SelectQuery.OrderByExpression = orderBySelector;
            return this;
        }

        public Queryable.IOrderedQueryable<T> OrderByDescending<TKey>(Expression<Func<T, TKey>> orderBySelector)
        {
            SelectQuery.OrderByDescendingExpression = orderBySelector;
            return this;
        }

        //IAggregateQueryable<T> implementations
        public TMin Min<TMin>(Expression<Func<T, TMin>> selector, TMin defaultVal = default) where TMin : IComparable<TMin>, IConvertible
        {
            SelectQuery.Min = selector;
            var result = GetValue<TMin>(SelectQuery);
            if (result.Item1)
                return result.Item2;
            else
                return defaultVal;
        }

        public TMax Max<TMax>(Expression<Func<T, TMax>> selector, TMax defaultVal = default) where TMax : IComparable<TMax>, IConvertible
        {
            SelectQuery.Max = selector;
            var result = GetValue<TMax>(SelectQuery);
            if (result.Item1)
                return result.Item2;
            else
                return defaultVal;
        }

        //IQueryable<T> implementations
        public IWhereQueryable<T> Where(Expression<Func<T, bool>> predicate)
        {
            SelectQuery.WhereExpression = predicate;
            return this;
        }

        public ISelectedQueryable<T, TSelect> Select<TSelect>(Expression<Func<T, TSelect>> selector)
        {
            SelectQuery.SelectExpression = selector;
            return new SelectedQueryable<T, TSelect>(this);
        }

        public IGroupByQueryable<T, TGroup> GroupBy<TGroup>(Expression<Func<T, TGroup>> groupBySelector)
        {
            SelectQuery.GroupByExpression = groupBySelector;
            return new GroupByQueryable<T, TGroup>(this);
        }

        public IJoinQueryable<T, TJoin1> Join<TJoin1>(Expression<Func<T, TJoin1, bool>> matcher, JoinType joinType = JoinType.Inner) where TJoin1 : class, IEntityObject, new()
        {
            SelectQuery.AddJoin<TJoin1>(matcher, joinType, aliasIndex: typeof(T) == typeof(TJoin1) ? "2" : "");
            return new JoinQueryable<T, TJoin1>(this);
        }

        public bool Any()
        {
            Expression<Func<int>> selector2 = () => Methods.Count();
            SelectQuery.SelectExpression = selector2;
            return GetValue<int>(SelectQuery).Item2 > 0;
        }
    }
}
