using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockAgentcoreControlBrowserEnterprisePolicy
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("location")]
    public required BedrockAgentcoreControlResourceLocation Location
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of browser enterprise policy. Available values are MANAGED and RECOMMENDED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeAmazonBedrockBrowsersApi? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
