using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessesRequest
{
    /// <summary>
    /// The name of the harness. Must start with a letter and contain only alphanumeric characters and underscores.
    /// </summary>
    [JsonPropertyName("harnessName")]
    public required string HarnessName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The ARN of the IAM role that the harness assumes when running. This role must have permissions for the services the agent needs to access, such as Amazon Bedrock for model invocation.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environment")]
    public HarnessEnvironmentProviderRequest? Environment { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentArtifact")]
    public HarnessEnvironmentArtifact? EnvironmentArtifact { get; init; }

    /// <summary>
    /// Environment variables to set in the harness runtime environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizerConfiguration")]
    public AuthorizerConfiguration? AuthorizerConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model")]
    public HarnessModelConfiguration? Model { get; init; }

    /// <summary>
    /// The system prompt that defines the agent's behavior and instructions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("systemPrompt")]
    public IReadOnlyList<HarnessSystemContentBlock>? SystemPrompt { get; init; }

    /// <summary>
    /// The tools available to the agent, such as remote MCP servers, AgentCore Gateway, AgentCore Browser, Code Interpreter, or inline functions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tools")]
    public IReadOnlyList<HarnessTool>? Tools { get; init; }

    /// <summary>
    /// The skills available to the agent. Skills are bundles of files that the agent can pull into its context on demand.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("skills")]
    public IReadOnlyList<HarnessSkill>? Skills { get; init; }

    /// <summary>
    /// The tools that the agent is allowed to use. Supports glob patterns such as * for all tools, @builtin for all built-in tools, or @serverName/toolName for specific MCP server tools.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedTools")]
    public IReadOnlyList<string>? AllowedTools { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public HarnessMemoryConfiguration? Memory { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("truncation")]
    public HarnessTruncationConfiguration? Truncation { get; init; }

    /// <summary>
    /// The lifecycle hooks to run at defined points in the agent loop.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hooks")]
    public IReadOnlyList<HarnessHook>? Hooks { get; init; }

    /// <summary>
    /// The maximum number of iterations the agent loop can execute per invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxIterations")]
    public int? MaxIterations { get; init; }

    /// <summary>
    /// The maximum total number of output tokens the agent can generate across all model calls within a single invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxTokens")]
    public int? MaxTokens { get; init; }

    /// <summary>
    /// The maximum duration in seconds for the agent loop execution per invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; init; }

    /// <summary>
    /// Tags to apply to the harness resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HarnessName.ValueEquals(other.HarnessName)
            && ClientToken.ValueEquals(other.ClientToken)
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
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HarnessName);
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
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
