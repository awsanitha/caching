using System.Threading;
using Unity.Lifetime;

namespace Sixeyed.Caching.Containers
{
    /// <summary>
    /// Lifetime manager which uses an object for the life of the current call context
    /// </summary>
    public class PerCallContextLifeTimeManager : SynchronizedLifetimeManager, ITypeLifetimeManager
    {
        private readonly AsyncLocal<object> _value = new AsyncLocal<object>();

        protected override object SynchronizedGetValue(ILifetimeContainer container = null)
        {
            return _value.Value;
        }

        protected override void SynchronizedSetValue(object newValue, ILifetimeContainer container = null)
        {
            _value.Value = newValue;
        }

        public override void RemoveValue(ILifetimeContainer container = null)
        {
            _value.Value = null;
        }

        protected override LifetimeManager OnCreateLifetimeManager()
        {
            return new PerCallContextLifeTimeManager();
        }
    }
}
