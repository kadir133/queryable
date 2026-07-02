using System;

namespace Enovis.ELiteORM.Enums
{
    [Flags]
    public enum TableAccessType
    {
        ReadOnly = 1,
        Insertable = 2,
        Updatable = 4,
        Deletable = 8,
        InsertAndDelete = Insertable | Deletable,
        InsertAndUpdate = Insertable | Updatable,
        All = Insertable | Updatable | Deletable
    }
}
