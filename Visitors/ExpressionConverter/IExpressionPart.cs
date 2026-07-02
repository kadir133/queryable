using Enovis.ELiteORM.Enums;

namespace Enovis.ELiteORM
{
    public interface IExpressionPart
    {
        ExpressionType ExpressionType { get; set; }
        string ToString();
    }
}
