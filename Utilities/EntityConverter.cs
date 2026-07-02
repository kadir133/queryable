using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using Enovis.ELiteORM.Attributes;
using Enovis.ELiteORM.Contracts;
using Enovis.ELiteORM.Enums;
using Enovis.Extensions;

namespace Enovis.ELiteORM
{
    public static class EntityConverter
    {
        public static List<PropertyInfo> GetProperties<T>(Func<SQLColumnAttribute, bool> predicate = null)
        {
            var dict = new List<PropertyInfo>();
            foreach (var item in typeof(T).GetProperties())
            {
                var attr = item.GetCustomAttribute<SQLColumnAttribute>();
                if (predicate?.Invoke(attr) ?? true)
                    dict.Add(item);
            }
            return dict;
        }

        public static Dictionary<PropertyInfo, SQLColumnAttribute> GetColumns<T>(Func<SQLColumnAttribute, bool> predicate = null)
        {
            var dict = new Dictionary<PropertyInfo, SQLColumnAttribute>();
            foreach (var item in typeof(T).GetProperties())
            {
                var attr = item.GetCustomAttribute<SQLColumnAttribute>();
                if (attr != null && !attr.IsEmpty && (predicate?.Invoke(attr) ?? true))
                    dict.Add(item, attr);
            }
            return dict;
        }

        public static List<T> ToEntityList<T>(this DataTable source) where T : class, IEntityObject, new()
        {
            var columnList = GetPropertiesByCheckingSqlColumn<T>();

            List<T> entityList = new List<T>();
            for (int i = 0; i < source.Rows.Count; i++)
            {
                entityList.Add(GetEntity<T>(source.Rows[i], columnList));
            }
            return entityList;
        }

        public static T ToEntity<T>(this DataRow source) where T : class, IEntityObject, new()
        {
            if (source == null)
                return default;

            var columnList = GetPropertiesByCheckingSqlColumn<T>();
            return GetEntity<T>(source, columnList);
        }

        static T GetEntity<T>(DataRow row, List<(string name, FieldType type, PropertyInfo prop)> columnList)
        {
            T instance = Activator.CreateInstance<T>();
            for (int c = 0; c < row.Table.Columns.Count; c++)
            {
                if (row[c].IsNullOrEmpty()) continue;

                var colName = row.Table.Columns[c].ColumnName;
                var match = columnList.FirstOrDefault(x => x.name.Equals(colName, StringComparison.CurrentCultureIgnoreCase));
                if (match != (null, 0, null) && match.prop.SetMethod != null)
                {
                    var value = row[c];
                    if (match.type == FieldType.HtmlColor)
                        value = ColorTranslator.FromHtml(value.ToString());
                    else
                        value = value.ConvertTo(match.prop.PropertyType);

                    match.prop.SetValue(instance, value);
                }
            }
            return instance;
        }

        public static List<TSelect> ToSelectList<TSelect>(this DataTable source)
        {
            //var columnList = GetPropertiesByCheckingSqlColumn<T, TSelect>();

            List<TSelect> entityList = new List<TSelect>();
            for (int i = 0; i < source.Rows.Count; i++)
            {
                entityList.Add(source.Rows[i].ToSelect<TSelect>());
            }
            return entityList;
        }

        public static TSelect ToSelect<TSelect>(this DataRow source)
        {
            if (source == null)
                return default;

            var values = source.ItemArray;
            if (typeof(TSelect).IsValueType || typeof(TSelect) == typeof(string))
                return (TSelect)values[0].ConvertTo(typeof(TSelect));
            else
            {
                var isAnonym = typeof(TSelect).IsAnonymousType();
                if (!isAnonym)
                    return GetEntity<TSelect>(source, GetPropertiesByCheckingSqlColumn<TSelect>());

                var selectProps = typeof(TSelect).GetProperties();
                for (int i = 0; i < values.Length; i++)
                {
                    if (values[i] == DBNull.Value)
                        values[i] = selectProps[i].PropertyType.IsValueType ? Activator.CreateInstance(selectProps[i].PropertyType) : null;
                    else
                    {
                        // Burada boxed decimal -> nullable decimal dönüştür
                        var propType = selectProps[i].PropertyType;
                        if (propType == typeof(Color))
                            values[i] = ColorTranslator.FromHtml(values[i].ToString());
                        else
                        {
                            var underlyingType = Nullable.GetUnderlyingType(propType);
                            if (values[i].GetType() != propType)
                            {
                                if (underlyingType != null)
                                    values[i] = Activator.CreateInstance(propType, values[i]);
                                else
                                    values[i] = Convert.ChangeType(values[i], propType);
                            }
                        }
                    }
                }

                return (TSelect)Activator.CreateInstance(typeof(TSelect), values);
            }
        }

        public static List<(string name, FieldType type, PropertyInfo prop)> GetPropertiesByCheckingSqlColumn<T>()
        {
            var dict = new List<(string, FieldType, PropertyInfo)>();
            foreach (var item in typeof(T).GetProperties().Where(a => a.CanWrite).ToList())
            {
                var colAttribute = item.GetCustomAttribute<SQLColumnAttribute>();
                if (colAttribute != null && colAttribute.IsEmpty == false)
                    dict.Add((colAttribute.ColumnName, colAttribute.ValueType, item));
                if (!(colAttribute?.ColumnName ?? "").Equals(item.Name, StringComparison.CurrentCultureIgnoreCase))
                    dict.Add((item.Name, FieldType.Object, item));
            }
            return dict;
        }

        public static Dictionary<string, PropertyInfo> GetPropertiesByCheckingSqlColumn<T, TSelect>()
        {
            var dict = new Dictionary<string, PropertyInfo>();
            var selectProps = typeof(TSelect).GetProperties().ToList();
            var tProps = typeof(T).GetProperties().ToList();
            foreach (var item in tProps)
            {
                if (!selectProps.Any(x => x.Name == item.Name && x.PropertyType == item.PropertyType)) continue;

                var colAttribute = item.GetCustomAttribute<SQLColumnAttribute>();
                if (colAttribute != null && colAttribute.IsEmpty == false)
                    dict.Add(colAttribute.ColumnName, item);
            }
            return dict;
        }
    }
}
