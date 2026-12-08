using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record FlowTraceNodeActionEvent
{
    /// <summary>
    /// The name of the node that called the operation.
    /// </summary>
    [JsonPropertyName("nodeName")]
    public required string NodeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the operation was called.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// The ID of the request that the node made to the operation.
    /// </summary>
    [JsonPropertyName("requestId")]
    public required string RequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the service that the node called.
    /// </summary>
    [JsonPropertyName("serviceName")]
    public required string ServiceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the operation that the node called.
    /// </summary>
    [JsonPropertyName("operationName")]
    public required string OperationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The request payload sent to the downstream service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operationRequest")]
    public IReadOnlyDictionary<string, JsonElement>? OperationRequest
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The response payload received from the downstream service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operationResponse")]
    public IReadOnlyDictionary<string, JsonElement>? OperationResponse
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowTraceNodeActionEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NodeName.ValueEquals(other.NodeName)
            && Timestamp.ValueEquals(other.Timestamp)
            && RequestId.ValueEquals(other.RequestId)
            && ServiceName.ValueEquals(other.ServiceName)
            && OperationName.ValueEquals(other.OperationName)
            && OperationRequest.ValueEquals(other.OperationRequest)
            && OperationResponse.ValueEquals(other.OperationResponse)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NodeName);
        hash.AddValue(Timestamp);
        hash.AddValue(RequestId);
        hash.AddValue(ServiceName);
        hash.AddValue(OperationName);
        hash.AddValue(OperationRequest);
        hash.AddValue(OperationResponse);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
