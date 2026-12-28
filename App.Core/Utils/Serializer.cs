using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Diagnostics.CodeAnalysis;

namespace App.Core.Utils
{
    public static class Serializer
    {
        public static JsonSerializerSettings JsonSettings = new()
        {
            TypeNameHandling = TypeNameHandling.None,
            NullValueHandling = NullValueHandling.Ignore,
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new DefaultNamingStrategy()
            }
        };

        [return: NotNullIfNotNull(nameof(value))]
        public static string? Serialize<T>(T value)
        {
            if (value == null) return null;
            return JsonConvert.SerializeObject(value, JsonSettings);

        }

        [return: MaybeNull]
        public static T Deserialize<T>(string value)
        {
            if (string.IsNullOrEmpty(value)) return default;
            return JsonConvert.DeserializeObject<T>(value, JsonSettings);
        }
    }
}
