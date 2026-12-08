using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The role of the message sender.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoleAmazonBedrockHarnessesApi>))]
public sealed class RoleAmazonBedrockHarnessesApi : OpenStringEnum<RoleAmazonBedrockHarnessesApi>
{
    private RoleAmazonBedrockHarnessesApi(string value) : base(value)
    {
    }

    public static readonly RoleAmazonBedrockHarnessesApi User = new("user");

    public static readonly RoleAmazonBedrockHarnessesApi Assistant = new("assistant");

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
