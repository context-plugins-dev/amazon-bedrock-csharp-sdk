using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of node. This value must match the name of the key that you provide in the configuration you provide in the FlowNodeConfiguration field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFlowNode>))]
public sealed class TypeFlowNode : OpenStringEnum<TypeFlowNode>
{
    private TypeFlowNode(string value) : base(value)
    {
    }

    public static readonly TypeFlowNode Input = new("Input");

    public static readonly TypeFlowNode Output = new("Output");

    public static readonly TypeFlowNode KnowledgeBase = new("KnowledgeBase");

    public static readonly TypeFlowNode Condition = new("Condition");

    public static readonly TypeFlowNode Lex = new("Lex");

    public static readonly TypeFlowNode Prompt = new("Prompt");

    public static readonly TypeFlowNode LambdaFunction = new("LambdaFunction");

    public static readonly TypeFlowNode Storage = new("Storage");

    public static readonly TypeFlowNode Agent = new("Agent");

    public static readonly TypeFlowNode Retrieval = new("Retrieval");

    public static readonly TypeFlowNode Iterator = new("Iterator");

    public static readonly TypeFlowNode Collector = new("Collector");

    public static readonly TypeFlowNode InlineCode = new("InlineCode");

    public static readonly TypeFlowNode Loop = new("Loop");

    public static readonly TypeFlowNode LoopInput = new("LoopInput");

    public static readonly TypeFlowNode LoopController = new("LoopController");

    public TResult Match<TResult>(Func<TResult> onInput,
        Func<TResult> onOutput,
        Func<TResult> onKnowledgeBase,
        Func<TResult> onCondition,
        Func<TResult> onLex,
        Func<TResult> onPrompt,
        Func<TResult> onLambdaFunction,
        Func<TResult> onStorage,
        Func<TResult> onAgent,
        Func<TResult> onRetrieval,
        Func<TResult> onIterator,
        Func<TResult> onCollector,
        Func<TResult> onInlineCode,
        Func<TResult> onLoop,
        Func<TResult> onLoopInput,
        Func<TResult> onLoopController,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Input => onInput(),
            _ when this == Output => onOutput(),
            _ when this == KnowledgeBase => onKnowledgeBase(),
            _ when this == Condition => onCondition(),
            _ when this == Lex => onLex(),
            _ when this == Prompt => onPrompt(),
            _ when this == LambdaFunction => onLambdaFunction(),
            _ when this == Storage => onStorage(),
            _ when this == Agent => onAgent(),
            _ when this == Retrieval => onRetrieval(),
            _ when this == Iterator => onIterator(),
            _ when this == Collector => onCollector(),
            _ when this == InlineCode => onInlineCode(),
            _ when this == Loop => onLoop(),
            _ when this == LoopInput => onLoopInput(),
            _ when this == LoopController => onLoopController(),
            _ => otherwise(Value)
        };

    public void Match(Action onInput,
        Action onOutput,
        Action onKnowledgeBase,
        Action onCondition,
        Action onLex,
        Action onPrompt,
        Action onLambdaFunction,
        Action onStorage,
        Action onAgent,
        Action onRetrieval,
        Action onIterator,
        Action onCollector,
        Action onInlineCode,
        Action onLoop,
        Action onLoopInput,
        Action onLoopController,
        Action<string> otherwise)
    {
        if (this == Input) onInput();
        else if (this == Output) onOutput();
        else if (this == KnowledgeBase) onKnowledgeBase();
        else if (this == Condition) onCondition();
        else if (this == Lex) onLex();
        else if (this == Prompt) onPrompt();
        else if (this == LambdaFunction) onLambdaFunction();
        else if (this == Storage) onStorage();
        else if (this == Agent) onAgent();
        else if (this == Retrieval) onRetrieval();
        else if (this == Iterator) onIterator();
        else if (this == Collector) onCollector();
        else if (this == InlineCode) onInlineCode();
        else if (this == Loop) onLoop();
        else if (this == LoopInput) onLoopInput();
        else if (this == LoopController) onLoopController();
        else otherwise(Value);
    }
}
