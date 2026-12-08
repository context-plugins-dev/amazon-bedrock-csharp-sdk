using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record WafConfiguration
{
    /// <summary>
    /// The failure mode that determines how the gateway handles requests when Amazon Web Services WAF is unreachable or times out. Valid values include: FAIL_CLOSE - The gateway blocks requests when Amazon Web Services WAF cannot be evaluated. FAIL_OPEN - The gateway allows requests when Amazon Web Services WAF cannot be evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureMode")]
    public FailureMode? FailureMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
