using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RetrievalInstructionContent
{
    /// <summary>
    /// How to interpret and decompose the question, and what to prioritise when searching.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retrievalGuidance")]
    public string? RetrievalGuidance { get; init; }

    /// <summary>
    /// Who the assistant is: identity, tone and language.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("persona")]
    public string? Persona { get; init; }

    /// <summary>
    /// How the answer is structured, including how sources are cited.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answerFormat")]
    public string? AnswerFormat { get; init; }

    /// <summary>
    /// Whether and how to answer: how strongly an answer must be supported, and what to do with questions outside scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answerPolicy")]
    public string? AnswerPolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
