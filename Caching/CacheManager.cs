using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.Caching;
using Enovis.ELiteORM.Context;
using Enovis.ELiteORM.Contracts;
using Enovis.Extensions;

namespace Enovis.ELiteORM.Caching
{
    internal class CacheManager<TCache> : ICacheManager where TCache : class, IEntityObjectCache, new()
    {
        private readonly Dictionary<string, CacheInfo> cacheInfos;
        private readonly MemoryCache cache;

        private readonly DataContext repositoryContext;
        internal CacheManager(DataContext repositoryContext, MemoryCache cache)
        {
            this.repositoryContext = repositoryContext;
            this.cache = cache;
            cacheInfos = new Dictionary<string, CacheInfo>();
        }

        private void InitializeInternal<T>(Func<IEnumerable<IEntityObject>> filler, ExpirePeriod period, bool preserve = false) where T : class, IEntityObject, ICacheableObject, new()
        {
            string cacheName = GetCacheName(typeof(T));
            if (cacheInfos.ContainsKey(cacheName))
                return;

            cacheInfos[cacheName] = new CacheInfo
            {
                DataFiller = filler,
                ExpirePeriod = period,
                PreserveCache = preserve
            };

            repositoryContext.Set<T>().OnCreateCallBack = entityCreated;
            repositoryContext.Set<T>().OnDeleteCallBack = refreshDbCacheTime<T>;
            repositoryContext.Set<T>().OnDeleteCallBackWithExpression = entityRemoved;
            repositoryContext.Set<T>().OnUpdateCallBack = entityUpdated;
        }

        public void InitializeCache<T>(ExpirePeriod period = ExpirePeriod.None, bool preserve = false) where T : class, IEntityObject, ICacheableObject, new()
        {
            InitializeInternal<T>(() => repositoryContext.Set<T>().ToList(), period, preserve);
        }

        public void InitializeCache<T>(Expression<Func<T, object>> orderBy, bool isAscending = true, ExpirePeriod period = ExpirePeriod.None) where T : class, IEntityObject, ICacheableObject, new()
        {
            InitializeInternal<T>(() =>
            {
                if (isAscending)
                    return repositoryContext.Set<T>().OrderBy(orderBy).ToList();
                else
                    return repositoryContext.Set<T>().OrderByDescending(orderBy).ToList();
            }, period);
        }

        public void InitializeCache<T, TView>(ExpirePeriod period = ExpirePeriod.None) where T : class, IEntityObject, ICacheableObject, new() where TView : class, T, new()
        {
            InitializeInternal<T>(() => repositoryContext.Set<T>().ToList<TView>(), period);
        }

        public void InitializeCache<T, TView>(Expression<Func<T, object>> orderBy, bool isAscending = true, ExpirePeriod period = ExpirePeriod.None) where T : class, IEntityObject, ICacheableObject, new() where TView : class, T, new()
        {
            InitializeInternal<T>(() =>
            {
                if (isAscending)
                    return repositoryContext.Set<T>().OrderBy(orderBy).ToList<TView>();
                else
                    return repositoryContext.Set<T>().OrderByDescending(orderBy).ToList<TView>();
            }, period);
        }

        public void OnCacheRefreshed<T>(Action<IEnumerable<T>, T> action)
        {
            cacheInfos[GetCacheName(typeof(T))].OnRefreshed = action;
        }

        public void OnItemReturned<T>(Action<T> action)
        {
            cacheInfos[GetCacheName(typeof(T))].ItemReturned = action;
        }

        string GetCacheName(Type type)
        {
            return typeof(IEntityObject).IsAssignableFrom(type.BaseType) && type.BaseType != null && type.BaseType.IsAbstract == false ? GetCacheName(type.BaseType) : type.Name;
        }

        List<T> GetAllInternal<T>() where T : class, IEntityObject, ICacheableObject, new()
        {
            checkAndRefreshCache<T>();

            return (cache.Get(GetCacheName(typeof(T))) as IEnumerable).ToList<T>();
        }

        bool checkCacheRenew<T>(string cacheName) where T : class, IEntityObject, ICacheableObject, new()
        {
            var cacheItem = cacheInfos[cacheName];
            if (cacheItem == null || cacheItem.CacheChanged || cache.Contains(cacheName) == false)
                return true;

            if (cacheItem.LastChecked > DateTime.Now.AddSeconds(-10))
                return false;

            cacheItem.LastChecked = DateTime.Now;

            if (cacheItem.LocalCacheTime == default)
                return true;

            if (cache.Get(cacheName) == null)
                return true;

            var dbCacheTime = repositoryContext.Set<TCache>().Where(a => a.CacheKey == cacheName).Select(a => a.CacheTime).FirstOrDefault();
            return cacheItem.LocalCacheTime != dbCacheTime;
        }

        private void refreshCacheData<T>(List<T> cacheData) where T : class, IEntityObject, ICacheableObject
        {
            List<T> list;
            string cacheName = GetCacheName(typeof(T));
            // Önbellekte daha önce veri yoksa
            if (!(cache.Get(cacheName) is List<T> currentCache) || !cacheInfos[cacheName].PreserveCache)
            {
                list = cacheData;
            }
            else
            {
                // Eski verilerde olup güncel verilerde olmayanları sil
                currentCache.RemoveAll(item => !cacheData.Any(x => x.Equals(item)));

                // Güncel verilerde olup eski verilerde olmayanları ekle
                currentCache.AddRange(cacheData.Where(x => !currentCache.Any(item => item.Equals(x))));

                list = currentCache;
            }

            var period = cacheInfos[cacheName].ExpirePeriod;
            var policy = period == ExpirePeriod.Daily ? DateTime.Now.LastTimeofDay() : period == ExpirePeriod.Hourly ? DateTime.Now.AddHours(1) : period == ExpirePeriod.Minutely ? DateTime.Now.AddMinutes(1) : ObjectCache.InfiniteAbsoluteExpiration;

            var forEach = cacheInfos[cacheName].OnRefreshed;
            if (forEach != null)
            {
                foreach (var item in list)
                {
                    forEach.DynamicInvoke(list, item);
                }
            }

            cache.Remove(cacheName);
            cache.Add(cacheName, list, policy);
        }

        void refreshLocalCacheTime(string cacheName)
        {
            var time = repositoryContext.Set<TCache>().Where(a => a.CacheKey == cacheName).Select(a => a.CacheTime).FirstOrDefault();
            cacheInfos[cacheName].LocalCacheTime = time == default ? DBOperations.GetDbTime() : time;
            cacheInfos[cacheName].LastChecked = DateTime.Now;
            cacheInfos[cacheName].CacheChanged = false;

            if (time == default)
                repositoryContext.Set<TCache>().Create(new TCache { CacheKey = cacheName, CacheTime = cacheInfos[cacheName].LocalCacheTime });
        }

        void checkAndRefreshCache<T>() where T : class, IEntityObject, ICacheableObject, new()
        {
            var cacheName = GetCacheName(typeof(T));
            if (cacheInfos.ContainsKey(cacheName) == false)
                throw new WarningException(cacheName + " önbelleği başlatılmamış.");

            //if (isMemoryCacheDisposed())
            //    cache = new MemoryCache("enoviscaching");

            if (checkCacheRenew<T>(cacheName))
            {
                refreshCacheData(cacheInfos[cacheName].DataFiller.Invoke().ToList<T>());
                refreshLocalCacheTime(cacheName);
            }
        }

        //bool isMemoryCacheDisposed()
        //{
        //    var field = typeof(MemoryCache).GetProperty("IsDisposed", BindingFlags.NonPublic | BindingFlags.Instance);
        //    if (field == null) return cache.Any() == false; // Eğer alan bulunamazsa varsayılan olarak dispose edilmediğini kabul et

        //    return (bool)field.GetValue(cache); // `IsDisposed` alanının değerini oku
        //}

        void entityCreated<T>(List<T> entities) where T : class, IEntityObject, ICacheableObject, new()
        {
            var list = GetList<T>();
            list.AddRange(entities);
            refreshCacheData(list);
            refreshDbCacheTime<T>();
        }

        void entityRemoved<T>(Expression<Func<T, bool>> func) where T : class, IEntityObject, ICacheableObject, new()
        {
            var list = GetList<T>();
            list.RemoveAll(new Predicate<T>(func.Compile()));
            refreshCacheData(list);
            refreshDbCacheTime<T>();
        }

        void entityUpdated<T>(Func<T, bool> idSelector, List<Tuple<MemberInfo, object>> properties) where T : class, IEntityObject, ICacheableObject, new()
        {
            var items = Get(idSelector);
            if (items != null)
            {
                properties.ForEach(a => (a.Item1 as PropertyInfo).SetValue(items, a.Item2.ConvertTo((a.Item1 as PropertyInfo).PropertyType)));
            }
            refreshDbCacheTime<T>();
        }

        void refreshDbCacheTime<T>() where T : class, IEntityObject, ICacheableObject, new()
        {
            var cacheName = GetCacheName(typeof(T));

            cacheInfos[cacheName].CacheChanged = true;
            repositoryContext.Set<TCache>().Update(a => a.CacheKey == cacheName, a => a.CacheTime, DBOperations.GetDbTime());
        }

        T doReturnAction<T>(T item)
        {
            if (item != null)
            {
                var cacheName = GetCacheName(typeof(T));
                var act = cacheInfos[cacheName].ItemReturned;
                act?.DynamicInvoke(item);
            }
            return item;
        }

        List<T> doReturnAction<T>(List<T> items)
        {
            var cacheName = GetCacheName(typeof(T));
            var act = cacheInfos[cacheName].ItemReturned;
            if (act != null)
            {
                if (items is List<T> lst)
                    lst.ForEach(item => act.DynamicInvoke(item));
            }
            return items;
        }

        public List<T> GetList<T>() where T : class, IEntityObject, ICacheableObject, new()
        {
            return doReturnAction(GetAllInternal<T>());
        }

        public List<T> GetList<T>(Func<T, bool> filter) where T : class, IEntityObject, ICacheableObject, new()
        {
            List<T> list = GetAllInternal<T>();
            if (list != null)
            {
                return doReturnAction(filter != null ? list.Where(filter).ToList() : list);
            }
            return default;
        }

        public List<TView> GetList<T, TView>(Func<TView, bool> filter) where T : class, IEntityObject, ICacheableObject, new() where TView : class, IEntityObject, ICacheableObject, new()
        {
            List<TView> list = GetAllInternal<T>().ToList<TView>();
            if (list != null)
            {
                return doReturnAction(filter != null ? list.Where(filter).ToList() : list);
            }
            return default;
        }

        public T Get<T>(Func<T, bool> filter) where T : class, IEntityObject, ICacheableObject, new()
        {
            List<T> list = GetAllInternal<T>();
            if (list != null)
            {
                return doReturnAction(list.FirstOrDefault(filter));
            }
            return default;
        }

        public T GetFirst<T>(Func<T, bool> filter, Func<T, object> orderby) where T : class, IEntityObject, ICacheableObject, new()
        {
            IEnumerable<T> items = GetAllInternal<T>();
            if (filter != null)
                items = items.Where(filter);
            if (orderby != null)
                items = items.OrderBy(orderby);
            return doReturnAction(items.FirstOrDefault());
        }

        public T GetLast<T>(Func<T, object> orderby) where T : class, IEntityObject, ICacheableObject, new()
        {
            IEnumerable<T> items = GetAllInternal<T>();
            if (orderby != null)
                items = items.OrderBy(orderby);
            return doReturnAction(items.LastOrDefault());
        }

        public T GetLast<T>(Func<T, bool> filter, Func<T, object> orderby) where T : class, IEntityObject, ICacheableObject, new()
        {
            IEnumerable<T> items = GetAllInternal<T>();
            if (filter != null)
                items = items.Where(filter);
            if (orderby != null)
                items = items.OrderBy(orderby);
            return doReturnAction(items.LastOrDefault());
        }

        public bool Any<T>(Func<T, bool> filter) where T : class, IEntityObject, ICacheableObject, new()
        {
            return GetAllInternal<T>()?.Any(filter) ?? false;
        }

        public void Clear<T>()
        {
            var cacheName = GetCacheName(typeof(T));
            if (cacheInfos.ContainsKey(cacheName))
                cacheInfos[cacheName] = new CacheInfo() { DataFiller = cacheInfos[cacheName].DataFiller };
            cache.Remove(cacheName);
        }

        public void ClearAndRefreshDbCacheTime<T>() where T : class, IEntityObject, ICacheableObject, new()
        { 
            Clear<T>();
            refreshDbCacheTime<T>();
        }

        public void ClearAll()
        {
            foreach (var item in cache)
            {
                if (cacheInfos.ContainsKey(item.Key))
                {
                    cacheInfos[item.Key].LastChecked = default;
                    cacheInfos[item.Key].CacheChanged = true;
                    cacheInfos[item.Key].LocalCacheTime = default;
                }

                cache.Remove(item.Key);
            }

            GC.Collect();
        }
    }
}
