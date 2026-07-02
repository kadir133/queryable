using System.Collections.Generic;
using System.Data;

namespace Enovis.ELiteORM
{
    internal static class ObjectListMaterializer<T> where T : new()
    {
        internal static List<T> Create(IDataReader reader)
        {
            try
            {
                var list = new List<T>();

                var factory = ObjectMaterializer<T>.Factory;

                while (reader.Read())
                {
                    list.Add(factory(reader));
                }

                return list;
            }
            finally
            {
                reader.Close();
            }
        }
    }
}
