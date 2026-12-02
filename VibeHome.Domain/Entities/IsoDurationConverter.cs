using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;

namespace VibeHome.Domain.Entities
{
    /// <summary>The API (OData) reads and writes durations as ISO 8601, e.g. "PT20M".</summary>
    public class IsoDurationConverter : JsonConverter<TimeSpan>
    {
        public override TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            XmlConvert.ToTimeSpan(reader.GetString()!);

        public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options) =>
            writer.WriteStringValue(XmlConvert.ToString(value));
    }
}
