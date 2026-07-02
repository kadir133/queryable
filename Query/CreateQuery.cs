using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Enovis.ELiteORM.Attributes;
using Enovis.ELiteORM.Contracts;
using Enovis.ELiteORM.Enums;
using Enovis.Extensions;

namespace Enovis.ELiteORM.Query
{
    internal class CreateQuery<T> : BaseQuery<T> where T : IEntityObject
    {
        public List<string> Columns { get; set; }
        public List<string> Outputs { get; set; }
        public List<string>[] Values { get; set; }
        protected Dictionary<PropertyInfo, SQLColumnAttribute> createFields;

        public void SetEntity(T entity)
        {
            CheckCreatableIdendityField(entity);
            Values = new List<string>[] { createFields.Select(a => a.Key.GetValue(entity).ToSqlValue((int)a.Value.ValueType)).ToList() };
        }

        public void SetEntity(IEnumerable<T> entities)
        {
            foreach (var item in entities)
            {
                CheckCreatableIdendityField(item);
            }
            Values = entities.Select(x => createFields.Select(a => a.Key.GetValue(x).ToSqlValue((int)a.Value.ValueType)).ToList()).ToArray();
        }

        void CheckCreatableIdendityField(T entity)
        {
            //output olmayan ve uygulama tarafından oluşturulan ıdendity alanlar dolu mu boş mu kontrol et
            foreach (var item in fields.Where(a => a.Value.AccessType.HasFlag(FieldAccessType.CreatableIdendity) && a.Value.AccessType.HasFlag(FieldAccessType.Output) == false).ToList())
            {
                if (item.Key.GetValue(entity).IsNullOrDefault())
                    throw new Exception(item.Key.Name + " propertisi boş olamaz.");
            }
        }

        public void Parse(string query)
        {
            query = query.ToUpper().NormalizeString().Replace("INSERT INTO ", "");
            var tableName = query.Substring(0, query.IndexOf(' '));
            query = query.Replace(tableName + " (", "");

            var cols = query.Substring(0, query.IndexOf(')'));
            query = query.Replace(cols + ") ", "");

            var output = query.Contains("OUTPUT") ? query.Replace("OUTPUT ", "").Split("VALUES")[0].Replace("INSERTED.", "").Replace("İNSERTED.", "") : "";

            query = query.Replace("OUTPUT ", "").Split("VALUES")[1];
            var vals = query.Replace("(", "").Split(")");

            TableName = tableName;
            Columns = cols.Split(',').ToList();
            Outputs = output.Split(',').ToList();
            Values = vals.Select(a => a.Split(',').ToList()).ToArray();
        }

        public override string ToString()
        {
            if (!Enabled)
                throw new Exception(typeof(T).Name + " tablosuna satır ekleme işlemi gerçekleştirilemez.");

            return "INSERT INTO " + TableName + " (" + string.Join(", ", Columns) + ") " + (Outputs.Any() ? "OUTPUT INSERTED." + string.Join(", INSERTED.", Outputs) : "") + " VALUES " + string.Join(",", Values.Select(x => "(" + string.Join(",", x) + ")"));
        }

        protected override void SetBaseProps()
        {
            base.SetBaseProps();

            Enabled = typeof(T).GetCustomAttribute<SQLTableAttribute>().TableAccessType.HasFlag(TableAccessType.Insertable);

            createFields = fields.Where(a => a.Value.AccessType.HasFlag(FieldAccessType.Creatable) && a.Value.AccessType.HasFlag(FieldAccessType.Output) == false).ToDictionary();
            Columns = createFields.Select(a => a.Value.ColumnName).ToList();
            Outputs = EntityConverter.GetColumns<T>(a => a.AccessType.HasFlag(FieldAccessType.Output)).Select(x => x.Value.ColumnName).ToList();
        }
    }
}
