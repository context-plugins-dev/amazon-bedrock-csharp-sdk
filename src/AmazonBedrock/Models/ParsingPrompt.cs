using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ParsingPrompt
{
    /// <summary>
    /// Instructions for interpreting the contents of a document.
    /// </summary>
    [JsonPropertyName("parsingPromptText")]
    public required string ParsingPromptText
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
