using System;

namespace Sixeyed.Caching.Caches
{
    /// <summary>
    /// Memcached cache implementation - stub for .NET 8 migration
    /// </summary>
    public class MemcachedCache : CacheBase
    {
        public override CacheType CacheType
        {
            get { return CacheType.Memcached; }
        }

        protected override void InitialiseInternal()
        {
            throw new NotSupportedException("Memcached cache requires EnyimMemcachedCore package. Please add the package reference and update this implementation.");
        }

        protected override void SetInternal(string key, object value)
        {
            throw new NotSupportedException("Memcached cache is not configured.");
        }

        protected override void SetInternal(string key, object value, DateTime expiresAt)
        {
            throw new NotSupportedException("Memcached cache is not configured.");
        }

        protected override void SetInternal(string key, object value, TimeSpan validFor)
        {
            throw new NotSupportedException("Memcached cache is not configured.");
        }

        protected override object GetInternal(string key)
        {
            throw new NotSupportedException("Memcached cache is not configured.");
        }

        protected override void RemoveInternal(string key)
        {
            throw new NotSupportedException("Memcached cache is not configured.");
        }

        protected override bool ExistsInternal(string key)
        {
            throw new NotSupportedException("Memcached cache is not configured.");
        }
    }
}
