using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record McpGatewayConfiguration
{
    /// <summary>
    /// The supported versions of the Model Context Protocol. This field specifies which versions of the protocol the gateway can use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedVersions")]
    public IReadOnlyList<string>? SupportedVersions { get; init; }

    /// <summary>
    /// The instructions for using the Model Context Protocol gateway. These instructions provide guidance on how to interact with the gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instructions")]
    public string? Instructions { get; init; }

    /// <summary>
    /// The search type for the Model Context Protocol gateway. This field specifies how the gateway handles search operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("searchType")]
    public SearchType? SearchType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionConfiguration")]
    public SessionConfiguration? SessionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streamingConfiguration")]
    public StreamingConfiguration? StreamingConfiguration { get; init; }

    /// <summary>
    /// Specifies whether the gateway disables pagination for the Model Context Protocol (MCP) tools/list operation. When set to true, the gateway returns the complete list of tools in a single response without a pagination cursor. When set to false or omitted, the gateway returns tools in paginated responses. For information about changing this value on an existing gateway, see UpdateGateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disableMcpListToolsPagination")]
    public bool? DisableMcpListToolsPagination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(McpGatewayConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SupportedVersions.ValueEquals(other.SupportedVersions)
            && Instructions.ValueEquals(other.Instructions)
            && SearchType.ValueEquals(other.SearchType)
            && SessionConfiguration.ValueEquals(other.SessionConfiguration)
            && StreamingConfiguration.ValueEquals(other.StreamingConfiguration)
            && DisableMcpListToolsPagination.ValueEquals(other.DisableMcpListToolsPagination)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SupportedVersions);
        hash.AddValue(Instructions);
        hash.AddValue(SearchType);
        hash.AddValue(SessionConfiguration);
        hash.AddValue(StreamingConfiguration);
        hash.AddValue(DisableMcpListToolsPagination);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
