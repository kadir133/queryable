using System;
using System.Runtime.Caching;
using Enovis.ELiteORM.Context;

namespace Enovis.ELiteORM.Caching
{
    public static class CacheManagerProvider
    {
        public static ICacheManager CreateCacheManager<TCache>(DataContext repositoryContext) where TCache : class, IEntityObjectCache, new()
        {
            return CreateCacheManager<TCache>(repositoryContext, MemoryCache.Default);
        }

        public static ICacheManager CreateCacheManager<TCache>(DataContext repositoryContext, MemoryCache cache) where TCache : class, IEntityObjectCache, new()
        {
            if (repositoryContext == null)
            {
                throw new ArgumentNullException(nameof(repositoryContext), "Repository context cannot be null.");
            }

            return new CacheManager<TCache>(repositoryContext, cache);
        }
    }
}
