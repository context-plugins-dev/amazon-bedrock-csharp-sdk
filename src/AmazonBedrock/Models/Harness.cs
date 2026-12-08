using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record Harness
{
    /// <summary>
    /// The ID of the harness.
    /// </summary>
    [JsonPropertyName("harnessId")]
    public required string HarnessId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the harness.
    /// </summary>
    [JsonPropertyName("harnessName")]
    public required string HarnessName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the harness.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the harness.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockHarnessesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the harness. Incremented on every successful UpdateHarness.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("harnessVersion")]
    public string? HarnessVersion { get; init; }

    /// <summary>
    /// IAM role the harness assumes when running.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The createdAt time of the harness.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The updatedAt time of the harness.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("model")]
    public required HarnessModelConfiguration Model
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The system prompt of the harness.
    /// </summary>
    [JsonPropertyName("systemPrompt")]
    public required IReadOnlyList<HarnessSystemContentBlock> SystemPrompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tools of the harness.
    /// </summary>
    [JsonPropertyName("tools")]
    public required IReadOnlyList<HarnessTool> Tools
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The skills of the harness.
    /// </summary>
    [JsonPropertyName("skills")]
    public required IReadOnlyList<HarnessSkill> Skills
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The allowed tools of the harness. All tools are allowed by default.
    /// </summary>
    [JsonPropertyName("allowedTools")]
    public required IReadOnlyList<string> AllowedTools
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("truncation")]
    public required HarnessTruncationConfiguration Truncation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("environment")]
    public required HarnessEnvironmentProvider Environment
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentArtifact")]
    public HarnessEnvironmentArtifact? EnvironmentArtifact { get; init; }

    /// <summary>
    /// Environment variables exposed in the environment in which the harness operates.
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
    [JsonPropertyName("memory")]
    public HarnessMemoryConfiguration? Memory { get; init; }

    /// <summary>
    /// The lifecycle hooks configured for the harness.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hooks")]
    public IReadOnlyList<HarnessHook>? Hooks { get; init; }

    /// <summary>
    /// The maximum number of iterations in the agent loop allowed before exiting per invocation.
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
    /// The maximum duration per invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; init; }

    /// <summary>
    /// Reason why create or update operations fail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Harness? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HarnessId.ValueEquals(other.HarnessId)
            && HarnessName.ValueEquals(other.HarnessName)
            && Arn.ValueEquals(other.Arn)
            && Status.ValueEquals(other.Status)
            && HarnessVersion.ValueEquals(other.HarnessVersion)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Model.ValueEquals(other.Model)
            && SystemPrompt.ValueEquals(other.SystemPrompt)
            && Tools.ValueEquals(other.Tools)
            && Skills.ValueEquals(other.Skills)
            && AllowedTools.ValueEquals(other.AllowedTools)
            && Truncation.ValueEquals(other.Truncation)
            && Environment.ValueEquals(other.Environment)
            && EnvironmentArtifact.ValueEquals(other.EnvironmentArtifact)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && AuthorizerConfiguration.ValueEquals(other.AuthorizerConfiguration)
            && Memory.ValueEquals(other.Memory)
            && Hooks.ValueEquals(other.Hooks)
            && MaxIterations.ValueEquals(other.MaxIterations)
            && MaxTokens.ValueEquals(other.MaxTokens)
            && TimeoutSeconds.ValueEquals(other.TimeoutSeconds)
            && FailureReason.ValueEquals(other.FailureReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HarnessId);
        hash.AddValue(HarnessName);
        hash.AddValue(Arn);
        hash.AddValue(Status);
        hash.AddValue(HarnessVersion);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Model);
        hash.AddValue(SystemPrompt);
        hash.AddValue(Tools);
        hash.AddValue(Skills);
        hash.AddValue(AllowedTools);
        hash.AddValue(Truncation);
        hash.AddValue(Environment);
        hash.AddValue(EnvironmentArtifact);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(AuthorizerConfiguration);
        hash.AddValue(Memory);
        hash.AddValue(Hooks);
        hash.AddValue(MaxIterations);
        hash.AddValue(MaxTokens);
        hash.AddValue(TimeoutSeconds);
        hash.AddValue(FailureReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
