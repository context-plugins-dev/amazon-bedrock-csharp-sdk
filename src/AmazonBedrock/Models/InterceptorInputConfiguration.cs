using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InterceptorInputConfiguration
{
    /// <summary>
    /// Indicates whether to pass request headers as input into the interceptor. When set to true, request headers will be passed.
    /// </summary>
    [JsonPropertyName("passRequestHeaders")]
    public required bool PassRequestHeaders { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payloadFilter")]
    public InterceptorPayloadFilter? PayloadFilter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
