using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the custom model deployment. Possible values are: CREATING - The deployment is being set up and prepared for inference. ACTIVE - The deployment is ready and available for inference requests. FAILED - The deployment failed to be created or became unavailable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetCustomModelDeploymentResponse>))]
public sealed class StatusGetCustomModelDeploymentResponse : OpenStringEnum<StatusGetCustomModelDeploymentResponse>
{
    private StatusGetCustomModelDeploymentResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetCustomModelDeploymentResponse Creating = new("Creating");

    public static readonly StatusGetCustomModelDeploymentResponse Active = new("Active");

    public static readonly StatusGetCustomModelDeploymentResponse Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onActive, Action onFailed, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
