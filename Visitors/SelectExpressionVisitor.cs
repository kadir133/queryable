using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using Enovis.ELiteORM.Attributes;
using Enovis.Extensions;

namespace Enovis.ELiteORM
{
    internal sealed class SelectExpressionVisitor : ExpressionVisitor
    {
        string visitResult;
        bool usePrefix;
        List<string> expressionResult;

        public string VisitSelect(Expression expression, bool usePrefix)
        {
            this.usePrefix = usePrefix;
            expressionResult = new List<string>();
            if (expression is MemberInitExpression mbr)
                Visit(mbr);
            else if (expression is LambdaExpression lmb)
            {
                if (lmb.Body is NewExpression n)
                    Visit(n);
                else if (lmb.Body is MethodCallExpression c)
                {
                    Visit(c);
                    expressionResult.Add(visitResult);
                }
                else if (lmb.Body is MemberExpression m)
                {
                    Visit(m);
                    expressionResult.Add(visitResult);
                }
                else if (lmb.Body is UnaryExpression u)
                {
                    Visit(u);
                    expressionResult.Add(visitResult);
                }
                else if (lmb.Body is MemberInitExpression mi)
                {
                    Visit(mi);
                }
            }
            else
                Visit(expression);

            return string.Join(", ", expressionResult);
        }

        protected override Expression VisitNew(NewExpression node)
        {
            for (int i = 0; i < node.Arguments.Count; i++)
            {
                Visit(node.Arguments[i]);

                if (node.Arguments[i] is MemberExpression me && me.Member is PropertyInfo pi && pi.Name != node.Members[i].Name)
                    visitResult += " as " + node.Members[i].Name.ToLower();

                expressionResult.Add(visitResult);
            }

            return base.VisitNew(node);
        }

        protected override Expression VisitMemberInit(MemberInitExpression node)
        {
            foreach (var binding in node.Bindings)
            {
                var memberAssignment = (MemberAssignment)binding;
                Visit(memberAssignment.Expression);

                expressionResult.Add(visitResult);
            }

            return node;
        }

        protected override Expression VisitMember(MemberExpression node)
        {
            if (node.Member is PropertyInfo propertyInfo)
            {
                var classType = node.GetDeepMemberExpression()?.Expression.Type;
                var columnAttr = classType.GetProperty(propertyInfo.Name).GetCustomAttribute<SQLColumnAttribute>();
                if (columnAttr != null)
                {
                    visitResult = "";
                    if (usePrefix)
                        visitResult = classType.GetCustomAttribute<SQLTableAttribute>().Alias + ".";
                    visitResult += columnAttr.ColumnName;
                }
            }
            return base.VisitMember(node);
        }

        protected override Expression VisitMethodCall(MethodCallExpression node)
        {
            if (node.Method.Name == "Min")
            {
                Visit(node.Arguments[0]);
                visitResult = "Min(" + visitResult + ") as " + visitResult;
            }
            else if (node.Method.Name == "Max")
            {
                Visit(node.Arguments[0]);
                visitResult = "Max(" + visitResult + ") as " + visitResult;
            }
            else if (node.Method.Name == "Sum")
            {
                Visit(node.Arguments[0]);
                visitResult = "Sum(" + visitResult + ") as " + visitResult;
            }
            else if (node.Method.Name == "Count" && node.Arguments.Count > 0)
            {
                Visit(node.Arguments[0]);
                visitResult = "Count(" + visitResult + ") as " + visitResult;
            }
            else if (node.Method.Name == "Count")
            {
                visitResult = "count(*)";
            }
            else if (node.Method.Name == "Any")
            {
                visitResult = "count(*)";
            }
            else
                base.VisitMethodCall(node);
            return node;
        }
    }
}
