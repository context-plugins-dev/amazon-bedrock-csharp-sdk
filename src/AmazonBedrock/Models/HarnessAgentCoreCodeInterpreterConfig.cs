using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessAgentCoreCodeInterpreterConfig
{
    /// <summary>
    /// If not populated, the built-in Code Interpreter ARN is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeInterpreterArn")]
    public string? CodeInterpreterArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
