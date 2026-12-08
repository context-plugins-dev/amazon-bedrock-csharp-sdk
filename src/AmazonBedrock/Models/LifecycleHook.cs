using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LifecycleHook
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("action")]
    public required LifecycleHookAction Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
