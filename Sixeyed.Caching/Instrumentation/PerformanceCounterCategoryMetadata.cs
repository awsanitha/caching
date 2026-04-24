using System.Collections.Generic;
using System.Diagnostics;

namespace Sixeyed.Caching.Instrumentation
{
    /// <summary>
    /// Metadata for a performance counter category, containing cache performance counters
    /// </summary>
    public class PerformanceCounterCategoryMetadata
    {
        public PerformanceCounterMetadata CacheRequests { get; private set; }
        public PerformanceCounterMetadata CacheHits { get; private set; }
        public PerformanceCounterMetadata CacheMisses { get; private set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public IEnumerable<PerformanceCounterMetadata> Counters { get; private set; }

        public PerformanceCounterCategoryMetadata()
        {
            CacheRequests = new PerformanceCounterMetadata()
            {
                Name = "Cache Requests",
                Description = "Total requests made to cache",
#if WINDOWS
                Type = PerformanceCounterType.NumberOfItems64,
#else
                Type = 65536, // PerformanceCounterType.NumberOfItems64 value
#endif
                Category = this
            };
            CacheHits = new PerformanceCounterMetadata()
            {
                Name = "Cache Hits",
                Description = "Total cache hits",
#if WINDOWS
                Type = PerformanceCounterType.NumberOfItems64,
#else
                Type = 65536,
#endif
                Category = this
            };
            CacheMisses = new PerformanceCounterMetadata()
            {
                Name = "Cache Misses",
                Description = "Total cache misses",
#if WINDOWS
                Type = PerformanceCounterType.NumberOfItems64,
#else
                Type = 65536,
#endif
                Category = this
            };
            Counters = new List<PerformanceCounterMetadata>() { CacheRequests, CacheHits, CacheMisses };
        }

        public const string DefaultName = "Sixeyed Cache";
        public const string DefaultDescription = "Sixeyed.Caching Cache counters";
    }
}
