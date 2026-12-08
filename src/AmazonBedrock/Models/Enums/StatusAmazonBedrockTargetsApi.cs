using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the target.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockTargetsApi>))]
public sealed class StatusAmazonBedrockTargetsApi : OpenStringEnum<StatusAmazonBedrockTargetsApi>
{
    private StatusAmazonBedrockTargetsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockTargetsApi Creating = new("CREATING");

    public static readonly StatusAmazonBedrockTargetsApi Updating = new("UPDATING");

    public static readonly StatusAmazonBedrockTargetsApi UpdateUnsuccessful = new("UPDATE_UNSUCCESSFUL");

    public static readonly StatusAmazonBedrockTargetsApi Deleting = new("DELETING");

    public static readonly StatusAmazonBedrockTargetsApi Ready = new("READY");

    public static readonly StatusAmazonBedrockTargetsApi Failed = new("FAILED");

    public static readonly StatusAmazonBedrockTargetsApi Synchronizing = new("SYNCHRONIZING");

    public static readonly StatusAmazonBedrockTargetsApi SynchronizeUnsuccessful = new("SYNCHRONIZE_UNSUCCESSFUL");

    public static readonly StatusAmazonBedrockTargetsApi CreatePendingAuth = new("CREATE_PENDING_AUTH");

    public static readonly StatusAmazonBedrockTargetsApi UpdatePendingAuth = new("UPDATE_PENDING_AUTH");

    public static readonly StatusAmazonBedrockTargetsApi SynchronizePendingAuth = new("SYNCHRONIZE_PENDING_AUTH");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onUpdateUnsuccessful,
        Func<TResult> onDeleting,
        Func<TResult> onReady,
        Func<TResult> onFailed,
        Func<TResult> onSynchronizing,
        Func<TResult> onSynchronizeUnsuccessful,
        Func<TResult> onCreatePendingAuth,
        Func<TResult> onUpdatePendingAuth,
        Func<TResult> onSynchronizePendingAuth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == UpdateUnsuccessful => onUpdateUnsuccessful(),
            _ when this == Deleting => onDeleting(),
            _ when this == Ready => onReady(),
            _ when this == Failed => onFailed(),
            _ when this == Synchronizing => onSynchronizing(),
            _ when this == SynchronizeUnsuccessful => onSynchronizeUnsuccessful(),
            _ when this == CreatePendingAuth => onCreatePendingAuth(),
            _ when this == UpdatePendingAuth => onUpdatePendingAuth(),
            _ when this == SynchronizePendingAuth => onSynchronizePendingAuth(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onUpdateUnsuccessful,
        Action onDeleting,
        Action onReady,
        Action onFailed,
        Action onSynchronizing,
        Action onSynchronizeUnsuccessful,
        Action onCreatePendingAuth,
        Action onUpdatePendingAuth,
        Action onSynchronizePendingAuth,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == UpdateUnsuccessful) onUpdateUnsuccessful();
        else if (this == Deleting) onDeleting();
        else if (this == Ready) onReady();
        else if (this == Failed) onFailed();
        else if (this == Synchronizing) onSynchronizing();
        else if (this == SynchronizeUnsuccessful) onSynchronizeUnsuccessful();
        else if (this == CreatePendingAuth) onCreatePendingAuth();
        else if (this == UpdatePendingAuth) onUpdatePendingAuth();
        else if (this == SynchronizePendingAuth) onSynchronizePendingAuth();
        else otherwise(Value);
    }
}
