using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    class GroupByQueryable<T, TGroup> : IGroupByQueryable<T, TGroup> where T : class, IEntityObject, new()
    {
        readonly DbSet<T> set;
        public GroupByQueryable(DbSet<T> set)
        {
            this.set = set;
        }

        //IGroupedAggregateQueryable<T> implementations
        List<TMin> IGroupedAggregateQueryable<T, TGroup>.Min<TMin>(Expression<Func<T, TMin>> selector)
        {
            set.SelectQuery.Min = selector;
            return set.GetSelectList<TMin>(set.SelectQuery).ToList();
        }

        List<TMax> IGroupedAggregateQueryable<T, TGroup>.Max<TMax>(Expression<Func<T, TMax>> selector)
        {
            set.SelectQuery.Max = selector;
            return set.GetSelectList<TMax>(set.SelectQuery).ToList();
        }

        //IGroupedWhereQueryable<T, TGroup> implementation
        public ISelectedQueryable<T, TSelect> Select<TSelect>(Expression<Func<T, TSelect>> selector)
        {
            set.SelectQuery.SelectExpression = selector;
            return new SelectedQueryable<T, TSelect>(set);
        }

        //IGroupByQueryable<T, TGroup> implementation
        public IGroupedWhereQueryable<T, TGroup> Where(Expression<Func<T, bool>> predicate)
        {
            set.SelectQuery.WhereExpression = predicate;
            return this;
        }
    }
}
