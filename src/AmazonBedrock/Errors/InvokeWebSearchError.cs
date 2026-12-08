using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonBedrock.Core.ErrorResponse;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models;

namespace AmazonBedrock.Errors;

public sealed class InvokeWebSearchError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BedrockAgentcoreServiceUnavailableException> _bedrockAgentcoreServiceUnavailableExceptionValue;

    private readonly Optional<BedrockAgentcoreValidationException> _bedrockAgentcoreValidationExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private InvokeWebSearchError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BedrockAgentcoreServiceUnavailableException> bedrockAgentcoreServiceUnavailableExceptionValue,
        Optional<BedrockAgentcoreValidationException> bedrockAgentcoreValidationExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _bedrockAgentcoreServiceUnavailableExceptionValue = bedrockAgentcoreServiceUnavailableExceptionValue;
        _bedrockAgentcoreValidationExceptionValue = bedrockAgentcoreValidationExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static InvokeWebSearchError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static InvokeWebSearchError AsBedrockAgentcoreServiceUnavailableException(BedrockAgentcoreServiceUnavailableException value) =>
        new(
            default,
            Optional<BedrockAgentcoreServiceUnavailableException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static InvokeWebSearchError AsBedrockAgentcoreValidationException(BedrockAgentcoreValidationException value) =>
        new(
            default,
            default,
            Optional<BedrockAgentcoreValidationException>.Some(value),
            default,
            default,
            default,
            default);

    private static InvokeWebSearchError AsInternalServerException(InternalServerException value) =>
        new(default, default, default, Optional<InternalServerException>.Some(value), default, default, default);

    private static InvokeWebSearchError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default);

    private static InvokeWebSearchError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static InvokeWebSearchError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockAgentcoreServiceUnavailableException([NotNullWhen(true)] out BedrockAgentcoreServiceUnavailableException? value) =>
        _bedrockAgentcoreServiceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value) =>
        _bedrockAgentcoreValidationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BedrockAgentcoreServiceUnavailableException, TResult> onBedrockAgentcoreServiceUnavailableException,
        Func<BedrockAgentcoreValidationException, TResult> onBedrockAgentcoreValidationException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBedrockAgentcoreServiceUnavailableException(
                out var bedrockAgentcoreServiceUnavailableExceptionValue) => onBedrockAgentcoreServiceUnavailableException(
                bedrockAgentcoreServiceUnavailableExceptionValue),
            _ when TryGetBedrockAgentcoreValidationException(
                out var bedrockAgentcoreValidationExceptionValue) => onBedrockAgentcoreValidationException(
                bedrockAgentcoreValidationExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(InvokeWebSearchError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BedrockAgentcoreServiceUnavailableException> onBedrockAgentcoreServiceUnavailableException,
        Action<BedrockAgentcoreValidationException> onBedrockAgentcoreValidationException,
        Action<InternalServerException> onInternalServerException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBedrockAgentcoreServiceUnavailableException(
            out var bedrockAgentcoreServiceUnavailableExceptionValue)) onBedrockAgentcoreServiceUnavailableException(
            bedrockAgentcoreServiceUnavailableExceptionValue);
        else if (TryGetBedrockAgentcoreValidationException(
            out var bedrockAgentcoreValidationExceptionValue)) onBedrockAgentcoreValidationException(
            bedrockAgentcoreValidationExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(InvokeWebSearchError)} holds no value.");
    }

    private static Task<InvokeWebSearchError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BedrockAgentcoreValidationException>().As(AsBedrockAgentcoreValidationException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            503 => response.Json<BedrockAgentcoreServiceUnavailableException>().As(
                AsBedrockAgentcoreServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<InvokeWebSearchError> Response { get; } = new(Create);
}
