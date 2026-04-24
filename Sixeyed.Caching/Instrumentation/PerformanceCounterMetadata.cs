using System.Diagnostics;

namespace Sixeyed.Caching.Instrumentation
{
    /// <summary>
    /// Generic metadata for a performance counter
    /// </summary>
    public class PerformanceCounterMetadata
    {
        public PerformanceCounterCategoryMetadata Category { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

#if WINDOWS
        public PerformanceCounterType Type { get; set; }
#else
        public int Type { get; set; }
#endif

        public string FullName
        {
            get { return string.Format("{0}_{1}", Category.Name, Name); }
        }
    }
}
