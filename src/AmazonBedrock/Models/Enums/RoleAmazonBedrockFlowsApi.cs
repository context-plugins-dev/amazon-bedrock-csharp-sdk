using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The role that the message belongs to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleAmazonBedrockFlowsApi>))]
public sealed class RoleAmazonBedrockFlowsApi : OpenStringEnum<RoleAmazonBedrockFlowsApi>
{
    private RoleAmazonBedrockFlowsApi(string value) : base(value)
    {
    }

    public static readonly RoleAmazonBedrockFlowsApi User = new("user");

    public static readonly RoleAmazonBedrockFlowsApi Assistant = new("assistant");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onAssistant, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Assistant => onAssistant(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onAssistant, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Assistant) onAssistant();
        else otherwise(Value);
    }
}
