using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// If this field is set as AMAZON.UserInput, the agent can request the user for additional information when trying to complete a task. The description, apiSchema, and actionGroupExecutor fields must be blank for this action group. During orchestration, if the agent determines that it needs to invoke an API in an action group, but doesn't have enough information to complete the API request, it will invoke this action group instead and return an Observation reprompting the user for more information.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParentActionSignature>))]
public sealed class ParentActionSignature : OpenStringEnum<ParentActionSignature>
{
    private ParentActionSignature(string value) : base(value)
    {
    }

    public static readonly ParentActionSignature AmazonUserInput = new("AMAZON.UserInput");

    public static readonly ParentActionSignature AmazonCodeInterpreter = new("AMAZON.CodeInterpreter");

    public static readonly ParentActionSignature AnthropicComputer = new("ANTHROPIC.Computer");

    public static readonly ParentActionSignature AnthropicBash = new("ANTHROPIC.Bash");

    public static readonly ParentActionSignature AnthropicTextEditor = new("ANTHROPIC.TextEditor");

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
