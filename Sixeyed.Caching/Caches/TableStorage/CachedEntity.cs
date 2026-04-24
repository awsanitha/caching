using System;
using Sixeyed.Caching.Configuration;

namespace Sixeyed.Caching.Caches.TableStorage
{
    /// <summary>
    /// Stub entity for Azure Table Storage cache - requires Azure.Data.Tables package for full implementation
    /// </summary>
    public class CachedEntity
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public string SerializedItem { get; set; }
        public DateTime? ExpiresAt { get; set; }

        public CachedEntity() { }

        public CachedEntity(string cacheKey)
        {
            PartitionKey = DefaultPartitionKey;
            RowKey = cacheKey;
        }

        public static string DefaultPartitionKey
        {
            get { return CacheConfiguration.Current.DefaultCacheName; }
        }
    }
}
