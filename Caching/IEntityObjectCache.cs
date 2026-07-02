using System;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Caching
{
    public interface IEntityObjectCache : IEntityObject
    {
        string CacheKey { get; set; }
        DateTime CacheTime { get; set; }
    }
}
