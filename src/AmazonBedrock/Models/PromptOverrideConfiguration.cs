using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PromptOverrideConfiguration
{
    /// <summary>
    /// Contains configurations to override a prompt template in one part of an agent sequence. For more information, see Advanced prompts.
    /// </summary>
    [JsonPropertyName("promptConfigurations")]
    public required IReadOnlyList<PromptConfiguration> PromptConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the Lambda function to use when parsing the raw foundation model output in parts of the agent sequence. If you specify this field, at least one of the promptConfigurations must contain a parserMode value that is set to OVERRIDDEN. For more information, see Parser Lambda function in Amazon Bedrock Agents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrideLambda")]
    public string? OverrideLambda { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PromptOverrideConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PromptConfigurations.ValueEquals(other.PromptConfigurations)
            && OverrideLambda.ValueEquals(other.OverrideLambda)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PromptConfigurations);
        hash.AddValue(OverrideLambda);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
