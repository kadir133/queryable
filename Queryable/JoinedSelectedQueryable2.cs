using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    class JoinedSelectedQueryable<T, TJoin1, TJoin2, TSelect> : BaseSelectedQueryable<T, TSelect>, IJoinedSelectedQueryable<T, TJoin1, TJoin2, TSelect> where T : class, IEntityObject, new()
    {
        public JoinedSelectedQueryable(DbSet<T> set) : base(set)
        {
        }

        public IJoinedSelectedQueryable<T, TJoin1, TJoin2, TSelect> Distinct()
        {
            set.SelectQuery.Distinct = true;
            return this;
        }

        //IOrderableQueryable<T> implementations
        public IJoinedOrderedQueryable2<T, TJoin1, TJoin2, TSelect> OrderBy<TKey>(Expression<Func<T, TJoin1, TJoin2, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByExpression = orderBySelector;
            return this;
        }

        public IJoinedOrderedQueryable2<T, TJoin1, TJoin2, TSelect> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TJoin2, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByDescendingExpression = orderBySelector;
            return this;
        }
    }
}
