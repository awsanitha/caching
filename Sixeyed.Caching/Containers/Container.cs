using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using Microsoft.Practices.Unity.Configuration;
using Sixeyed.Caching.Logging;
using Sixeyed.Caching.Serialization;
using Unity;
using Unity.Injection;
using Unity.Interception.Interceptors.TypeInterceptors.VirtualMethodInterception;
using Unity.Lifetime;
using UnityInterception = Unity.Interception.Interception;

namespace Sixeyed.Caching.Containers
{
    /// <summary>
    /// Container class wrapping <see cref="UnityContainer"/>
    /// </summary>
    public static class Container
    {
        private static IUnityContainer _UnityContainer;

        static Container()
        {
            Initialise();
        }

        private static void Initialise()
        {
            _UnityContainer = new UnityContainer();
            _UnityContainer.AddNewExtension<UnityInterception>();
            if (ConfigurationManager.GetSection("unity") != null)
            {
                _UnityContainer.LoadConfiguration();
            }
            var thisAssembly = typeof(ICache).Assembly;
            RegisterAll<ICache>(thisAssembly, Lifetime.Singleton);
            RegisterAll<ISerializer>(thisAssembly, Lifetime.Singleton);
        }

        /// <summary>
        /// Retrieve the default implementation of a registered type
        /// </summary>  
        public static T Get<T>()
        {
            var implementation = default(T);
            try
            {
                implementation = _UnityContainer.Resolve<T>();
            }
            catch (ResolutionFailedException ex)
            {
                Log.Warn(
                    "Sixeyed.Caching.Containers.Container.Get<>() - resolution failed for type: {0}, message: {1}",
                    typeof(T).FullName, ex.Message);
            }
            return implementation;
        }

        /// <summary>
        /// Returns all registered implementations of a type
        /// </summary>
        public static IEnumerable<T> GetAll<T>() where T : class
        {
            var implementations = new List<T>();
            implementations.AddRange(_UnityContainer.ResolveAll<T>());
            var implementation = Get<T>();
            if (implementation != null)
            {
                implementations.Add(implementation);
            }
            return implementations;
        }

        /// <summary>
        /// Register a type which will be resolved by the container
        /// </summary>
        public static void Register<T>(Lifetime lifetime)
        {
            if (!_UnityContainer.IsRegistered<T>())
            {
                _UnityContainer.RegisterType<T>(GetTypeLifetimeManager(lifetime), new InjectionConstructor());
                _UnityContainer.Configure<UnityInterception>()
                    .SetInterceptorFor(typeof(T), new VirtualMethodInterceptor());
            }
        }

        /// <summary>
        /// Register an interface with an implementation to be resolved by the container
        /// </summary>
        public static void Register<TInterface, TImplementation>()
        {
            Register<TInterface, TImplementation>(Lifetime.Transient);
        }

        /// <summary>
        /// Register an interface with an implementation to be resolved by the container
        /// </summary>
        public static void Register<TInterface, TImplementation>(Lifetime lifetime)
        {
            if (!_UnityContainer.IsRegistered<TInterface>())
            {
                _UnityContainer.RegisterType(typeof(TInterface), typeof(TImplementation), GetTypeLifetimeManager(lifetime),
                                               new InjectionConstructor());
                _UnityContainer.Configure<UnityInterception>()
                    .SetInterceptorFor(typeof(TImplementation), new VirtualMethodInterceptor());
            }
        }

        /// <summary>
        /// Register all implementations of a type in the given assembly
        /// </summary>
        public static void Register<T>(Assembly assembly)
        {
            Register<T>(assembly, Lifetime.Transient, false);
        }

        /// <summary>
        /// Register all implementations of a type in the given assembly
        /// </summary>
        public static void Register<T>(Assembly assembly, Lifetime lifetime)
        {
            Register<T>(assembly, lifetime, false);
        }

        /// <summary>
        /// Register all implementations of a type in the assembly where the type is defined
        /// </summary>
        public static void RegisterAll<T>()
        {
            RegisterAll<T>(typeof(T).Assembly, Lifetime.Transient);
        }

        /// <summary>
        /// Register all implementations of a type in the given assembly
        /// </summary>
        public static void RegisterAll<T>(Assembly assembly)
        {
            RegisterAll<T>(assembly, Lifetime.Transient);
        }

        /// <summary>
        /// Register all implementations of a type in the given assembly
        /// </summary>
        public static void RegisterAll<T>(Assembly assembly, Lifetime lifetime)
        {
            Register<T>(assembly, lifetime, true);
        }

        public static void RegisterInstance<T>(T instance, Lifetime lifetime = Lifetime.Thread)
        {
            if (!_UnityContainer.IsRegistered<T>())
            {
                _UnityContainer.RegisterInstance<T>(instance, GetInstanceLifetimeManager(lifetime));
            }
        }

        public static void UnregisterInstance<T>()
        {
            var registration = _UnityContainer.Registrations.Where(e => e.RegisteredType == typeof(T)).FirstOrDefault();
            if (registration != null)
            {
                registration.LifetimeManager.RemoveValue();
            }
        }

        private static void Register<T>(Assembly assembly, Lifetime lifetime, bool allowMultipleImplementations)
        {
            var fromType = typeof(T);
            var toTypes = from t in assembly.GetTypes()
                          where t.IsClass
                                && !t.IsAbstract
                                && t.GetInterface(fromType.Name) != null
                          select t;

            if (!toTypes.Any()) return;
            foreach (var toType in toTypes)
            {
                var manager = GetTypeLifetimeManager(lifetime);
                var actualFromType = GetFromType(fromType, toType);
                if (allowMultipleImplementations)
                {
                    if (!_UnityContainer.IsRegistered(actualFromType, toType.Name))
                    {
                        _UnityContainer.RegisterType(actualFromType, toType, toType.Name, manager, new InjectionConstructor());
                        _UnityContainer.Configure<UnityInterception>()
                            .SetInterceptorFor(toType, new VirtualMethodInterceptor());
                    }
                }
                else if (!_UnityContainer.IsRegistered(actualFromType))
                {
                    _UnityContainer.RegisterType(actualFromType, toType, manager, new InjectionConstructor());
                    _UnityContainer.Configure<UnityInterception>()
                        .SetInterceptorFor(toType, new VirtualMethodInterceptor());
                }
            }
        }

        private static Type GetFromType(Type fromType, Type toType)
        {
            if (fromType.IsInterface)
            {
                var derived = (from i in toType.GetInterfaces()
                               where i.GetInterface(fromType.Name) != null
                               select i).FirstOrDefault();
                if (derived != null)
                {
                    return derived;
                }
            }
            return fromType;
        }

        private static ITypeLifetimeManager GetTypeLifetimeManager(Lifetime lifetime)
        {
            switch (lifetime)
            {
                case Lifetime.Singleton:
                    return new ContainerControlledLifetimeManager();
                case Lifetime.Thread:
                    return new PerThreadLifetimeManager();
                case Lifetime.CallContext:
                    return new PerCallContextLifeTimeManager();
                default: // Transient
                    return new TransientLifetimeManager();
            }
        }

        private static IInstanceLifetimeManager GetInstanceLifetimeManager(Lifetime lifetime)
        {
            switch (lifetime)
            {
                case Lifetime.Singleton:
                    return new ContainerControlledLifetimeManager();
                default:
                    return new ContainerControlledLifetimeManager();
            }
        }
    }
}
