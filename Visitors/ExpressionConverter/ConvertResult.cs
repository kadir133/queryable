using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;

namespace Enovis.ELiteORM
{
    internal class ConvertResult
    {
        public List<string> expressionObjects;
        public IReadOnlyList<string> ExpressionObjects => new ReadOnlyCollection<string>(expressionObjects);
        public ReadOnlyCollection<IExpressionPart> ExpressionParts { get; private set; }

        public ConvertResult(List<string> expressionObjects, List<IExpressionPart> parts)
        {
            this.expressionObjects = expressionObjects;
            ExpressionParts = new ReadOnlyCollection<IExpressionPart>(parts);
        }

        public void AddOperator(ExpressionType expression)
        {
            expressionObjects.Add(GetOperator(expression));
        }

        public void AddParantheses()
        {
            expressionObjects.Insert(0, "(");
            expressionObjects.Insert(expressionObjects.Count, ")");
        }

        public ConvertResult Copy()
        {
            return new ConvertResult(expressionObjects.ToList(), ExpressionParts.ToList());
        }

        public static ConvertResult operator +(ConvertResult expression, ConvertResult expression2)
        {
            expression.expressionObjects.AddRange(expression2.expressionObjects);
            var parts = expression.ExpressionParts.ToList();
            parts.AddRange(expression2.ExpressionParts);
            expression.ExpressionParts = new ReadOnlyCollection<IExpressionPart>(parts);
            return expression;
        }

        public override string ToString()
        {
            return string.Join("", expressionObjects);
        }

        string GetOperator(ExpressionType type)
        {
            switch (type)
            {
                case ExpressionType.Or:
                case ExpressionType.OrElse:
                    return " OR ";
                case ExpressionType.And:
                case ExpressionType.AndAlso:
                    return " AND ";
                default:
                    return "";
            }
        }
    }
}
