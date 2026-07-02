using Enovis.ELiteORM.Enums;

namespace Enovis.ELiteORM
{
    internal class RelationalExpressionPart : IExpressionPart
    {
        public ExpressionType ExpressionType => ExpressionType.Equal;
        public ExpressionSide LeftSide { get; set; }
        public ExpressionSide RightSide { get; set; }
        public override string ToString() => LeftSide + " = " + RightSide;
        ExpressionType IExpressionPart.ExpressionType { get => ExpressionType; set { } }
    }
}
