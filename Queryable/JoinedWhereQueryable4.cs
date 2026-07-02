using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    class JoinedWhereQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4> : BaseJoinedWhereQueryable<T>, IWhereQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4> where T : class, IEntityObject, new()
    {
        public JoinedWhereQueryable(DbSet<T> set) : base(set)
        {
        }

        public IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4> OrderBy<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByExpression = orderBySelector;
            return this;
        }

        public IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TKey>> orderBySelector)
        {
            set.SelectQuery.OrderByDescendingExpression = orderBySelector;
            return this;
        }

        public IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect>> selector)
        {
            set.SelectQuery.SelectExpression = selector;
            return new JoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect>(set);
        }
    }
}
