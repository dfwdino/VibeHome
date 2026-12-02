using System.Text.Json;
using System.Text.Json.Serialization;

namespace VibeHome.Infrastructure.HttpServices
{
    /// <summary>JSON settings for everything sent to the API.</summary>
    public static class ApiJson
    {
        public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
        {
            Converters = { new ZonedDateTimeConverter() }
        };

        // The API (OData) rejects dates that have no time zone, which is what a date picker produces.
        private sealed class ZonedDateTimeConverter : JsonConverter<DateTime>
        {
            public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
                reader.GetDateTime();

            public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
            {
                if (value.Kind == DateTimeKind.Unspecified)
                {
                    // Empty dates go as UTC; real ones are the local clock time.
                    value = DateTime.SpecifyKind(value, value.Year <= 1 ? DateTimeKind.Utc : DateTimeKind.Local);
                }
                writer.WriteStringValue(value);
            }
        }
    }
}
