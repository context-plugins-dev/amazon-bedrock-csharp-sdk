using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the alias.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentAliasStatusVariantZxoumc>))]
public sealed class AgentAliasStatusVariantZxoumc : OpenStringEnum<AgentAliasStatusVariantZxoumc>
{
    private AgentAliasStatusVariantZxoumc(string value) : base(value)
    {
    }

    public static readonly AgentAliasStatusVariantZxoumc Creating = new("CREATING");

    public static readonly AgentAliasStatusVariantZxoumc Prepared = new("PREPARED");

    public static readonly AgentAliasStatusVariantZxoumc Failed = new("FAILED");

    public static readonly AgentAliasStatusVariantZxoumc Updating = new("UPDATING");

    public static readonly AgentAliasStatusVariantZxoumc Deleting = new("DELETING");

    public static readonly AgentAliasStatusVariantZxoumc Dissociated = new("DISSOCIATED");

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
