using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InvokeAgentRuntimeResponse
{
    /// <summary>
    /// The identifier of the runtime session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimeSessionId")]
    public string? RuntimeSessionId { get; init; }

    /// <summary>
    /// The HTTPS endpoint that addresses this runtime session directly. This value is returned only when the agent runtime is configured with allowed ports and direct runtime access is available for the session. If this value is not present, use InvokeAgentRuntime to communicate with the session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionEndpointUrl")]
    public string? SessionEndpointUrl { get; init; }

    /// <summary>
    /// The identifier of the MCP session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mcpSessionId")]
    public string? McpSessionId { get; init; }

    /// <summary>
    /// The version of the MCP protocol being used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mcpProtocolVersion")]
    public string? McpProtocolVersion { get; init; }

    /// <summary>
    /// The trace identifier for request tracking.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traceId")]
    public string? TraceId { get; init; }

    /// <summary>
    /// The parent trace information for distributed tracing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traceParent")]
    public string? TraceParent { get; init; }

    /// <summary>
    /// The trace state information for distributed tracing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traceState")]
    public string? TraceState { get; init; }

    /// <summary>
    /// Additional context information for distributed tracing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baggage")]
    public string? Baggage { get; init; }

    /// <summary>
    /// The MIME type of the response data. This indicates how to interpret the response data. Common values include application/json for JSON data.
    /// </summary>
    [JsonPropertyName("contentType")]
    public required string ContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The response data from the agent runtime. The format of this data depends on the specific agent configuration and the requested accept type. For most agents, this is a JSON object containing the agent's response to the user's request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("response")]
    public string? Response { get; init; }

    /// <summary>
    /// The HTTP status code of the response. A status code of 200 indicates a successful operation. Other status codes indicate various error conditions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCode")]
    public int? StatusCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
