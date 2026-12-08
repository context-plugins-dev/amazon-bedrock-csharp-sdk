using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of the target.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetTypeAmazonBedrockTargetsApi>))]
public sealed class TargetTypeAmazonBedrockTargetsApi : OpenStringEnum<TargetTypeAmazonBedrockTargetsApi>
{
    private TargetTypeAmazonBedrockTargetsApi(string value) : base(value)
    {
    }

    public static readonly TargetTypeAmazonBedrockTargetsApi OpenApiSchema = new("OPEN_API_SCHEMA");

    public static readonly TargetTypeAmazonBedrockTargetsApi SmithyModel = new("SMITHY_MODEL");

    public static readonly TargetTypeAmazonBedrockTargetsApi McpServer = new("MCP_SERVER");

    public static readonly TargetTypeAmazonBedrockTargetsApi Lambda = new("LAMBDA");

    public static readonly TargetTypeAmazonBedrockTargetsApi ApiGateway = new("API_GATEWAY");

    public static readonly TargetTypeAmazonBedrockTargetsApi Connector = new("CONNECTOR");

    public static readonly TargetTypeAmazonBedrockTargetsApi AgentcoreRuntime = new("AGENTCORE_RUNTIME");

    public static readonly TargetTypeAmazonBedrockTargetsApi Passthrough = new("PASSTHROUGH");

    public static readonly TargetTypeAmazonBedrockTargetsApi Provider = new("PROVIDER");

    public static readonly TargetTypeAmazonBedrockTargetsApi HttpConnector = new("HTTP_CONNECTOR");

    public TResult Match<TResult>(Func<TResult> onOpenApiSchema,
        Func<TResult> onSmithyModel,
        Func<TResult> onMcpServer,
        Func<TResult> onLambda,
        Func<TResult> onApiGateway,
        Func<TResult> onConnector,
        Func<TResult> onAgentcoreRuntime,
        Func<TResult> onPassthrough,
        Func<TResult> onProvider,
        Func<TResult> onHttpConnector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpenApiSchema => onOpenApiSchema(),
            _ when this == SmithyModel => onSmithyModel(),
            _ when this == McpServer => onMcpServer(),
            _ when this == Lambda => onLambda(),
            _ when this == ApiGateway => onApiGateway(),
            _ when this == Connector => onConnector(),
            _ when this == AgentcoreRuntime => onAgentcoreRuntime(),
            _ when this == Passthrough => onPassthrough(),
            _ when this == Provider => onProvider(),
            _ when this == HttpConnector => onHttpConnector(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenApiSchema,
        Action onSmithyModel,
        Action onMcpServer,
        Action onLambda,
        Action onApiGateway,
        Action onConnector,
        Action onAgentcoreRuntime,
        Action onPassthrough,
        Action onProvider,
        Action onHttpConnector,
        Action<string> otherwise)
    {
        if (this == OpenApiSchema) onOpenApiSchema();
        else if (this == SmithyModel) onSmithyModel();
        else if (this == McpServer) onMcpServer();
        else if (this == Lambda) onLambda();
        else if (this == ApiGateway) onApiGateway();
        else if (this == Connector) onConnector();
        else if (this == AgentcoreRuntime) onAgentcoreRuntime();
        else if (this == Passthrough) onPassthrough();
        else if (this == Provider) onProvider();
        else if (this == HttpConnector) onHttpConnector();
        else otherwise(Value);
    }
}
