using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RetrieveAndGenerateResponse
{
    /// <summary>
    /// The unique identifier of the session. When you first make a RetrieveAndGenerate request, Amazon Bedrock automatically generates this value. You must reuse this value for all subsequent requests in the same conversational session. This value allows Amazon Bedrock to maintain context and knowledge from previous interactions. You can't explicitly set the sessionId yourself.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("output")]
    public required RetrieveAndGenerateOutput Output
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of segments of the generated response that are based on sources in the knowledge base, alongside information about the sources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("citations")]
    public IReadOnlyList<BedrockAgentRuntimeCitation>? Citations { get; init; }

    /// <summary>
    /// Specifies if there is a guardrail intervention in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrailAction")]
    public GuardrailAction? GuardrailAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RetrieveAndGenerateResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionId.ValueEquals(other.SessionId)
            && Output.ValueEquals(other.Output)
            && Citations.ValueEquals(other.Citations)
            && GuardrailAction.ValueEquals(other.GuardrailAction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionId);
        hash.AddValue(Output);
        hash.AddValue(Citations);
        hash.AddValue(GuardrailAction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
