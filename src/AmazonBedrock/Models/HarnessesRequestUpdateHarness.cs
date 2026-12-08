using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessesRequestUpdateHarness
{
    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The ARN of the IAM role that the harness assumes when running. If not specified, the existing value is retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environment")]
    public HarnessEnvironmentProviderRequest? Environment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentArtifact")]
    public UpdatedHarnessEnvironmentArtifact? EnvironmentArtifact { get; init; }

    /// <summary>
    /// Environment variables to set in the harness runtime environment. If specified, this replaces all existing environment variables. If not specified, the existing value is retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerConfiguration")]
    public UpdatedAuthorizerConfiguration? AuthorizerConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model")]
    public HarnessModelConfiguration? Model { get; init; }

    /// <summary>
    /// The system prompt that defines the agent's behavior. If not specified, the existing value is retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("systemPrompt")]
    public IReadOnlyList<HarnessSystemContentBlock>? SystemPrompt { get; init; }

    /// <summary>
    /// The tools available to the agent. If specified, this replaces all existing tools. If not specified, the existing value is retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tools")]
    public IReadOnlyList<HarnessTool>? Tools { get; init; }

    /// <summary>
    /// The skills available to the agent. If specified, this replaces all existing skills. If not specified, the existing value is retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("skills")]
    public IReadOnlyList<HarnessSkill>? Skills { get; init; }

    /// <summary>
    /// The tools that the agent is allowed to use. If specified, this replaces all existing allowed tools. If not specified, the existing value is retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedTools")]
    public IReadOnlyList<string>? AllowedTools { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public UpdatedHarnessMemoryConfiguration? Memory { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("truncation")]
    public HarnessTruncationConfiguration? Truncation { get; init; }

    /// <summary>
    /// The lifecycle hooks to run at defined points in the agent loop. If specified, this replaces all existing hooks. If not specified, the existing hooks are retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hooks")]
    public IReadOnlyList<HarnessHook>? Hooks { get; init; }

    /// <summary>
    /// The maximum number of iterations the agent loop can execute per invocation. If not specified, the existing value is retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxIterations")]
    public int? MaxIterations { get; init; }

    /// <summary>
    /// The maximum total number of output tokens the agent can generate across all model calls within a single invocation. If not specified, the existing value is retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxTokens")]
    public int? MaxTokens { get; init; }

    /// <summary>
    /// The maximum duration in seconds for the agent loop execution per invocation. If not specified, the existing value is retained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessesRequestUpdateHarness? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && Environment.ValueEquals(other.Environment)
            && EnvironmentArtifact.ValueEquals(other.EnvironmentArtifact)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && AuthorizerConfiguration.ValueEquals(other.AuthorizerConfiguration)
            && Model.ValueEquals(other.Model)
            && SystemPrompt.ValueEquals(other.SystemPrompt)
            && Tools.ValueEquals(other.Tools)
            && Skills.ValueEquals(other.Skills)
            && AllowedTools.ValueEquals(other.AllowedTools)
            && Memory.ValueEquals(other.Memory)
            && Truncation.ValueEquals(other.Truncation)
            && Hooks.ValueEquals(other.Hooks)
            && MaxIterations.ValueEquals(other.MaxIterations)
            && MaxTokens.ValueEquals(other.MaxTokens)
            && TimeoutSeconds.ValueEquals(other.TimeoutSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(Environment);
        hash.AddValue(EnvironmentArtifact);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(AuthorizerConfiguration);
        hash.AddValue(Model);
        hash.AddValue(SystemPrompt);
        hash.AddValue(Tools);
        hash.AddValue(Skills);
        hash.AddValue(AllowedTools);
        hash.AddValue(Memory);
        hash.AddValue(Truncation);
        hash.AddValue(Hooks);
        hash.AddValue(MaxIterations);
        hash.AddValue(MaxTokens);
        hash.AddValue(TimeoutSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
