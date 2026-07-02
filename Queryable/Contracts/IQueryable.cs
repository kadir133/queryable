using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Contracts;
using Enovis.ELiteORM.Enums;

namespace Enovis.ELiteORM.Queryable
{
    public interface IQueryable<T> : IWhereQueryable<T> where T : class, IEntityObject, new()
    {
        IWhereQueryable<T> Where(Expression<Func<T, bool>> predicate);
        IJoinQueryable<T, TJoin1> Join<TJoin1>(Expression<Func<T, TJoin1, bool>> matcher, JoinType joinType = JoinType.Inner) where TJoin1 : class, IEntityObject, new();
        IGroupByQueryable<T, TGroup> GroupBy<TGroup>(Expression<Func<T, TGroup>> groupBySelector);
    }
}
