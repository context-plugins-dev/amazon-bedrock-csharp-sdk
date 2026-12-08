using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Optional field to delete a specific DataAutomationProject stage
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProjectStageDataAutomationProjectsRequest>))]
public sealed class ProjectStageDataAutomationProjectsRequest : OpenStringEnum<ProjectStageDataAutomationProjectsRequest>
{
    private ProjectStageDataAutomationProjectsRequest(string value) : base(value)
    {
    }

    public static readonly ProjectStageDataAutomationProjectsRequest Development = new("DEVELOPMENT");

    public static readonly ProjectStageDataAutomationProjectsRequest Live = new("LIVE");

    public TResult Match<TResult>(Func<TResult> onDevelopment, Func<TResult> onLive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Development => onDevelopment(),
            _ when this == Live => onLive(),
            _ => otherwise(Value)
        };

    public void Match(Action onDevelopment, Action onLive, Action<string> otherwise)
    {
        if (this == Development) onDevelopment();
        else if (this == Live) onLive();
        else otherwise(Value);
    }
}
