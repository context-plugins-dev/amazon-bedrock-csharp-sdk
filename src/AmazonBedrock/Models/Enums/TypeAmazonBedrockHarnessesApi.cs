using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of tool.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockHarnessesApi>))]
public sealed class TypeAmazonBedrockHarnessesApi : OpenStringEnum<TypeAmazonBedrockHarnessesApi>
{
    private TypeAmazonBedrockHarnessesApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockHarnessesApi RemoteMcp = new("remote_mcp");

    public static readonly TypeAmazonBedrockHarnessesApi AgentcoreBrowser = new("agentcore_browser");

    public static readonly TypeAmazonBedrockHarnessesApi AgentcoreGateway = new("agentcore_gateway");

    public static readonly TypeAmazonBedrockHarnessesApi InlineFunction = new("inline_function");

    public static readonly TypeAmazonBedrockHarnessesApi AgentcoreCodeInterpreter = new("agentcore_code_interpreter");

    public TResult Match<TResult>(Func<TResult> onRemoteMcp,
        Func<TResult> onAgentcoreBrowser,
        Func<TResult> onAgentcoreGateway,
        Func<TResult> onInlineFunction,
        Func<TResult> onAgentcoreCodeInterpreter,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RemoteMcp => onRemoteMcp(),
            _ when this == AgentcoreBrowser => onAgentcoreBrowser(),
            _ when this == AgentcoreGateway => onAgentcoreGateway(),
            _ when this == InlineFunction => onInlineFunction(),
            _ when this == AgentcoreCodeInterpreter => onAgentcoreCodeInterpreter(),
            _ => otherwise(Value)
        };

    public void Match(Action onRemoteMcp,
        Action onAgentcoreBrowser,
        Action onAgentcoreGateway,
        Action onInlineFunction,
        Action onAgentcoreCodeInterpreter,
        Action<string> otherwise)
    {
        if (this == RemoteMcp) onRemoteMcp();
        else if (this == AgentcoreBrowser) onAgentcoreBrowser();
        else if (this == AgentcoreGateway) onAgentcoreGateway();
        else if (this == InlineFunction) onInlineFunction();
        else if (this == AgentcoreCodeInterpreter) onAgentcoreCodeInterpreter();
        else otherwise(Value);
    }
}
