using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MemoriesIngestRequest
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("source")]
    public required ContentSource Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of when the content occurred.
    /// </summary>
    [JsonPropertyName("contentTimestamp")]
    public required string ContentTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the actor associated with this content. An actor represents an entity that participates in sessions and generates content.
    /// </summary>
    [JsonPropertyName("actorId")]
    public required string ActorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the session that the content belongs to. If not provided, a session identifier is generated and returned in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionId")]
    public string? SessionId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extractionConfig")]
    public ExtractionConfig? ExtractionConfig { get; init; }

    /// <summary>
    /// The key-value metadata to attach to the content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, MetadataValue>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the operation completes no more than one time. If this token matches a previous request, AgentCore ignores the request, but does not return an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemoriesIngestRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Source.ValueEquals(other.Source)
            && ContentTimestamp.ValueEquals(other.ContentTimestamp)
            && ActorId.ValueEquals(other.ActorId)
            && SessionId.ValueEquals(other.SessionId)
            && ExtractionConfig.ValueEquals(other.ExtractionConfig)
            && Metadata.ValueEquals(other.Metadata)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Source);
        hash.AddValue(ContentTimestamp);
        hash.AddValue(ActorId);
        hash.AddValue(SessionId);
        hash.AddValue(ExtractionConfig);
        hash.AddValue(Metadata);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
