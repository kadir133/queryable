using System;
using System.Collections.Generic;
using Enovis.ELiteORM.Contracts;

namespace Enovis.ELiteORM.Caching
{
    public enum ExpirePeriod { None, Daily, Hourly, Minutely }
    internal class CacheInfo
    {
        public bool CacheChanged { get; set; }
        public DateTime LastChecked { get; set; }
        public DateTime LocalCacheTime { get; set; }
        public bool PreserveCache { get; set; }
        public ExpirePeriod ExpirePeriod { get; set; }
        public Func<IEnumerable<IEntityObject>> DataFiller { get; set; }
        public Delegate OnRefreshed { get; set; }
        public Delegate ItemReturned { get; set; }
    }
}
