using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MondoCore.Configuration
{
    internal sealed class Configuration : List<Configuration.Entry>
    {
        internal sealed class Entry
        {
            [JsonPropertyName("name")]
            public string?  Name        { get; set; }

            [JsonPropertyName("type")]
            public string?  Type        { get; set; }

            [JsonPropertyName("required")]
            public bool     Required    { get; set; } = true;

            [JsonPropertyName("startswith")]
            public string?  StartsWith  { get; set; }

            [JsonPropertyName("endswith")]
            public string?  EndsWith    { get; set; }

            [JsonPropertyName("contains")]
            public string?  Contains    { get; set; }

            [JsonPropertyName("oneof")]
            public string?  OneOf       { get; set; }

            [JsonPropertyName("min")]
            public double?  Min         { get; set; }

            [JsonPropertyName("max")]
            public double?  Max         { get; set; }

            [JsonPropertyName("pattern")]
            public string?  Pattern     { get; set; }
        }
    }
}
