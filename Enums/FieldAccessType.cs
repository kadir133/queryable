using System;

namespace Enovis.ELiteORM.Enums
{
    [Flags]
    public enum FieldAccessType
    {
        ReadOnly = 1,
        Idendity = 2,
        Output = 4,
        Creatable = 8,
        Updatable = 16,
        All = Creatable | Updatable,
        CreatableIdendity = Creatable | Idendity,
        OutputIdendity = Output | Idendity,
        AllIdendity = All | Idendity
    }
}
