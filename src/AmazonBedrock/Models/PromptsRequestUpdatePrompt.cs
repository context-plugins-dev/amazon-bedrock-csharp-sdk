using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PromptsRequestUpdatePrompt
{
    /// <summary>
    /// A name for the prompt.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the prompt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key to encrypt the prompt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerEncryptionKeyArn")]
    public string? CustomerEncryptionKeyArn { get; init; }

    /// <summary>
    /// The name of the default variant for the prompt. This value must match the name field in the relevant PromptVariant object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultVariant")]
    public string? DefaultVariant { get; init; }

    /// <summary>
    /// A list of objects, each containing details about a variant of the prompt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variants")]
    public IReadOnlyList<PromptVariant>? Variants { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PromptsRequestUpdatePrompt? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && CustomerEncryptionKeyArn.ValueEquals(other.CustomerEncryptionKeyArn)
            && DefaultVariant.ValueEquals(other.DefaultVariant)
            && Variants.ValueEquals(other.Variants)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(CustomerEncryptionKeyArn);
        hash.AddValue(DefaultVariant);
        hash.AddValue(Variants);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
