using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the updated OAuth2 credential provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateOauth2CredentialProviderResponse>))]
public sealed class StatusUpdateOauth2CredentialProviderResponse : OpenStringEnum<StatusUpdateOauth2CredentialProviderResponse>
{
    private StatusUpdateOauth2CredentialProviderResponse(string value) : base(value)
    {
    }

    public static readonly StatusUpdateOauth2CredentialProviderResponse Creating = new("CREATING");

    public static readonly StatusUpdateOauth2CredentialProviderResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StatusUpdateOauth2CredentialProviderResponse Updating = new("UPDATING");

    public static readonly StatusUpdateOauth2CredentialProviderResponse UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusUpdateOauth2CredentialProviderResponse Ready = new("READY");

    public static readonly StatusUpdateOauth2CredentialProviderResponse Deleting = new("DELETING");

    public static readonly StatusUpdateOauth2CredentialProviderResponse DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateFailed,
        Func<TResult> onReady,
        Func<TResult> onDeleting,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Ready => onReady(),
            _ when this == Deleting => onDeleting(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreateFailed,
        Action onUpdating,
        Action onUpdateFailed,
        Action onReady,
        Action onDeleting,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == Updating) onUpdating();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Ready) onReady();
        else if (this == Deleting) onDeleting();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
