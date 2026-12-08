using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the rule deletion operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteGatewayRuleResponse>))]
public sealed class StatusDeleteGatewayRuleResponse : OpenStringEnum<StatusDeleteGatewayRuleResponse>
{
    private StatusDeleteGatewayRuleResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeleteGatewayRuleResponse Creating = new("CREATING");

    public static readonly StatusDeleteGatewayRuleResponse Active = new("ACTIVE");

    public static readonly StatusDeleteGatewayRuleResponse Updating = new("UPDATING");

    public static readonly StatusDeleteGatewayRuleResponse Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
