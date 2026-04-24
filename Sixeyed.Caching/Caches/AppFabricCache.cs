using Sixeyed.Caching.Configuration;
using Sixeyed.Caching.Logging;
using System;

namespace Sixeyed.Caching.Caches
{
    /// <summary>
    /// AppFabric cache implementation - not supported on .NET 8 (no compatible package available)
    /// </summary>
    public class AppFabricCache : CacheBase
    {
        public override CacheType CacheType
        {
            get { return CacheType.AppFabric; }
        }

        protected override void InitialiseInternal()
        {
            throw new NotSupportedException("AppFabric cache is not supported on .NET 8. Microsoft.ApplicationServer.Caching has no compatible package.");
        }

        protected override void SetInternal(string key, object value)
        {
            throw new NotSupportedException("AppFabric cache is not supported on .NET 8.");
        }

        protected override void SetInternal(string key, object value, DateTime expiresAt)
        {
            throw new NotSupportedException("AppFabric cache is not supported on .NET 8.");
        }

        protected override void SetInternal(string key, object value, TimeSpan validFor)
        {
            throw new NotSupportedException("AppFabric cache is not supported on .NET 8.");
        }

        protected override object GetInternal(string key)
        {
            throw new NotSupportedException("AppFabric cache is not supported on .NET 8.");
        }

        protected override void RemoveInternal(string key)
        {
            throw new NotSupportedException("AppFabric cache is not supported on .NET 8.");
        }

        protected override bool ExistsInternal(string key)
        {
            throw new NotSupportedException("AppFabric cache is not supported on .NET 8.");
        }
    }
}
