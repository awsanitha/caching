using System;

namespace Sixeyed.Caching.Caches
{
    /// <summary>
    /// Azure Table Storage cache implementation - stub for .NET 8 migration
    /// </summary>
    public class AzureTableStorageCache : CacheBase
    {
        public override CacheType CacheType
        {
            get { return CacheType.AzureTableStorage; }
        }

        protected override bool ItemsNeedSerializing
        {
            get { return true; }
        }

        protected override void InitialiseInternal()
        {
            throw new NotSupportedException("Azure Table Storage cache requires Azure.Data.Tables package. Please add the package reference and update this implementation.");
        }

        protected override void SetInternal(string key, object value)
        {
            throw new NotSupportedException("Azure Table Storage cache is not configured.");
        }

        protected override void SetInternal(string key, object value, DateTime expiresAt)
        {
            throw new NotSupportedException("Azure Table Storage cache is not configured.");
        }

        protected override void SetInternal(string key, object value, TimeSpan validFor)
        {
            throw new NotSupportedException("Azure Table Storage cache is not configured.");
        }

        protected override object GetInternal(string key)
        {
            throw new NotSupportedException("Azure Table Storage cache is not configured.");
        }

        protected override void RemoveInternal(string key)
        {
            throw new NotSupportedException("Azure Table Storage cache is not configured.");
        }

        protected override bool ExistsInternal(string key)
        {
            throw new NotSupportedException("Azure Table Storage cache is not configured.");
        }
    }
}
