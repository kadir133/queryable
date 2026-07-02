using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq.Expressions;
using System.Reflection;
using Enovis.ELiteORM.Attributes;
using Enovis.ELiteORM.Enums;
using Enovis.Extensions;

namespace Enovis.ELiteORM
{
    internal static class ObjectMaterializer<T> where T : new()
    {
        internal static T Create(IDataReader reader)
        {
            try
            {
                if (!reader.Read())
                    return default;

                return Factory(reader);
            }
            finally
            {
                reader.Close();
            }
        }

        internal static readonly Func<IDataRecord, T> Factory = Build();

        private static Func<IDataRecord, T> Build()
        {
            var recordParam = Expression.Parameter(typeof(IDataRecord), "row");
            var instanceVar = Expression.Variable(typeof(T), "instance");
            var valueVar = Expression.Variable(typeof(object), "value");

            var body = new List<Expression> { Expression.Assign(instanceVar, Expression.New(typeof(T))) };

            foreach (var prop in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!prop.CanWrite)
                    continue;

                var colAttr = prop.GetCustomAttribute<SQLColumnAttribute>();
                if (colAttr == null)
                    continue;

                // value = row["COL"]
                body.Add(Expression.Assign(valueVar, Expression.MakeIndex(recordParam, typeof(IDataRecord).GetProperty("Item", new[] { typeof(string) }), new[] { Expression.Constant(colAttr.ColumnName) })));

                // if (value == DBNull.Value) continue;
                var skipIfDbNull = Expression.Equal(valueVar, Expression.Constant(DBNull.Value));

                Expression convertedValue;

                if (colAttr.ValueType == FieldType.HtmlColor)
                {
                    // ColorTranslator.FromHtml(value.ToString())
                    convertedValue = Expression.Call(typeof(ColorTranslator), nameof(ColorTranslator.FromHtml), null, Expression.Call(valueVar, nameof(ToString), null));
                }
                else
                {
                    Type targetType = prop.PropertyType;
                    bool isNullable = Nullable.GetUnderlyingType(targetType) != null;

                    var realType = Nullable.GetUnderlyingType(targetType) ?? targetType;

                    // value.ConvertTo<TProp>()
                    convertedValue = Expression.Call(typeof(ConversionExtensions), nameof(ConversionExtensions.ConvertTo), new[] { realType }, valueVar);

                    if (isNullable)
                        convertedValue = Expression.Convert(convertedValue, targetType);
                }

                var assignProp = Expression.Call(instanceVar, prop.GetSetMethod(), convertedValue);
                body.Add(Expression.IfThen(Expression.Not(skipIfDbNull), assignProp));
            }

            body.Add(instanceVar);

            return Expression.Lambda<Func<IDataRecord, T>>(Expression.Block(new[] { instanceVar, valueVar }, body), recordParam).Compile();
        }
    }
}
