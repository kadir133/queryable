using System;
using System.Collections.Generic;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    abstract class BaseJoinedQueryable<T> : IBaseQueryable where T : class, IEntityObject, new()
    {
        protected DbSet<T> set;
        public BaseJoinedQueryable(DbSet<T> set)
        {
            this.set = set;
        }

        public TView FirstOrDefault<TView>() where TView : class, IEntityObject, new()
        {
            set.SelectQuery.GetFirst = true;
            return set.GetEntity<TView>(set.SelectQuery);
        }

        public TView LastOrDefault<TView>() where TView : class, IEntityObject, new()
        {
            set.SelectQuery.GetLast = true;
            return set.GetEntity<TView>(set.SelectQuery);
        }

        public List<TView> ToList<TView>() where TView : class, IEntityObject, new()
        {
            return set.GetEntityList<TView>(set.SelectQuery);
        }

        protected string GetAlias(Type[] types, Type targetType)
        {
            int counter = 1;

            foreach (var type in types)
            {
                if (targetType == type)
                {
                    counter++;
                }
            }

            return counter == 1 ? "" : counter.ToString();
        }
    }
}
