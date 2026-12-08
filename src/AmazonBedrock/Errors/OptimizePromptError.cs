using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonBedrock.Core.ErrorResponse;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models;

namespace AmazonBedrock.Errors;

public sealed class OptimizePromptError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BadGatewayException> _badGatewayExceptionValue;

    private readonly Optional<BedrockAgentRuntimeInternalServerException> _bedrockAgentRuntimeInternalServerExceptionValue;

    private readonly Optional<DependencyFailedException> _dependencyFailedExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private OptimizePromptError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BadGatewayException> badGatewayExceptionValue,
        Optional<BedrockAgentRuntimeInternalServerException> bedrockAgentRuntimeInternalServerExceptionValue,
        Optional<DependencyFailedException> dependencyFailedExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _badGatewayExceptionValue = badGatewayExceptionValue;
        _bedrockAgentRuntimeInternalServerExceptionValue = bedrockAgentRuntimeInternalServerExceptionValue;
        _dependencyFailedExceptionValue = dependencyFailedExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static OptimizePromptError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static OptimizePromptError AsBadGatewayException(BadGatewayException value) =>
        new(default, Optional<BadGatewayException>.Some(value), default, default, default, default, default);

    private static OptimizePromptError AsBedrockAgentRuntimeInternalServerException(BedrockAgentRuntimeInternalServerException value) =>
        new(
            default,
            default,
            Optional<BedrockAgentRuntimeInternalServerException>.Some(value),
            default,
            default,
            default,
            default);

    private static OptimizePromptError AsDependencyFailedException(DependencyFailedException value) =>
        new(default, default, default, Optional<DependencyFailedException>.Some(value), default, default, default);

    private static OptimizePromptError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default, default);

    private static OptimizePromptError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static OptimizePromptError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value) =>
        _badGatewayExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value) =>
        _bedrockAgentRuntimeInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value) =>
        _dependencyFailedExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BadGatewayException, TResult> onBadGatewayException,
        Func<BedrockAgentRuntimeInternalServerException, TResult> onBedrockAgentRuntimeInternalServerException,
        Func<DependencyFailedException, TResult> onDependencyFailedException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBadGatewayException(out var badGatewayExceptionValue) => onBadGatewayException(
                badGatewayExceptionValue),
            _ when TryGetBedrockAgentRuntimeInternalServerException(
                out var bedrockAgentRuntimeInternalServerExceptionValue) => onBedrockAgentRuntimeInternalServerException(
                bedrockAgentRuntimeInternalServerExceptionValue),
            _ when TryGetDependencyFailedException(
                out var dependencyFailedExceptionValue) => onDependencyFailedException(dependencyFailedExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(OptimizePromptError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BadGatewayException> onBadGatewayException,
        Action<BedrockAgentRuntimeInternalServerException> onBedrockAgentRuntimeInternalServerException,
        Action<DependencyFailedException> onDependencyFailedException,
        Action<ThrottlingException> onThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBadGatewayException(out var badGatewayExceptionValue)) onBadGatewayException(
            badGatewayExceptionValue);
        else if (TryGetBedrockAgentRuntimeInternalServerException(
            out var bedrockAgentRuntimeInternalServerExceptionValue)) onBedrockAgentRuntimeInternalServerException(
            bedrockAgentRuntimeInternalServerExceptionValue);
        else if (TryGetDependencyFailedException(out var dependencyFailedExceptionValue)) onDependencyFailedException(
            dependencyFailedExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(OptimizePromptError)} holds no value.");
    }

    private static Task<OptimizePromptError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            424 => response.Json<DependencyFailedException>().As(AsDependencyFailedException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<BedrockAgentRuntimeInternalServerException>().As(
                AsBedrockAgentRuntimeInternalServerException),
            502 => response.Json<BadGatewayException>().As(AsBadGatewayException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<OptimizePromptError> Response { get; } = new(Create);
}
