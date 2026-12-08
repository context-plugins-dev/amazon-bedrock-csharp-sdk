using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DataAutomationLibrary
{
    [JsonPropertyName("libraryArn")]
    public required string LibraryArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    [JsonPropertyName("libraryName")]
    public required string LibraryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("libraryDescription")]
    public string? LibraryDescription { get; init; }

    [JsonPropertyName("status")]
    public required StatusAmazonBedrockDataAutomationLibrariesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityTypes")]
    public IReadOnlyList<EntityTypeInfo>? EntityTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyId")]
    public string? KmsKeyId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsEncryptionContext")]
    public IReadOnlyDictionary<string, string>? KmsEncryptionContext
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataAutomationLibrary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LibraryArn.ValueEquals(other.LibraryArn)
            && CreationTime.ValueEquals(other.CreationTime)
            && LibraryName.ValueEquals(other.LibraryName)
            && LibraryDescription.ValueEquals(other.LibraryDescription)
            && Status.ValueEquals(other.Status)
            && EntityTypes.ValueEquals(other.EntityTypes)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && KmsEncryptionContext.ValueEquals(other.KmsEncryptionContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LibraryArn);
        hash.AddValue(CreationTime);
        hash.AddValue(LibraryName);
        hash.AddValue(LibraryDescription);
        hash.AddValue(Status);
        hash.AddValue(EntityTypes);
        hash.AddValue(KmsKeyId);
        hash.AddValue(KmsEncryptionContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
