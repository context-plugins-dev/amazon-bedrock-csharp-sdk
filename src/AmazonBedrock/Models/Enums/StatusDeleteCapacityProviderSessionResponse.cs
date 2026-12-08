using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the capacity provider session. When the status is Deleting, the session is being deleted and is not available. When the status is Deleted, the session is no longer available.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteCapacityProviderSessionResponse>))]
public sealed class StatusDeleteCapacityProviderSessionResponse : OpenStringEnum<StatusDeleteCapacityProviderSessionResponse>
{
    private StatusDeleteCapacityProviderSessionResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeleteCapacityProviderSessionResponse Provisioning = new("Provisioning");

    public static readonly StatusDeleteCapacityProviderSessionResponse Deprovisioning = new("Deprovisioning");

    public static readonly StatusDeleteCapacityProviderSessionResponse Active = new("Active");

    public static readonly StatusDeleteCapacityProviderSessionResponse Deleting = new("Deleting");

    public static readonly StatusDeleteCapacityProviderSessionResponse Deleted = new("Deleted");

    public static readonly StatusDeleteCapacityProviderSessionResponse Stopped = new("Stopped");

    public TResult Match<TResult>(Func<TResult> onProvisioning,
        Func<TResult> onDeprovisioning,
        Func<TResult> onActive,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provisioning => onProvisioning(),
            _ when this == Deprovisioning => onDeprovisioning(),
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvisioning,
        Action onDeprovisioning,
        Action onActive,
        Action onDeleting,
        Action onDeleted,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Provisioning) onProvisioning();
        else if (this == Deprovisioning) onDeprovisioning();
        else if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
