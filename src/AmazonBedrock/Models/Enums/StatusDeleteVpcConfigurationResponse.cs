using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the VPC configuration. Immediately after a delete request this is DELETING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDeleteVpcConfigurationResponse>))]
public sealed class StatusDeleteVpcConfigurationResponse : OpenStringEnum<StatusDeleteVpcConfigurationResponse>
{
    private StatusDeleteVpcConfigurationResponse(string value) : base(value)
    {
    }

    public static readonly StatusDeleteVpcConfigurationResponse Creating = new("CREATING");

    public static readonly StatusDeleteVpcConfigurationResponse Created = new("CREATED");

    public static readonly StatusDeleteVpcConfigurationResponse Deleting = new("DELETING");

    public static readonly StatusDeleteVpcConfigurationResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StatusDeleteVpcConfigurationResponse DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreated,
        Func<TResult> onDeleting,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Created => onCreated(),
            _ when this == Deleting => onDeleting(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreated,
        Action onDeleting,
        Action onCreateFailed,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Created) onCreated();
        else if (this == Deleting) onDeleting();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
