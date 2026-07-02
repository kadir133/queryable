using System;
using System.Linq.Expressions;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    public interface IWhereQueryable<T> : IBaseQueryable<T>, IBaseQueryable, IOrderableQueryable<T>, IOrderedQueryable<T>, IAggregateQueryable<T> where T : class, IEntityObject, new()
    {
        ISelectedQueryable<T, TSelect> Select<TSelect>(Expression<Func<T, TSelect>> selector);
        bool Any();
    }

    public interface IWhereQueryable<T, TJoin1> : IBaseQueryable, IJoinedOrderableQueryable1<T, TJoin1>, IJoinedOrderedQueryable1<T, TJoin1> where T : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TSelect>> selector);
        bool Any();
    }

    public interface IWhereQueryable<T, TJoin1, TJoin2> : IBaseQueryable, IJoinedOrderableQueryable2<T, TJoin1, TJoin2>, IJoinedOrderedQueryable2<T, TJoin1, TJoin2> where T : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TJoin2, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TJoin2, TSelect>> selector);
        bool Any();
    }

    public interface IWhereQueryable<T, TJoin1, TJoin2, TJoin3> : IBaseQueryable, IJoinedOrderableQueryable3<T, TJoin1, TJoin2, TJoin3>, IJoinedOrderedQueryable3<T, TJoin1, TJoin2, TJoin3> where T : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TSelect>> selector);
        bool Any();
    }

    public interface IWhereQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4> : IBaseQueryable, IJoinedOrderableQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4>, IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4> where T : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect> Select<TSelect>(Expression<Func<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect>> selector);
        bool Any();
    }
}
