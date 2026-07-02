using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Caching
{
    public interface ICacheManager
    {
        void InitializeCache<T>(ExpirePeriod period = ExpirePeriod.None, bool preserve = false) where T : class, IEntityObject, ICacheableObject, new();
        void InitializeCache<T>(Expression<Func<T, object>> orderBy, bool isAscending = true, ExpirePeriod period = ExpirePeriod.None) where T : class, IEntityObject, ICacheableObject, new();
        void InitializeCache<T, TView>(ExpirePeriod period = ExpirePeriod.None) where T : class, IEntityObject, ICacheableObject, new() where TView : class, T, new();
        void InitializeCache<T, TView>(Expression<Func<T, object>> orderBy, bool isAscending = true, ExpirePeriod period = ExpirePeriod.None) where T : class, IEntityObject, ICacheableObject, new() where TView : class, T, new();
        void OnCacheRefreshed<T>(Action<IEnumerable<T>, T> action);
        void OnItemReturned<T>(Action<T> action);

        T Get<T>(Func<T, bool> filter) where T : class, IEntityObject, ICacheableObject, new();
        T GetFirst<T>(Func<T, bool> filter, Func<T, object> orderby) where T : class, IEntityObject, ICacheableObject, new();
        T GetLast<T>(Func<T, object> orderby) where T : class, IEntityObject, ICacheableObject, new();
        T GetLast<T>(Func<T, bool> filter, Func<T, object> orderby) where T : class, IEntityObject, ICacheableObject, new();
        List<T> GetList<T>() where T : class, IEntityObject, ICacheableObject, new();
        List<T> GetList<T>(Func<T, bool> filter) where T : class, IEntityObject, ICacheableObject, new();
        List<TView> GetList<T, TView>(Func<TView, bool> filter) where T : class, IEntityObject, ICacheableObject, new() where TView : class, IEntityObject, ICacheableObject, new();

        bool Any<T>(Func<T, bool> filter) where T : class, IEntityObject, ICacheableObject, new();
        void Clear<T>();
        void ClearAndRefreshDbCacheTime<T>() where T : class, IEntityObject, ICacheableObject, new();
        void ClearAll();
    }
}
