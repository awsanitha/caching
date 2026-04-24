using System;

namespace Sixeyed.Caching.Caches
{
    /// <summary>
    /// NCache Express cache implementation - stub for .NET 8 migration
    /// </summary>
    public class NCacheExpress : CacheBase
    {
        public override CacheType CacheType
        {
            get { return CacheType.NCacheExpress; }
        }

        protected override void InitialiseInternal()
        {
            throw new NotSupportedException("NCacheExpress cache requires Alachisoft.NCache.SDK package. Please add the package reference and update this implementation.");
        }

        protected override void SetInternal(string key, object value)
        {
            throw new NotSupportedException("NCacheExpress cache is not configured.");
        }

        protected override void SetInternal(string key, object value, DateTime expiresAt)
        {
            throw new NotSupportedException("NCacheExpress cache is not configured.");
        }

        protected override void SetInternal(string key, object value, TimeSpan validFor)
        {
            throw new NotSupportedException("NCacheExpress cache is not configured.");
        }

        protected override object GetInternal(string key)
        {
            throw new NotSupportedException("NCacheExpress cache is not configured.");
        }

        protected override void RemoveInternal(string key)
        {
            throw new NotSupportedException("NCacheExpress cache is not configured.");
        }

        protected override bool ExistsInternal(string key)
        {
            throw new NotSupportedException("NCacheExpress cache is not configured.");
        }
    }
}
