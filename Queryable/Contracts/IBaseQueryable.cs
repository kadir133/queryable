using System.Collections.Generic;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Queryable
{
    public interface IBaseQueryable<T>
    {
        List<T> ToList();
        T FirstOrDefault();
        T LastOrDefault();
    }

    public interface IBaseQueryable
    {
        List<TView> ToList<TView>() where TView : class, IEntityObject, new();
        TView FirstOrDefault<TView>() where TView : class, IEntityObject, new();
        TView LastOrDefault<TView>() where TView : class, IEntityObject, new();
    }
}
