using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the agent and whether it is ready for use. The following statuses are possible: CREATING – The agent is being created. PREPARING – The agent is being prepared. PREPARED – The agent is prepared and ready to be invoked. NOT_PREPARED – The agent has been created but not yet prepared. FAILED – The agent API operation failed. UPDATING – The agent is being updated. DELETING – The agent is being deleted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentStatus>))]
public sealed class AgentStatus : OpenStringEnum<AgentStatus>
{
    private AgentStatus(string value) : base(value)
    {
    }

    public static readonly AgentStatus Creating = new("CREATING");

    public static readonly AgentStatus Preparing = new("PREPARING");

    public static readonly AgentStatus Prepared = new("PREPARED");

    public static readonly AgentStatus NotPrepared = new("NOT_PREPARED");

    public static readonly AgentStatus Deleting = new("DELETING");

    public static readonly AgentStatus Failed = new("FAILED");

    public static readonly AgentStatus Versioning = new("VERSIONING");

    public static readonly AgentStatus Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onPreparing,
        Func<TResult> onPrepared,
        Func<TResult> onNotPrepared,
        Func<TResult> onDeleting,
        Func<TResult> onFailed,
        Func<TResult> onVersioning,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Preparing => onPreparing(),
            _ when this == Prepared => onPrepared(),
            _ when this == NotPrepared => onNotPrepared(),
            _ when this == Deleting => onDeleting(),
            _ when this == Failed => onFailed(),
            _ when this == Versioning => onVersioning(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onPreparing,
        Action onPrepared,
        Action onNotPrepared,
        Action onDeleting,
        Action onFailed,
        Action onVersioning,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Preparing) onPreparing();
        else if (this == Prepared) onPrepared();
        else if (this == NotPrepared) onNotPrepared();
        else if (this == Deleting) onDeleting();
        else if (this == Failed) onFailed();
        else if (this == Versioning) onVersioning();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
