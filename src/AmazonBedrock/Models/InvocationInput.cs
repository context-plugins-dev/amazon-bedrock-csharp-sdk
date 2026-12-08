using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record InvocationInput
{
    /// <summary>
    /// The unique identifier of the trace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traceId")]
    public string? TraceId { get; init; }

    /// <summary>
    /// Specifies whether the agent is invoking an action group or a knowledge base.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("invocationType")]
    public InvocationType? InvocationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionGroupInvocationInput")]
    public ActionGroupInvocationInput? ActionGroupInvocationInput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("knowledgeBaseLookupInput")]
    public KnowledgeBaseLookupInput? KnowledgeBaseLookupInput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeInterpreterInvocationInput")]
    public CodeInterpreterInvocationInput? CodeInterpreterInvocationInput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentCollaboratorInvocationInput")]
    public AgentCollaboratorInvocationInput? AgentCollaboratorInvocationInput { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
