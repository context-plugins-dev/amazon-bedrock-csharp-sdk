using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the agent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentStatusVariantBhalsf>))]
public sealed class AgentStatusVariantBhalsf : OpenStringEnum<AgentStatusVariantBhalsf>
{
    private AgentStatusVariantBhalsf(string value) : base(value)
    {
    }

    public static readonly AgentStatusVariantBhalsf Creating = new("CREATING");

    public static readonly AgentStatusVariantBhalsf Preparing = new("PREPARING");

    public static readonly AgentStatusVariantBhalsf Prepared = new("PREPARED");

    public static readonly AgentStatusVariantBhalsf NotPrepared = new("NOT_PREPARED");

    public static readonly AgentStatusVariantBhalsf Deleting = new("DELETING");

    public static readonly AgentStatusVariantBhalsf Failed = new("FAILED");

    public static readonly AgentStatusVariantBhalsf Versioning = new("VERSIONING");

    public static readonly AgentStatusVariantBhalsf Updating = new("UPDATING");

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
