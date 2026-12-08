using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The current status of the updated AgentCore Runtime endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateAgentRuntimeEndpointResponse>))]
public sealed class StatusUpdateAgentRuntimeEndpointResponse : OpenStringEnum<StatusUpdateAgentRuntimeEndpointResponse>
{
    private StatusUpdateAgentRuntimeEndpointResponse(string value) : base(value)
    {
    }

    public static readonly StatusUpdateAgentRuntimeEndpointResponse Creating = new("CREATING");

    public static readonly StatusUpdateAgentRuntimeEndpointResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StatusUpdateAgentRuntimeEndpointResponse Updating = new("UPDATING");

    public static readonly StatusUpdateAgentRuntimeEndpointResponse UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusUpdateAgentRuntimeEndpointResponse Ready = new("READY");

    public static readonly StatusUpdateAgentRuntimeEndpointResponse Deleting = new("DELETING");

    public static readonly StatusUpdateAgentRuntimeEndpointResponse DeleteFailed = new("DELETE_FAILED");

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
