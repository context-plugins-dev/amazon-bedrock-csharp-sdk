using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Update the built-in or computer use action for this action group. If you specify a value, you must leave the description, apiSchema, and actionGroupExecutor fields empty for this action group. To allow your agent to request the user for additional information when trying to complete a task, set this field to AMAZON.UserInput. To allow your agent to generate, run, and troubleshoot code when trying to complete a task, set this field to AMAZON.CodeInterpreter. To allow your agent to use an Anthropic computer use tool, specify one of the following values. Computer use is a new Anthropic Claude mod
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParentActionGroupSignatureAgentsAgentversionsActiongroupsActionGroupIdRequest>))]
public sealed class ParentActionGroupSignatureAgentsAgentversionsActiongroupsActionGroupIdRequest : OpenStringEnum<ParentActionGroupSignatureAgentsAgentversionsActiongroupsActionGroupIdRequest>
{
    private ParentActionGroupSignatureAgentsAgentversionsActiongroupsActionGroupIdRequest(string value) : base(value)
    {
    }

    public static readonly ParentActionGroupSignatureAgentsAgentversionsActiongroupsActionGroupIdRequest AmazonUserInput = new(
        "AMAZON.UserInput");

    public static readonly ParentActionGroupSignatureAgentsAgentversionsActiongroupsActionGroupIdRequest AmazonCodeInterpreter = new(
        "AMAZON.CodeInterpreter");

    public static readonly ParentActionGroupSignatureAgentsAgentversionsActiongroupsActionGroupIdRequest AnthropicComputer = new(
        "ANTHROPIC.Computer");

    public static readonly ParentActionGroupSignatureAgentsAgentversionsActiongroupsActionGroupIdRequest AnthropicBash = new(
        "ANTHROPIC.Bash");

    public static readonly ParentActionGroupSignatureAgentsAgentversionsActiongroupsActionGroupIdRequest AnthropicTextEditor = new(
        "ANTHROPIC.TextEditor");

    public TResult Match<TResult>(Func<TResult> onAmazonUserInput,
        Func<TResult> onAmazonCodeInterpreter,
        Func<TResult> onAnthropicComputer,
        Func<TResult> onAnthropicBash,
        Func<TResult> onAnthropicTextEditor,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonUserInput => onAmazonUserInput(),
            _ when this == AmazonCodeInterpreter => onAmazonCodeInterpreter(),
            _ when this == AnthropicComputer => onAnthropicComputer(),
            _ when this == AnthropicBash => onAnthropicBash(),
            _ when this == AnthropicTextEditor => onAnthropicTextEditor(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonUserInput,
        Action onAmazonCodeInterpreter,
        Action onAnthropicComputer,
        Action onAnthropicBash,
        Action onAnthropicTextEditor,
        Action<string> otherwise)
    {
        if (this == AmazonUserInput) onAmazonUserInput();
        else if (this == AmazonCodeInterpreter) onAmazonCodeInterpreter();
        else if (this == AnthropicComputer) onAnthropicComputer();
        else if (this == AnthropicBash) onAnthropicBash();
        else if (this == AnthropicTextEditor) onAnthropicTextEditor();
        else otherwise(Value);
    }
}
