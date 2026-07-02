using System;
using System.Collections.Generic;
using System.Linq;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Context
{
    public abstract class DataContext
    {
        private Dictionary<Type, IBaseSet> typeDbSets;

        protected DataContext()
        {
            initializeProperties();
        }

        void initializeProperties()
        {
            typeDbSets = new Dictionary<Type, IBaseSet>();
            var typeProps = GetType().GetProperties().Where(p => p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition().GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDbSet<>))).ToDictionary(a => a.PropertyType);

            foreach (var property in typeProps)
            {
                var genericType = property.Key.GetGenericArguments()[0];
                var propertyType = property.Value.PropertyType;
                var instance = Activator.CreateInstance(propertyType);
                property.Value.SetValue(this, instance);

                typeDbSets[genericType] = (IBaseSet)instance;
            }
        }

        public IDbSet<T> Set<T>() where T : class, IEntityObject, new()
        {
            return (IDbSet<T>)typeDbSets[typeof(T)];
        }
    }
}
