using System;
using System.IO;
using System.Runtime.Serialization;
using System.Text;

namespace Sixeyed.Caching.Serialization.Serializers
{
    /// <summary>
    /// Binary implementation of <see cref="ISerializer"/> using DataContractSerializer
    /// </summary>
    /// <remarks>
    /// BinaryFormatter is not supported in .NET 8. This implementation uses DataContractSerializer
    /// to serialize to/from a byte array via UTF-8 XML encoding.
    /// </remarks>
    public class BinarySerializer : ISerializer
    {
        public SerializationFormat Format
        {
            get { return SerializationFormat.Binary; }
        }

        public object Deserialize(Type type, object serializedValue)
        {
            if (serializedValue == null) return null;
            byte[] bytes = serializedValue as byte[];
            if (bytes == null) return null;
            var xml = Encoding.UTF8.GetString(bytes);
            using (var stream = new MemoryStream(bytes))
            {
                var serializer = new DataContractSerializer(type);
                return serializer.ReadObject(stream);
            }
        }

        public object Serialize(object value)
        {
            if (value == null) return null;
            using (var stream = new MemoryStream())
            {
                var serializer = new DataContractSerializer(value.GetType());
                serializer.WriteObject(stream, value);
                return stream.ToArray();
            }
        }
    }
}
