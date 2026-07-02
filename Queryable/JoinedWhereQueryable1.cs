using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    class JoinedWhereQueryable<T, TJoin1> : BaseJoinedWhereQueryable<T>, IWhereQueryable<T, TJoin1> where T : class, IEntityObject, new()
    {
        public JoinedWhereQueryable(DbSet<T> set) : base(set)
        {
        }

        public IJoinedOrderedQueryable1<T, TJoin1> OrderBy<TKey>(Expression<Func<T, TJoin1, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByExpression = orderBySelector;
            return this;
        }

        public IJoinedOrderedQueryable1<T, TJoin1> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByDescendingExpression = orderBySelector;
            return this;
        }

        public IJoinedSelectedQueryable<T, TJoin1, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TSelect>> selector)
        {
            set.SelectQuery.SelectExpression = selector;
            return new JoinedSelectedQueryable<T, TJoin1, TSelect>(set);
        }
    }
}
