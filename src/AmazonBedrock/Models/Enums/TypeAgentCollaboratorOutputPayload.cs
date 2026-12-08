using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAgentCollaboratorOutputPayload>))]
public sealed class TypeAgentCollaboratorOutputPayload : OpenStringEnum<TypeAgentCollaboratorOutputPayload>
{
    private TypeAgentCollaboratorOutputPayload(string value) : base(value)
    {
    }

    public static readonly TypeAgentCollaboratorOutputPayload Text = new("TEXT");

    public static readonly TypeAgentCollaboratorOutputPayload ReturnControl = new("RETURN_CONTROL");

    public TResult Match<TResult>(Func<TResult> onText,
        Func<TResult> onReturnControl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == ReturnControl => onReturnControl(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onReturnControl, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == ReturnControl) onReturnControl();
        else otherwise(Value);
    }
}
