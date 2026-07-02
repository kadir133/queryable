namespace Enovis.ELiteORM.Queryable
{
    public interface IOrderedQueryable<T> : IBaseQueryable<T>, IBaseQueryable { }
    public interface IOrderedQueryable<T, TResult> : IBaseQueryable<TResult> { }

    public interface IJoinedOrderedQueryable1<T, TJoin1> : IBaseQueryable { }
    public interface IJoinedOrderedQueryable1<T, TJoin1, TResult> : IBaseQueryable<TResult> { }
    public interface IJoinedOrderedQueryable2<T, TJoin1, TJoin2> : IBaseQueryable { }
    public interface IJoinedOrderedQueryable2<T, TJoin1, TJoin2, TResult> : IBaseQueryable<TResult> { }
    public interface IJoinedOrderedQueryable3<T, TJoin1, TJoin2, TJoin3> : IBaseQueryable { }
    public interface IJoinedOrderedQueryable3<T, TJoin1, TJoin2, TJoin3, TResult> : IBaseQueryable<TResult> { }
    public interface IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4> : IBaseQueryable { }
    public interface IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4, TResult> : IBaseQueryable<TResult> { }
}
