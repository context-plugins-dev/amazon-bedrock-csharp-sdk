using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the updated payment connector. Possible values include CREATING, READY, UPDATING, DELETING, CREATE_FAILED, UPDATE_FAILED, and DELETE_FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdatePaymentConnectorResponse>))]
public sealed class StatusUpdatePaymentConnectorResponse : OpenStringEnum<StatusUpdatePaymentConnectorResponse>
{
    private StatusUpdatePaymentConnectorResponse(string value) : base(value)
    {
    }

    public static readonly StatusUpdatePaymentConnectorResponse Creating = new("CREATING");

    public static readonly StatusUpdatePaymentConnectorResponse Updating = new("UPDATING");

    public static readonly StatusUpdatePaymentConnectorResponse Deleting = new("DELETING");

    public static readonly StatusUpdatePaymentConnectorResponse Ready = new("READY");

    public static readonly StatusUpdatePaymentConnectorResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StatusUpdatePaymentConnectorResponse UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusUpdatePaymentConnectorResponse DeleteFailed = new("DELETE_FAILED");

    public static readonly StatusUpdatePaymentConnectorResponse AwsMarketplaceSubscriptionRequired = new(
        "AWS_MARKETPLACE_SUBSCRIPTION_REQUIRED");

    public static readonly StatusUpdatePaymentConnectorResponse PendingAuthentication = new("PENDING_AUTHENTICATION");

    public static readonly StatusUpdatePaymentConnectorResponse Provisioning = new("PROVISIONING");

    public static readonly StatusUpdatePaymentConnectorResponse AuthenticationExpired = new("AUTHENTICATION_EXPIRED");

    public static readonly StatusUpdatePaymentConnectorResponse AuthenticationFailed = new("AUTHENTICATION_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onReady,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleteFailed,
        Func<TResult> onAwsMarketplaceSubscriptionRequired,
        Func<TResult> onPendingAuthentication,
        Func<TResult> onProvisioning,
        Func<TResult> onAuthenticationExpired,
        Func<TResult> onAuthenticationFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Ready => onReady(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == AwsMarketplaceSubscriptionRequired => onAwsMarketplaceSubscriptionRequired(),
            _ when this == PendingAuthentication => onPendingAuthentication(),
            _ when this == Provisioning => onProvisioning(),
            _ when this == AuthenticationExpired => onAuthenticationExpired(),
            _ when this == AuthenticationFailed => onAuthenticationFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onReady,
        Action onCreateFailed,
        Action onUpdateFailed,
        Action onDeleteFailed,
        Action onAwsMarketplaceSubscriptionRequired,
        Action onPendingAuthentication,
        Action onProvisioning,
        Action onAuthenticationExpired,
        Action onAuthenticationFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Ready) onReady();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == AwsMarketplaceSubscriptionRequired) onAwsMarketplaceSubscriptionRequired();
        else if (this == PendingAuthentication) onPendingAuthentication();
        else if (this == Provisioning) onProvisioning();
        else if (this == AuthenticationExpired) onAuthenticationExpired();
        else if (this == AuthenticationFailed) onAuthenticationFailed();
        else otherwise(Value);
    }
}
