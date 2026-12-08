using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The MIME type of the document content (e.g., text/plain, application/pdf, text/markdown).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DocumentContentTypeAutomatedReasoningPolicyBuildWorkflowDocument>))]
public sealed class DocumentContentTypeAutomatedReasoningPolicyBuildWorkflowDocument : OpenStringEnum<DocumentContentTypeAutomatedReasoningPolicyBuildWorkflowDocument>
{
    private DocumentContentTypeAutomatedReasoningPolicyBuildWorkflowDocument(string value) : base(value)
    {
    }

    public static readonly DocumentContentTypeAutomatedReasoningPolicyBuildWorkflowDocument Pdf = new("pdf");

    public static readonly DocumentContentTypeAutomatedReasoningPolicyBuildWorkflowDocument Txt = new("txt");

    public TResult Match<TResult>(Func<TResult> onPdf, Func<TResult> onTxt, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pdf => onPdf(),
            _ when this == Txt => onTxt(),
            _ => otherwise(Value)
        };

    public void Match(Action onPdf, Action onTxt, Action<string> otherwise)
    {
        if (this == Pdf) onPdf();
        else if (this == Txt) onTxt();
        else otherwise(Value);
    }
}
