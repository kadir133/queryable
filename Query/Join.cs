using System;
using System.Linq.Expressions;
using System.Reflection;
using Enovis.ELiteORM.Attributes;
using Enovis.ELiteORM.Enums;

namespace Enovis.ELiteORM.Query
{
    internal class Join
    {
        public JoinType JoinType { get; set; }
        public Type JoinClass { get; set; }
        public LambdaExpression On { get; set; }
        public SQLTableAttribute SQLTable => JoinClass.GetCustomAttribute<SQLTableAttribute>();
        public string AliasIndex { get; set; }
    }
}
