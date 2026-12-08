using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetExecutionFlowSnapshotResponse
{
    /// <summary>
    /// The unique identifier of the flow.
    /// </summary>
    [JsonPropertyName("flowIdentifier")]
    public required string FlowIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the flow alias used for the flow execution.
    /// </summary>
    [JsonPropertyName("flowAliasIdentifier")]
    public required string FlowAliasIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the flow used for the flow execution.
    /// </summary>
    [JsonPropertyName("flowVersion")]
    public required string FlowVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM service role that's used by the flow execution.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The flow definition used for the flow execution, including the nodes, connections, and configuration at the time when the execution started. The definition returns as a string that follows the structure of a FlowDefinition object.
    /// </summary>
    [JsonPropertyName("definition")]
    public required string Definition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the customer managed KMS key that's used to encrypt the flow snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerEncryptionKeyArn")]
    public string? CustomerEncryptionKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
