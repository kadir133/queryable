using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Enovis.ELiteORM.Attributes;
using Enovis.Extensions;

namespace Enovis.ELiteORM
{
    internal sealed class ExpressionConverter : ExpressionVisitor
    {
        Dictionary<ParameterExpression, int> aliasIndexes;
        List<string> conditionObjects;
        List<IExpressionPart> conditionParts;
        bool usePrefix;

        public ConvertResult Convert(LambdaExpression expression, bool usePrefix = false)
        {
            this.usePrefix = usePrefix;
            aliasIndexes = new Dictionary<ParameterExpression, int>();

            StartVisit(expression);
            var cond = new ConvertResult(conditionObjects, conditionParts);
            conditionObjects = null;
            conditionParts = null;
            return cond;
        }

        void StartVisit(LambdaExpression expression)
        {
            conditionObjects = new List<string>();
            conditionParts = new List<IExpressionPart>();
            CollectParameters(expression);

            if (expression != null)
                Visit(expression);
        }

        private void CollectParameters(LambdaExpression expression)
        {
            if (expression == null) return;
            foreach (var param in expression.Parameters)
            {
                // Parametreyi tip bazında sayalım
                var sameTypes = aliasIndexes.Where(x => x.Key.Type == param.Type).Count();
                aliasIndexes[param] = sameTypes + 1;
            }
        }

        protected override Expression VisitBinary(BinaryExpression node)
        {
            if (node.NodeType.IsOneOf(ExpressionType.Equal, ExpressionType.NotEqual, ExpressionType.GreaterThan, ExpressionType.GreaterThanOrEqual, ExpressionType.LessThanOrEqual, ExpressionType.LessThan))
            {
                var sides = VisitSides(node);
                Add((Enums.ExpressionType)node.NodeType, sides[0], sides[1]);
            }
            else
            {
                var nodeState = node.NodeType == ExpressionType.AndAlso || node.NodeType == ExpressionType.OrElse;
                var sideState = node.Left.NodeType.IsNoneOf(ExpressionType.Equal, ExpressionType.NotEqual, ExpressionType.MemberAccess);

                if (nodeState && sideState) conditionObjects.Add("(");
                Visit(node.Left);
                if (nodeState && sideState) conditionObjects.Add(")");

                conditionObjects.Add(GetOperator(node.NodeType));

                sideState = node.Right.NodeType.IsNoneOf(ExpressionType.Equal, ExpressionType.Not, ExpressionType.Call, ExpressionType.NotEqual, ExpressionType.MemberAccess);

                if (nodeState && sideState) conditionObjects.Add("(");
                Visit(node.Right);
                if (nodeState && sideState) conditionObjects.Add(")");
            }
            return node;
        }

        protected override Expression VisitMember(MemberExpression node)
        {
            if (node.GetMemberFieldType() == typeof(bool))
                Add(Enums.ExpressionType.Equal, node.Expression.Type, VisitProperty(node), true);
            else
                return base.VisitMember(node);
            return node;
        }

        protected override Expression VisitUnary(UnaryExpression node)
        {
            if (node.GetMemberFieldType() == typeof(bool))
                Add(Enums.ExpressionType.Equal, node.GetDeepMemberExpression().Expression.Type, VisitProperty(node.Operand), node.NodeType != ExpressionType.Not);
            else if (node.Operand is MethodCallExpression call)
                VisitMethodCall(call, node.NodeType == ExpressionType.Not);
            else
                return base.VisitUnary(node);
            return node;
        }

        protected override Expression VisitConditional(ConditionalExpression node)
        {
            return Visit(node.GetMemberFromConditionalExp());
        }

        protected override Expression VisitMethodCall(MethodCallExpression node)
        {
            return VisitMethodCall(node);
        }

        private Expression VisitMethodCall(MethodCallExpression node, bool isNegated = false)
        {
            var classType = node.Arguments[0].GetDeepMemberExpression()?.Expression?.Type;
            var leftType = node.Arguments.Count > 1 && node.Arguments[1].NodeType == ExpressionType.Constant ? node.Arguments[0].GetMemberFieldType() : default;
            //var leftType = GetMemberValueType(node.Object);
            if (node.Method.Name == "IsOneOf")
            {
                Add(Enums.ExpressionType.Include, classType, VisitProperty(node.Arguments[0]), VisitValue(node.Arguments[1], leftType));
            }
            else if (node.Method.Name == "IsNoneOf")
            {
                Add(Enums.ExpressionType.NotInclude, classType, VisitProperty(node.Arguments[0]), VisitValue(node.Arguments[1], leftType));
            }
            else if (node.Method.Name == "Equals")
            {
                classType = node.Object.GetDeepMemberExpression()?.Expression?.Type;
                leftType = node.Arguments[0].NodeType == ExpressionType.Constant ? node.Object.GetMemberFieldType() : default;
                Add(Enums.ExpressionType.Equal, classType, VisitProperty(node.Object), VisitValue(node.Arguments[0], leftType));
            }
            else if (node.Method.Name == "Between")
            {
                Add(Enums.ExpressionType.Between, classType, VisitProperty(node.Arguments[0]), VisitValue(node.Arguments[1], leftType), VisitValue(node.Arguments[2], leftType));
            }
            else if (node.Method.Name == "Contains")
            {
                // Başında `!` işareti var mı kontrol et
                // `Contains`'in türünü belirle
                var type = node.Method.DeclaringType == typeof(string) ?
                    (isNegated ? Enums.ExpressionType.NotLike : Enums.ExpressionType.Like) :
                    (isNegated ? Enums.ExpressionType.NotInclude : Enums.ExpressionType.Include);

                Expression prop = null, value = null;

                if (node.Object != null)
                {
                    // String için veya diğer durumlara göre prop ve value'yi belirle
                    prop = node.Method.DeclaringType == typeof(string) ? node.Object : node.Arguments[0];
                    value = node.Method.DeclaringType == typeof(string) ? node.Arguments[0] : node.Object;
                }
                else if (node.Arguments.Count == 2)
                {
                    // classType'a göre property index'ini belirle
                    var pNdx = classType?.MemberType == MemberTypes.TypeInfo;
                    prop = node.Arguments[pNdx ? 0 : 1];
                    value = node.Arguments[pNdx ? 1 : 0];
                }

                // `prop` üzerinden classType'ı güncelle
                classType = prop.GetDeepMemberExpression()?.Expression?.Type;

                Add(type, classType, VisitProperty(prop), VisitValue(value, leftType));
            }
            else if (node.Method.Name == "IsNotNull")
            {
                Add(Enums.ExpressionType.IsNotNull, classType, VisitProperty(node.Arguments[0]));
            }
            else if (node.Method.Name == "IsNullOrEmpty")
            {
                Add(Enums.ExpressionType.IsNull, classType, VisitProperty(node.Arguments[0]));
            }
            else if (node.Method.Name == "Sum")
            {
                Add(Enums.ExpressionType.Sum, classType, VisitProperty(node.Arguments[0]));
            }
            else if (node.Method.Name == "Max")
            {
                Add(Enums.ExpressionType.Max, classType, VisitProperty(node.Arguments[0]));
            }
            else if (node.Method.Name == "MaxLessThan")
            {
                Add(Enums.ExpressionType.MaxLessThan, classType, VisitProperty(node.Arguments[0]), VisitValue(node.Arguments[1], leftType));
            }
            else if (node.Method.Name == "GreaterThanOrEqual")
            {
                Add(Enums.ExpressionType.GreaterThanOrEqual, classType, VisitProperty(node.Arguments[0]), VisitValue(node.Arguments[1], leftType));
            }
            else if (node.Method.Name == "LessThanOrEqual")
            {
                Add(Enums.ExpressionType.LessThanOrEqual, classType, VisitProperty(node.Arguments[0]), VisitValue(node.Arguments[1], leftType));
            }
            else
                base.VisitMethodCall(node);
            return node;
        }

        MemberExpression VisitConvert(Expression e)
        {
            MemberExpression m;
            var u = e as UnaryExpression;
            if (u.Operand is ConditionalExpression c)
                m = c.GetMemberFromConditionalExp();
            else
            {
                if (u.Operand is UnaryExpression u2)
                    m = (MemberExpression)u2.Operand;
                else
                    m = (MemberExpression)u.Operand;
            }
            return m;
        }

        ExpressionSide[] VisitSides(BinaryExpression node)
        {
            var left = new ExpressionSide { UsePrefix = usePrefix };
            var right = new ExpressionSide { UsePrefix = usePrefix };
            if (node.Left.IsDeepMember() && !node.Left.IsNodeConstant() && node.Left.NodeType != ExpressionType.Call && node.Right.IsDeepMember() && !node.Right.IsNodeConstant() && node.Right.NodeType != ExpressionType.Call)
            {
                var leftMember = node.Left.GetDeepMemberExpression();
                left.ClassType = leftMember?.Expression.Type;
                left.SideValue = VisitProperty(node.Left);

                var rightMember = node.Right.GetDeepMemberExpression();
                right.ClassType = rightMember?.Expression.Type;
                right.SideValue = VisitProperty(node.Right);
                right.IsRelational = left.IsRelational = true;

                left.ClassAliasIndex = aliasIndexes.Find(leftMember?.Expression as ParameterExpression);
                right.ClassAliasIndex = aliasIndexes.Find(rightMember?.Expression as ParameterExpression);
            }
            else if (node.Left.IsDeepMember())
            {
                var member = node.Left.GetDeepMemberExpression();
                left.ClassType = member?.Expression.Type;
                left.SideValue = VisitProperty(node.Left);
                right.SideValue = VisitValue(node.Right, node.Left.GetMemberFieldType());

                left.ClassAliasIndex = aliasIndexes.Find(member?.Expression as ParameterExpression);
            }
            else if (node.Right.IsDeepMember())
            {
                var member = node.Right.GetDeepMemberExpression();
                left.ClassType = member?.Expression.Type;
                left.SideValue = VisitProperty(node.Right);
                right.SideValue = VisitValue(node.Left, node.Right.GetMemberFieldType());

                left.ClassAliasIndex = aliasIndexes.Find(member?.Expression as ParameterExpression);
            }
            else
            {
                throw new NotSupportedException();
            }

            return new ExpressionSide[] { left, right };
        }

        string VisitProperty(Expression e)
        {
            MemberExpression m;
            if (e.NodeType == ExpressionType.Conditional)
            {
                var res = Visit(e);
                m = res is MemberExpression x ? x : VisitConvert(res);
            }
            else if (e.NodeType == ExpressionType.Convert)
            {
                m = VisitConvert(e);
            }
            else
                m = (MemberExpression)e;

            return m.Member.Name;
        }

        object VisitValue(Expression expression, Type parentType)
        {
            if (expression.NodeType.IsOneOf(ExpressionType.Call, ExpressionType.Coalesce))
                return Expression.Lambda(expression).Compile().DynamicInvoke();
            else if (expression.NodeType == ExpressionType.Convert)
            {
                var value = Expression.Lambda(expression).Compile().DynamicInvoke();
                var convert = (UnaryExpression)expression;
                if (convert.Operand is MemberExpression propertyExpression)
                {
                    Type memberType = propertyExpression.GetMemberFieldType();
                    if (memberType.BaseType == typeof(Enum))
                        return Enum.ToObject(memberType, value);
                }
                return value;
            }
            else if (expression.NodeType == ExpressionType.Constant)
            {
                var value = ((ConstantExpression)expression).Value;
                if (parentType?.BaseType == typeof(Enum))
                    return Enum.ToObject(parentType, value);
                return value;
            }
            else if (expression.NodeType == ExpressionType.MemberAccess)
            {
                var node = (MemberExpression)expression;
                if (node.Member is FieldInfo fieldInfo)
                {
                    if (node.Expression is ConstantExpression constExpr)
                        return fieldInfo.GetValue(constExpr.Value);
                    else
                        return fieldInfo.GetValue(Expression.Lambda(node.Expression).Compile().DynamicInvoke());
                }
                else if (node.Member is PropertyInfo propertyInfo)
                {
                    if (node.Expression != null)
                        return propertyInfo.GetValue(Expression.Lambda(node.Expression).Compile().DynamicInvoke());
                    else
                        return propertyInfo.GetValue(node);
                }
            }
            else if (expression.NodeType == ExpressionType.NewArrayInit)
            {
                var node = (NewArrayExpression)expression;
                return node.Expressions.Select(x => VisitValue(x, parentType)).ToArray();
            }
            return default;
        }

        void Add(Enums.ExpressionType type, ExpressionSide left, ExpressionSide right)
        {
            if (left.IsRelational)
            {
                var item = new RelationalExpressionPart { LeftSide = left, RightSide = right };
                conditionParts.Add(item);
                conditionObjects.Add(item.ToString());
            }
            else
                Add(type, left.ClassType, left.SideValue.ToString(), right.SideValue);
        }

        void Add(Enums.ExpressionType type, Type propType, string property, params object[] value)
        {
            var tblLeft = propType.GetCustomAttribute<SQLTableAttribute>()?.Alias;// + (aliasIndexes.Find(propType) == 1 ? "" : aliasIndexes.Find(propType).ToString());
            SQLColumnAttribute cond = GetSqlColumn(propType, property);
            var item = new ValuableExpressionPart
            {
                ColumnName = (!usePrefix || tblLeft.IsNullOrEmpty() ? "" : (tblLeft + ".")) + cond.ColumnName,
                Value = value,
                ExpressionType = type,
                FieldType = cond.ValueType
            };
            conditionParts.Add(item);
            conditionObjects.Add(item.ToString());
        }

        private SQLColumnAttribute GetSqlColumn(Type type, string property)
        {
            var prop = type.GetProperty(property) ?? throw new Exception($"Belirttiğiniz property ismi (\"{property}\") ilgili sınıfta bulunamadı.");
            var cond = (SQLColumnAttribute)prop.GetCustomAttributes(typeof(SQLColumnAttribute), true).FirstOrDefault() ?? throw new Exception("Belirttiğiniz property ismine tanımlı sql sorgu şartı bulunamadı.");
            return cond;
        }

        string GetOperator(ExpressionType type)
        {
            switch (type)
            {
                case ExpressionType.Equal:
                    return " = ";
                case ExpressionType.GreaterThan:
                    return ">";
                case ExpressionType.GreaterThanOrEqual:
                    return ">=";
                case ExpressionType.LessThan:
                    return "<";
                case ExpressionType.LessThanOrEqual:
                    return "<=";
                case ExpressionType.Or:
                case ExpressionType.OrElse:
                    return " OR ";
                case ExpressionType.And:
                case ExpressionType.AndAlso:
                    return " AND ";
                case ExpressionType.Add:
                    return " + ";
                default:
                    return "???";
            }
        }
    }
}
