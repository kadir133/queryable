using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    class JoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect> : BaseSelectedQueryable<T, TSelect>, IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect> where T : class, IEntityObject, new()
    {
        public JoinedSelectedQueryable(DbSet<T> set) : base(set)
        {
        }

        public IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect> Distinct()
        {
            set.SelectQuery.Distinct = true;
            return this;
        }

        //IOrderableQueryable<T> implementations
        public IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect> OrderBy<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByExpression = orderBySelector;
            return this;
        }

        public IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByDescendingExpression = orderBySelector;
            return this;
        }
    }
}
