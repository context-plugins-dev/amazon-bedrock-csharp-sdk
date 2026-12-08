using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DeleteCodeInterpreterResponse
{
    /// <summary>
    /// The unique identifier of the deleted code interpreter.
    /// </summary>
    [JsonPropertyName("codeInterpreterId")]
    public required string CodeInterpreterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the code interpreter deletion.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusDeleteCodeInterpreterResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the code interpreter was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
