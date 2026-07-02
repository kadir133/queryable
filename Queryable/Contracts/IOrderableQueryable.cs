using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    public interface IOrderableQueryable<T> where T : class, IEntityObject, new()
    {
        IOrderedQueryable<T> OrderBy<TKey>(Expression<Func<T, TKey>> orderBySelector);
        IOrderedQueryable<T> OrderByDescending<TKey>(Expression<Func<T, TKey>> orderBySelector);
    }

    public interface IOrderableQueryable<T, TResult> where T : class, IEntityObject, new()
    {
        IOrderedQueryable<T, TResult> OrderBy<TKey>(Expression<Func<T, TKey>> orderBySelector);
        IOrderedQueryable<T, TResult> OrderByDescending<TKey>(Expression<Func<T, TKey>> orderBySelector);
    }

    public interface IJoinedOrderableQueryable1<T, TJoin1>
    {
        IJoinedOrderedQueryable1<T, TJoin1> OrderBy<TKey>(Expression<Func<T, TJoin1, TKey>> orderBySelector);
        IJoinedOrderedQueryable1<T, TJoin1> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TKey>> orderBySelector);
    }

    public interface IJoinedOrderableQueryable1<T, TJoin1, TResult>
    {
        IJoinedOrderedQueryable1<T, TJoin1, TResult> OrderBy<TKey>(Expression<Func<T, TJoin1, TKey>> orderBySelector);
        IJoinedOrderedQueryable1<T, TJoin1, TResult> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TKey>> orderBySelector);
    }

    public interface IJoinedOrderableQueryable2<T, TJoin1, TJoin2> where T : class, IEntityObject, new()
    {
        IJoinedOrderedQueryable2<T, TJoin1, TJoin2> OrderBy<TKey>(Expression<Func<T, TJoin1, TJoin2, TKey>> orderBySelector);
        IJoinedOrderedQueryable2<T, TJoin1, TJoin2> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TJoin2, TKey>> orderBySelector);
    }

    public interface IJoinedOrderableQueryable2<T, TJoin1, TJoin2, TResult> where T : class, IEntityObject, new()
    {
        IJoinedOrderedQueryable2<T, TJoin1, TJoin2, TResult> OrderBy<TKey>(Expression<Func<T, TJoin1, TJoin2, TKey>> orderBySelector);
        IJoinedOrderedQueryable2<T, TJoin1, TJoin2, TResult> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TJoin2, TKey>> orderBySelector);
    }

    public interface IJoinedOrderableQueryable3<T, TJoin1, TJoin2, TJoin3> where T : class, IEntityObject, new()
    {
        IJoinedOrderedQueryable3<T, TJoin1, TJoin2, TJoin3> OrderBy<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TKey>> orderBySelector);
        IJoinedOrderedQueryable3<T, TJoin1, TJoin2, TJoin3> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TKey>> orderBySelector);
    }

    public interface IJoinedOrderableQueryable3<T, TJoin1, TJoin2, TJoin3, TResult> where T : class, IEntityObject, new()
    {
        IJoinedOrderedQueryable3<T, TJoin1, TJoin2, TJoin3, TResult> OrderBy<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TKey>> orderBySelector);
        IJoinedOrderedQueryable3<T, TJoin1, TJoin2, TJoin3, TResult> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TKey>> orderBySelector);
    }

    public interface IJoinedOrderableQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4> where T : class, IEntityObject, new()
    {
        IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4> OrderBy<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TKey>> orderBySelector);
        IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TKey>> orderBySelector);
    }

    public interface IJoinedOrderableQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4, TResult> where T : class, IEntityObject, new()
    {
        IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4, TResult> OrderBy<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TKey>> orderBySelector);
        IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4, TResult> OrderByDescending<TKey>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TKey>> orderBySelector);
    }
}
