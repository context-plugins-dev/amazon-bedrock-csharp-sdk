using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ChatPromptTemplateConfiguration
{
    /// <summary>
    /// Contains messages in the chat for the prompt.
    /// </summary>
    [JsonPropertyName("messages")]
    public required IReadOnlyList<BedrockAgentMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Contains system prompts to provide context to the model or to describe how it should behave.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("system")]
    public IReadOnlyList<BedrockAgentSystemContentBlock>? System { get; init; }

    /// <summary>
    /// An array of the variables in the prompt template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputVariables")]
    public IReadOnlyList<PromptInputVariable>? InputVariables { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toolConfiguration")]
    public BedrockAgentToolConfiguration? ToolConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ChatPromptTemplateConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Messages.ValueEquals(other.Messages)
            && System.ValueEquals(other.System)
            && InputVariables.ValueEquals(other.InputVariables)
            && ToolConfiguration.ValueEquals(other.ToolConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Messages);
        hash.AddValue(System);
        hash.AddValue(InputVariables);
        hash.AddValue(ToolConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
