using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    class JoinedWhereQueryable<T, TJoin1, TJoin2, TJoin3> : BaseJoinedWhereQueryable<T>, IWhereQueryable<T, TJoin1, TJoin2, TJoin3> where T : class, IEntityObject, new()
    {
        public JoinedWhereQueryable(DbSet<T> set) : base(set)
        {
        }

        public IJoinedOrderedQueryable3<T, TJoin1, TJoin2, TJoin3> OrderBy<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByExpression = orderBySelector;
            return this;
        }

        public IJoinedOrderedQueryable3<T, TJoin1, TJoin2, TJoin3> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByDescendingExpression = orderBySelector;
            return this;
        }

        public IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TSelect>> selector)
        {
            set.SelectQuery.SelectExpression = selector;
            return new JoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TSelect>(set);
        }
    }

}
