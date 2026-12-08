using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the updated gateway.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateGatewayResponse>))]
public sealed class StatusUpdateGatewayResponse : OpenStringEnum<StatusUpdateGatewayResponse>
{
    private StatusUpdateGatewayResponse(string value) : base(value)
    {
    }

    public static readonly StatusUpdateGatewayResponse Creating = new("CREATING");

    public static readonly StatusUpdateGatewayResponse Updating = new("UPDATING");

    public static readonly StatusUpdateGatewayResponse UpdateUnsuccessful = new("UPDATE_UNSUCCESSFUL");

    public static readonly StatusUpdateGatewayResponse Deleting = new("DELETING");

    public static readonly StatusUpdateGatewayResponse Ready = new("READY");

    public static readonly StatusUpdateGatewayResponse Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateUnsuccessful,
        Func<TResult> onDeleting,
        Func<TResult> onReady,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateUnsuccessful => onUpdateUnsuccessful(),
            _ when this == Deleting => onDeleting(),
            _ when this == Ready => onReady(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onUpdateUnsuccessful,
        Action onDeleting,
        Action onReady,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == UpdateUnsuccessful) onUpdateUnsuccessful();
        else if (this == Deleting) onDeleting();
        else if (this == Ready) onReady();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
