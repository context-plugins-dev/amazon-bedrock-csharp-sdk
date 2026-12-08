using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The error code that identifies the type of failure that occurred at the node.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode Validation = new("VALIDATION");

    public static readonly ErrorCode DependencyFailed = new("DEPENDENCY_FAILED");

    public static readonly ErrorCode BadGateway = new("BAD_GATEWAY");

    public static readonly ErrorCode InternalServer = new("INTERNAL_SERVER");

    public TResult Match<TResult>(Func<TResult> onValidation,
        Func<TResult> onDependencyFailed,
        Func<TResult> onBadGateway,
        Func<TResult> onInternalServer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Validation => onValidation(),
            _ when this == DependencyFailed => onDependencyFailed(),
            _ when this == BadGateway => onBadGateway(),
            _ when this == InternalServer => onInternalServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onValidation,
        Action onDependencyFailed,
        Action onBadGateway,
        Action onInternalServer,
        Action<string> otherwise)
    {
        if (this == Validation) onValidation();
        else if (this == DependencyFailed) onDependencyFailed();
        else if (this == BadGateway) onBadGateway();
        else if (this == InternalServer) onInternalServer();
        else otherwise(Value);
    }
}
