using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    public interface ISelectedQueryable<T, TSelect> : IBaseQueryable<TSelect>, IOrderableQueryable<T, TSelect>, IOrderedQueryable<T, TSelect> where T : class, IEntityObject, new()
    {
        ISelectedQueryable<T, TSelect> Distinct();
    }

    public interface IJoinedSelectedQueryable<T, TJoin1, TSelect> : IBaseQueryable<TSelect>, IJoinedOrderableQueryable1<T, TJoin1, TSelect>, IJoinedOrderedQueryable1<T, TJoin1, TSelect> where T : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TSelect> Distinct();
    }

    public interface IJoinedSelectedQueryable<T, TJoin1, TJoin2, TSelect> : IBaseQueryable<TSelect>, IJoinedOrderableQueryable2<T, TJoin1, TJoin2, TSelect>, IJoinedOrderedQueryable2<T, TJoin1, TJoin2, TSelect> where T : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TJoin2, TSelect> Distinct();
    }

    public interface IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TSelect> : IBaseQueryable<TSelect>, IJoinedOrderableQueryable3<T, TJoin1, TJoin2, TJoin3, TSelect>, IJoinedOrderedQueryable3<T, TJoin1, TJoin2, TJoin3, TSelect> where T : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TSelect> Distinct();
    }

    public interface IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect> : IBaseQueryable<TSelect>, IJoinedOrderableQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect>, IJoinedOrderedQueryable4<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect> where T : class, IEntityObject, new()
    {
        IJoinedSelectedQueryable<T, TJoin1, TJoin2, TJoin3, TJoin4, TSelect> Distinct();
    }
}
