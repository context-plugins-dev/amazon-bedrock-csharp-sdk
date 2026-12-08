using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current step in the retrieval process.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Step>))]
public sealed class Step : OpenStringEnum<Step>
{
    private Step(string value) : base(value)
    {
    }

    public static readonly Step Planning = new("Planning");

    public static readonly Step Retrieval = new("Retrieval");

    public static readonly Step SpeculativeRetrieval = new("SpeculativeRetrieval");

    public static readonly Step FullDocumentExpansion = new("FullDocumentExpansion");

    public static readonly Step SessionHistoryLoad = new("SessionHistoryLoad");

    public static readonly Step CodeExecution = new("CodeExecution");

    public TResult Match<TResult>(Func<TResult> onPlanning,
        Func<TResult> onRetrieval,
        Func<TResult> onSpeculativeRetrieval,
        Func<TResult> onFullDocumentExpansion,
        Func<TResult> onSessionHistoryLoad,
        Func<TResult> onCodeExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Planning => onPlanning(),
            _ when this == Retrieval => onRetrieval(),
            _ when this == SpeculativeRetrieval => onSpeculativeRetrieval(),
            _ when this == FullDocumentExpansion => onFullDocumentExpansion(),
            _ when this == SessionHistoryLoad => onSessionHistoryLoad(),
            _ when this == CodeExecution => onCodeExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlanning,
        Action onRetrieval,
        Action onSpeculativeRetrieval,
        Action onFullDocumentExpansion,
        Action onSessionHistoryLoad,
        Action onCodeExecution,
        Action<string> otherwise)
    {
        if (this == Planning) onPlanning();
        else if (this == Retrieval) onRetrieval();
        else if (this == SpeculativeRetrieval) onSpeculativeRetrieval();
        else if (this == FullDocumentExpansion) onFullDocumentExpansion();
        else if (this == SessionHistoryLoad) onSessionHistoryLoad();
        else if (this == CodeExecution) onCodeExecution();
        else otherwise(Value);
    }
}
