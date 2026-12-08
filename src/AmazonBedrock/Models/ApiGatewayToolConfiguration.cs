using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ApiGatewayToolConfiguration
{
    /// <summary>
    /// A list of explicit tool definitions with optional custom names and descriptions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toolOverrides")]
    public IReadOnlyList<ApiGatewayToolOverride>? ToolOverrides { get; init; }

    /// <summary>
    /// A list of path and method patterns to expose as tools using metadata from the REST API's OpenAPI specification.
    /// </summary>
    [JsonPropertyName("toolFilters")]
    public required IReadOnlyList<ApiGatewayToolFilter> ToolFilters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiGatewayToolConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ToolOverrides.ValueEquals(other.ToolOverrides)
            && ToolFilters.ValueEquals(other.ToolFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ToolOverrides);
        hash.AddValue(ToolFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
