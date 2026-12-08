using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FlowTraceNodeOutputNext
{
    /// <summary>
    /// The name of the next node that receives the output data.
    /// </summary>
    [JsonPropertyName("nodeName")]
    public required string NodeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the input field in the next node that receives the data.
    /// </summary>
    [JsonPropertyName("inputFieldName")]
    public required string InputFieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
