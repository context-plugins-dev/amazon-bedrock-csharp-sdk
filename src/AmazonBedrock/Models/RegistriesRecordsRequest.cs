using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RegistriesRecordsRequest
{
    /// <summary>
    /// The name of the registry record.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the registry record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The descriptor type of the registry record. MCP - Model Context Protocol descriptor for MCP-compatible servers and tools. A2A - Agent-to-Agent protocol descriptor. CUSTOM - Custom descriptor type for resources such as APIs, Lambda functions, or servers not conforming to a standard protocol. AGENT_SKILLS - Agent skills descriptor for defining agent skill definitions.
    /// </summary>
    [JsonPropertyName("descriptorType")]
    public required DescriptorTypeRegistriesRecordsRequest DescriptorType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("descriptors")]
    public Descriptors? Descriptors { get; init; }

    /// <summary>
    /// The version of the registry record. Use this to track different versions of the record's content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordVersion")]
    public string? RecordVersion { get; init; }

    /// <summary>
    /// The type of synchronization to use for keeping the record metadata up to date from an external source. Possible values include FROM_URL and NONE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("synchronizationType")]
    public SynchronizationTypeRegistriesRecordsRequest? SynchronizationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("synchronizationConfiguration")]
    public SynchronizationConfiguration? SynchronizationConfiguration { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If you don't specify this field, a value is randomly generated for you. If this token matches a previous request, the service ignores the request, but doesn't return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
