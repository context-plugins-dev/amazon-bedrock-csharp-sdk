using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DataAutomationLibrariesLibraryIngestionJobsRequest
{
    /// <summary>
    /// Idempotency token
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonPropertyName("inputConfiguration")]
    public required InputConfiguration InputConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The entity type for which DataAutomationLibraryIngestionJob is being run
    /// </summary>
    [JsonPropertyName("entityType")]
    public string EntityType { get; } = "VOCABULARY";

    /// <summary>
    /// The operation to be performed by DataAutomationLibraryIngestionJob
    /// </summary>
    [JsonPropertyName("operationType")]
    public required OperationTypeDataAutomationLibrariesLibraryIngestionJobsRequest OperationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outputConfiguration")]
    public required OutputConfiguration OutputConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationConfiguration")]
    public NotificationConfiguration? NotificationConfiguration { get; init; }

    /// <summary>
    /// List of tags
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<BedrockDataAutomationTag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataAutomationLibrariesLibraryIngestionJobsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && InputConfiguration.ValueEquals(other.InputConfiguration)
            && EntityType.ValueEquals(other.EntityType)
            && OperationType.ValueEquals(other.OperationType)
            && OutputConfiguration.ValueEquals(other.OutputConfiguration)
            && NotificationConfiguration.ValueEquals(other.NotificationConfiguration)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(InputConfiguration);
        hash.AddValue(EntityType);
        hash.AddValue(OperationType);
        hash.AddValue(OutputConfiguration);
        hash.AddValue(NotificationConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
