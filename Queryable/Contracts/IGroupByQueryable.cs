using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    public interface IGroupedWhereQueryable<T, TGroup> : IGroupedAggregateQueryable<T, TGroup> where T : class, IEntityObject, new()
    {
        ISelectedQueryable<T, TSelect> Select<TSelect>(Expression<Func<T, TSelect>> selector);
    }

    public interface IGroupByQueryable<T, TGroup> : IGroupedWhereQueryable<T, TGroup> where T : class, IEntityObject, new()
    {
        IGroupedWhereQueryable<T, TGroup> Where(Expression<Func<T, bool>> predicate);
    }

    public interface IJoinedGroupedWhereQueryable<T, TJoin1, TGroup> : IGroupedAggregateQueryable<T, TJoin1, TGroup> where T : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TSelect>> selector);
    }

    public interface IGroupByQueryable<T, TJoin1, TGroup> : IJoinedGroupedWhereQueryable<T, TJoin1, TGroup> where T : class, IEntityObject, new()
    {
        IJoinedGroupedWhereQueryable<T, TGroup> Where(Expression<Func<T, TJoin1, bool>> predicate);
    }
}
