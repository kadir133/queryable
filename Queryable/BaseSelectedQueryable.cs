using System.Collections.Generic;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    abstract class BaseSelectedQueryable<T, TSelect> where T : class, IEntityObject, new()
    {
        protected DbSet<T> set;
        public BaseSelectedQueryable(DbSet<T> set)
        {
            this.set = set;
        }

        public List<TSelect> ToList()
        {
            return set.GetSelectList<TSelect>(set.SelectQuery);
        }

        public TSelect FirstOrDefault()
        {
            set.SelectQuery.GetFirst = true;
            return set.GetSelect<TSelect>(set.SelectQuery);
        }

        public TSelect LastOrDefault()
        {
            set.SelectQuery.GetLast = true;
            return set.GetSelect<TSelect>(set.SelectQuery);
        }
    }
}
