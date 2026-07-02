using System;
using System.Reflection;
using Enovis.ELiteORM.Attributes;

namespace Enovis.ELiteORM
{
    internal class ExpressionSide
    {
        public Type ClassType { get; set; }
        public int ClassAliasIndex { get; set; }
        public object SideValue { get; set; }
        public bool IsRelational { get; set; }
        public bool UsePrefix { get; set; }
        public SQLTableAttribute TableAttribute => ClassType.GetCustomAttribute<SQLTableAttribute>();
        public SQLColumnAttribute ColumnAttribute => GetSqlColumn();

        private SQLColumnAttribute GetSqlColumn()
        {
            var prop = ClassType.GetProperty(SideValue.ToString()) ?? throw new Exception($"Belirttiğiniz property ismi (\"{SideValue}\") ilgili sınıfta bulunamadı.");
            var cond = prop.GetCustomAttribute<SQLColumnAttribute>() ?? throw new Exception("Belirttiğiniz property ismine tanımlı sql sorgu şartı bulunamadı.");
            return cond;
        }

        public override string ToString()
        {
            return (UsePrefix ? (TableAttribute.Alias + (ClassAliasIndex < 2 ? "" : ClassAliasIndex.ToString()) + ".") : "") + ColumnAttribute.ColumnName;
        }
    }
}
