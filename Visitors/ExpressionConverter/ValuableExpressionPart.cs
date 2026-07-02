using System.Collections;
using System.Linq;
using Enovis.ELiteORM.Enums;
using Enovis.Extensions;

namespace Enovis.ELiteORM
{
    internal class ValuableExpressionPart : IExpressionPart
    {
        public ExpressionType ExpressionType { get; set; }
        public FieldType FieldType { get; set; }
        public string ColumnName { get; set; }
        public object[] Value { get; set; }
        public override string ToString() => GetSQLCondition();

        private string GetSQLCondition()
        {
            switch (ExpressionType)
            {
                case ExpressionType.Between:
                    return ColumnName + " BETWEEN " + Value[0].ToSqlValue((int)FieldType) + " AND " + Value[1].ToSqlValue((int)FieldType);
                case ExpressionType.Equal:
                    var val = Value[0].ToSqlValue((int)FieldType);
                    if (val == "NULL")
                        return ColumnName + " is Null";
                    return ColumnName + " = " + Value[0].ToSqlValue((int)FieldType);
                case ExpressionType.NotEqual:
                    val = Value[0].ToSqlValue((int)FieldType);
                    if (val == "NULL")
                        return ColumnName + " is not Null";
                    return ColumnName + " <> " + Value[0].ToSqlValue((int)FieldType);
                case ExpressionType.GreaterThan:
                    return ColumnName + " > " + Value[0].ToSqlValue((int)FieldType);
                case ExpressionType.GreaterThanOrEqual:
                    return ColumnName + " >= " + Value[0].ToSqlValue((int)FieldType);
                case ExpressionType.LessThanOrEqual:
                    return ColumnName + " <= " + Value[0].ToSqlValue((int)FieldType);
                case ExpressionType.Include:
                    return ColumnName + " in (" + string.Join(",", (Value[0] as IEnumerable).Cast<object>().Select(a => a.ToSqlValue((int)FieldType)).ToArray()) + ")";
                case ExpressionType.Like:
                case ExpressionType.NotLike:
                    if (FieldType == FieldType.Object)
                        return ColumnName + (ExpressionType == ExpressionType.NotLike ? " NOT" : "") + " LIKE (%" + Value[0] + "%)";
                    else
                        return ColumnName + (ExpressionType == ExpressionType.NotLike ? " NOT" : "") + " LIKE ('%" + Value[0] + "%')";
                case ExpressionType.NotInclude:
                    return ColumnName + " not in (" + string.Join(",", (Value[0] as IEnumerable).Cast<object>().Select(a => a.ToSqlValue((int)FieldType)).ToArray()) + ")";
                case ExpressionType.Sum:
                    return "Sum(" + ColumnName + ")";
                case ExpressionType.Max:
                    return "MAX(" + ColumnName + ")";
                case ExpressionType.LessThan:
                case ExpressionType.MaxLessThan:
                    return ColumnName + " < " + Value[0].ToSqlValue((int)FieldType);
                case ExpressionType.IsNotNull:
                    return ColumnName + " IS NOT NULL";
                case ExpressionType.IsNull:
                    return ColumnName + " IS NULL";
                default:
                    return "";
            }
        }
    }
}
