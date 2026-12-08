using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the agent that the version belongs to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentStatusAmazonBedrockAgentversionsApi>))]
public sealed class AgentStatusAmazonBedrockAgentversionsApi : OpenStringEnum<AgentStatusAmazonBedrockAgentversionsApi>
{
    private AgentStatusAmazonBedrockAgentversionsApi(string value) : base(value)
    {
    }

    public static readonly AgentStatusAmazonBedrockAgentversionsApi Creating = new("CREATING");

    public static readonly AgentStatusAmazonBedrockAgentversionsApi Preparing = new("PREPARING");

    public static readonly AgentStatusAmazonBedrockAgentversionsApi Prepared = new("PREPARED");

    public static readonly AgentStatusAmazonBedrockAgentversionsApi NotPrepared = new("NOT_PREPARED");

    public static readonly AgentStatusAmazonBedrockAgentversionsApi Deleting = new("DELETING");

    public static readonly AgentStatusAmazonBedrockAgentversionsApi Failed = new("FAILED");

    public static readonly AgentStatusAmazonBedrockAgentversionsApi Versioning = new("VERSIONING");

    public static readonly AgentStatusAmazonBedrockAgentversionsApi Updating = new("UPDATING");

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
