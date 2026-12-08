using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessesInvokeRequest
{
    /// <summary>
    /// The messages to send to the agent.
    /// </summary>
    [JsonPropertyName("messages")]
    public required IReadOnlyList<HarnessMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model")]
    public HarnessModelConfiguration? Model { get; init; }

    /// <summary>
    /// The system prompt to use for this invocation. If specified, overrides the harness default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("systemPrompt")]
    public IReadOnlyList<HarnessSystemContentBlock>? SystemPrompt { get; init; }

    /// <summary>
    /// The tools available to the agent for this invocation. If specified, overrides the harness default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tools")]
    public IReadOnlyList<HarnessTool>? Tools { get; init; }

    /// <summary>
    /// The skills available to the agent for this invocation. If specified, overrides the harness default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("skills")]
    public IReadOnlyList<HarnessSkill>? Skills { get; init; }

    /// <summary>
    /// The tools that the agent is allowed to use for this invocation. If specified, overrides the harness default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedTools")]
    public IReadOnlyList<string>? AllowedTools { get; init; }

    /// <summary>
    /// The maximum number of iterations the agent loop can execute. If specified, overrides the harness default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxIterations")]
    public int? MaxIterations { get; init; }

    /// <summary>
    /// The maximum number of tokens the agent can generate per iteration. If specified, overrides the harness default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxTokens")]
    public int? MaxTokens { get; init; }

    /// <summary>
    /// The maximum duration in seconds for the agent loop execution. If specified, overrides the harness default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; init; }

    /// <summary>
    /// The actor ID for memory operations. Overrides the actor ID configured on the harness.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actorId")]
    public string? ActorId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessesInvokeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Messages.ValueEquals(other.Messages)
            && Model.ValueEquals(other.Model)
            && SystemPrompt.ValueEquals(other.SystemPrompt)
            && Tools.ValueEquals(other.Tools)
            && Skills.ValueEquals(other.Skills)
            && AllowedTools.ValueEquals(other.AllowedTools)
            && MaxIterations.ValueEquals(other.MaxIterations)
            && MaxTokens.ValueEquals(other.MaxTokens)
            && TimeoutSeconds.ValueEquals(other.TimeoutSeconds)
            && ActorId.ValueEquals(other.ActorId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Messages);
        hash.AddValue(Model);
        hash.AddValue(SystemPrompt);
        hash.AddValue(Tools);
        hash.AddValue(Skills);
        hash.AddValue(AllowedTools);
        hash.AddValue(MaxIterations);
        hash.AddValue(MaxTokens);
        hash.AddValue(TimeoutSeconds);
        hash.AddValue(ActorId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
