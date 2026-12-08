using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the VPC configuration. Immediately after creation this is CREATING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockVpcconfigurationsApi>))]
public sealed class StatusAmazonBedrockVpcconfigurationsApi : OpenStringEnum<StatusAmazonBedrockVpcconfigurationsApi>
{
    private StatusAmazonBedrockVpcconfigurationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockVpcconfigurationsApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockVpcconfigurationsApi Created = new("CREATED");

    public static readonly StatusAmazonBedrockVpcconfigurationsApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockVpcconfigurationsApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAmazonBedrockVpcconfigurationsApi DeleteFailed = new("DELETE_FAILED");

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
