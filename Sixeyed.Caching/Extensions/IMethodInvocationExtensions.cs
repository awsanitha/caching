using Unity.Interception.PolicyInjection.Pipeline;
using Sixeyed.Caching.Configuration;
using Sixeyed.Caching.Serialization;
using System.Reflection;
using System.Text;

namespace Sixeyed.Caching.Extensions
{
    /// <summary>
    /// Extensions to <see cref="IMethodInvocation"/>
    /// </summary>
    public static class IMethodInvocationExtensions
    {
        /// <summary>
        /// Returns the name and parameters of the invocation as a formatted string
        /// </summary>
        public static string ToTraceString(this IMethodInvocation invocation)
        {
            return ToTraceString(invocation, Serializer.GetCurrent(CacheConfiguration.Current.DefaultSerializationFormat), null, true, ": ", ", ");
        }

        /// <summary>
        /// Returns the name and parameters of the invocation as a formatted string for use as a cache key
        /// </summary>
        public static string ToTraceString(this IMethodInvocation invocation, ISerializer argumentSerializer, string prefix = null)
        {
            return ToTraceString(invocation, argumentSerializer, prefix, false, "", "_");
        }

        /// <summary>
        /// Returns the name and parameters of the invocation as a formatted string
        /// </summary>
        public static string ToTraceString(this IMethodInvocation invocation, ISerializer argumentSerializer, string prefix, 
                                            bool includeParameterNames, string separator, string valueSeparator)
        {
            if (prefix.IsNullOrEmpty())
            {
                prefix = invocation.GetMethodCallPrefix();
            }
            var callBuilder = new StringBuilder();
            callBuilder.Append(prefix);
            BuildArgumentsString(callBuilder, invocation, argumentSerializer, includeParameterNames, separator, valueSeparator);
            return callBuilder.ToString().TrimEnd(valueSeparator.ToCharArray());
        }

        /// <summary>
        /// Builds a method call prefix in the format: ClassName_MethodName
        /// </summary>
        public static string GetMethodCallPrefix(this IMethodInvocation input)
        {
            return string.Format("{0}.{1} ", input.Target.GetType().BaseType.Name, input.MethodBase.Name);
        }

        private static void BuildArgumentsString(StringBuilder callBuilder, IMethodInvocation input, 
                                                 ISerializer argumentSerializer, bool includeParameterNames, 
                                                 string separator, string valueSeparator)
        {
            var argumentIndex = 0;
            if (input.Inputs == null)
                return;

            foreach (var argument in input.Inputs)
            {
                string argumentString;
                if (argument == null)
                {
                    argumentString = "[null]";
                }
                else
                {
                    argumentString = argumentSerializer.Serialize(argument).ToString();
                }
                var parameter = includeParameterNames ? input.MethodBase.GetParameters()[argumentIndex] : null;
                AppendToMethodCall(callBuilder, parameter, argumentString, separator, valueSeparator);
                argumentIndex++;
            }
        }

        private static void AppendToMethodCall(StringBuilder callBuilder, ParameterInfo parameter, string argumentString, 
                                               string seperator, string valueSeperator)
        {
            if (parameter != null)
            {
                callBuilder.AppendFormat("{0}{1}{2}{3}", parameter.Name, seperator, argumentString, valueSeperator);
            }
            else
            {
                callBuilder.AppendFormat("{0}{1}{2}", seperator, argumentString, valueSeperator);
            }
        }
    }
}
