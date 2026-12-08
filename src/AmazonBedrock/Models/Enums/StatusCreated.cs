using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Job Status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCreated>))]
public sealed class StatusCreated : OpenStringEnum<StatusCreated>
{
    private StatusCreated(string value) : base(value)
    {
    }

    public static readonly StatusCreated Created = new("Created");

    public static readonly StatusCreated InProgress = new("InProgress");

    public static readonly StatusCreated Success = new("Success");

    public static readonly StatusCreated ServiceError = new("ServiceError");

    public static readonly StatusCreated ClientError = new("ClientError");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onInProgress,
        Func<TResult> onSuccess,
        Func<TResult> onServiceError,
        Func<TResult> onClientError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == InProgress => onInProgress(),
            _ when this == Success => onSuccess(),
            _ when this == ServiceError => onServiceError(),
            _ when this == ClientError => onClientError(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onInProgress,
        Action onSuccess,
        Action onServiceError,
        Action onClientError,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == InProgress) onInProgress();
        else if (this == Success) onSuccess();
        else if (this == ServiceError) onServiceError();
        else if (this == ClientError) onClientError();
        else otherwise(Value);
    }
}
