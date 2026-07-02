using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Enovis.ELiteORM.Attributes;

namespace Enovis.ELiteORM.Query
{
    internal abstract class BaseQuery<T>
    {
        public string TableName { get; protected set; }
        public string Alias { get; protected set; }
        protected bool Enabled { get; set; }

        protected Dictionary<PropertyInfo, SQLColumnAttribute> fields;
        protected SQLColumnAttribute FindField(PropertyInfo property) => fields.FirstOrDefault(a => a.Key.Name == property.Name && a.Key.PropertyType == property.PropertyType).Value;

        public BaseQuery()
        {
            SetBaseProps();
        }

        protected virtual void SetBaseProps()
        {
            var table = typeof(T).GetCustomAttribute<SQLTableAttribute>() ?? throw new Exception(typeof(T).Name + " entitisi için tablo bilgisi bulunamadı.");
            TableName = table.TableName;
            Alias = table.Alias;
            fields = EntityConverter.GetColumns<T>();
        }
    }
}
