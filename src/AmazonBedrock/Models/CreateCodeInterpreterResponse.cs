using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CreateCodeInterpreterResponse
{
    /// <summary>
    /// The unique identifier of the created code interpreter.
    /// </summary>
    [JsonPropertyName("codeInterpreterId")]
    public required string CodeInterpreterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the created code interpreter.
    /// </summary>
    [JsonPropertyName("codeInterpreterArn")]
    public required string CodeInterpreterArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the code interpreter was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The current status of the code interpreter.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockCodeInterpretersApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
