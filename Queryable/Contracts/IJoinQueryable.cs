using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Contracts;
using Enovis.ELiteORM.Enums;

namespace Enovis.ELiteORM.Queryable
{
    public interface IJoinQueryable<T, TJoin1> : IBaseQueryable where T : class, IEntityObject, new() where TJoin1 : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TResult> Select<TResult>(Expression<Func<T, TJoin1, TResult>> selector);
        IWhereQueryable<T, TJoin1> Where(Expression<Func<T, TJoin1, bool>> predicate);
        IJoinQueryable<T, TJoin1, TJoin2> Join<TJoin2>(Expression<Func<T, TJoin1, TJoin2, bool>> matcher, JoinType joinType = JoinType.Inner) where TJoin2 : class, IEntityObject, new();
    }

    public interface IJoinQueryable<T, TJoin1, TJoin2> : IBaseQueryable where T : class, IEntityObject, new() where TJoin1 : class, IEntityObject, new() where TJoin2 : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TJoin2, TResult> Select<TResult>(Expression<Func<T, TJoin1, TJoin2, TResult>> selector);
        IWhereQueryable<T, TJoin1, TJoin2> Where(Expression<Func<T, TJoin1, TJoin2, bool>> predicate);
        IJoinQueryable<T, TJoin1, TJoin2, TJoin3> Join<TJoin3>(Expression<Func<T, TJoin1, TJoin2, TJoin3, bool>> matcher, JoinType joinType = JoinType.Inner) where TJoin3 : class, IEntityObject, new();
    }

    public interface IJoinQueryable<T, TJoin1, TJoin2, TJoin3> : IBaseQueryable where T : class, IEntityObject, new() where TJoin1 : class, IEntityObject, new() where TJoin2 : class, IEntityObject, new() where TJoin3 : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TResult> Select<TResult>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TResult>> selector);
        IWhereQueryable<T, TJoin1, TJoin2, TJoin3> Where(Expression<Func<T, TJoin1, TJoin2, TJoin3, bool>> predicate);
        IJoinQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4> Join<TJoin4>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, bool>> matcher, JoinType joinType = JoinType.Inner) where TJoin4 : class, IEntityObject, new();
    }

    public interface IJoinQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4> : IBaseQueryable where T : class, IEntityObject, new() where TJoin1 : class, IEntityObject, new() where TJoin2 : class, IEntityObject, new() where TJoin3 : class, IEntityObject, new() where TJoin4 : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4, TResult> Select<TResult>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TResult>> selector);
        IWhereQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4> Where(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, bool>> predicate);
    }
}
