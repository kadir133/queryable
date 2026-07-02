using System;

namespace Enovis.ELiteORM.Utilities
{
    public static class Methods
    {
        public static T Min<T>(this T _) where T : IComparable => default;
        public static T Max<T>(this T _) where T : IComparable => default;
        public static T Sum<T>(this T _) where T : IComparable => default;
        public static int Count<T>(this T _) => default;
        public static int Count() => default;
    }
}
