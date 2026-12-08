using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record FlowCompletionEvent
{
    /// <summary>
    /// The reason that the flow completed.
    /// </summary>
    [JsonPropertyName("completionReason")]
    public required CompletionReason CompletionReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
