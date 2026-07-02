using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    class JoinedWhereQueryable<T, TJoin1, TJoin2> : BaseJoinedWhereQueryable<T>, IWhereQueryable<T, TJoin1, TJoin2> where T : class, IEntityObject, new()
    {
        public JoinedWhereQueryable(DbSet<T> set) : base(set)
        {
        }

        public IJoinedOrderedQueryable2<T, TJoin1, TJoin2> OrderBy<TKey>(Expression<Func<T, TJoin1, TJoin2, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByExpression = orderBySelector;
            return this;
        }

        public IJoinedOrderedQueryable2<T, TJoin1, TJoin2> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TJoin2, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByDescendingExpression = orderBySelector;
            return this;
        }

        public IJoinedSelectedQueryable<T, TJoin1, TJoin2, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TJoin2, TSelect>> selector)
        {
            set.SelectQuery.SelectExpression = selector;
            return new JoinedSelectedQueryable<T, TJoin1, TJoin2, TSelect>(set);
        }
    }
}
