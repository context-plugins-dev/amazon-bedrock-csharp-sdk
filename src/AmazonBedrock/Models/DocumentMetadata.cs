using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DocumentMetadata
{
    /// <summary>
    /// The type of the source source from which to add metadata.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeDocumentMetadata Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of objects, each of which defines a metadata attribute to associate with the content to ingest. You define the attributes inline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inlineAttributes")]
    public IReadOnlyList<MetadataAttribute>? InlineAttributes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Location")]
    public CustomS3Location? S3Location { get; init; }

    /// <summary>
    /// Access control list for the document. Used when metadata type is IN_LINE_ATTRIBUTE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessControlList")]
    public IReadOnlyList<DocumentAccessControlEntry>? AccessControlList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DocumentMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && InlineAttributes.ValueEquals(other.InlineAttributes)
            && S3Location.ValueEquals(other.S3Location)
            && AccessControlList.ValueEquals(other.AccessControlList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(InlineAttributes);
        hash.AddValue(S3Location);
        hash.AddValue(AccessControlList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
