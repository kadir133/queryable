using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    class SelectedQueryable<T, TSelect> : BaseSelectedQueryable<T, TSelect>, ISelectedQueryable<T, TSelect> where T : class, IEntityObject, new()
    {
        public SelectedQueryable(DbSet<T> set) : base(set)
        {
        }

        public ISelectedQueryable<T, TSelect> Distinct()
        {
            set.SelectQuery.Distinct = true;
            return this;
        }

        //IOrderableQueryable<T> implementations
        public IOrderedQueryable<T, TSelect> OrderBy<TOrder>(Expression<Func<T, TOrder>> orderBySelector)
        {
            set.SelectQuery.OrderByExpression = orderBySelector;
            return this;
        }

        public IOrderedQueryable<T, TSelect> OrderByDescending<TOrder>(Expression<Func<T, TOrder>> orderBySelector)
        {
            set.SelectQuery.OrderByDescendingExpression = orderBySelector;
            return this;
        }
    }
}
