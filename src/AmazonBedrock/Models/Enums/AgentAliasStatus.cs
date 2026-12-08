using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the alias of the agent and whether it is ready for use. The following statuses are possible: CREATING – The agent alias is being created. PREPARED – The agent alias is finished being created or updated and is ready to be invoked. FAILED – The agent alias API operation failed. UPDATING – The agent alias is being updated. DELETING – The agent alias is being deleted. DISSOCIATED - The agent alias has no version associated with it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentAliasStatus>))]
public sealed class AgentAliasStatus : OpenStringEnum<AgentAliasStatus>
{
    private AgentAliasStatus(string value) : base(value)
    {
    }

    public static readonly AgentAliasStatus Creating = new("CREATING");

    public static readonly AgentAliasStatus Prepared = new("PREPARED");

    public static readonly AgentAliasStatus Failed = new("FAILED");

    public static readonly AgentAliasStatus Updating = new("UPDATING");

    public static readonly AgentAliasStatus Deleting = new("DELETING");

    public static readonly AgentAliasStatus Dissociated = new("DISSOCIATED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onPrepared,
        Func<TResult> onFailed,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onDissociated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Prepared => onPrepared(),
            _ when this == Failed => onFailed(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Dissociated => onDissociated(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onPrepared,
        Action onFailed,
        Action onUpdating,
        Action onDeleting,
        Action onDissociated,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Prepared) onPrepared();
        else if (this == Failed) onFailed();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Dissociated) onDissociated();
        else otherwise(Value);
    }
}
