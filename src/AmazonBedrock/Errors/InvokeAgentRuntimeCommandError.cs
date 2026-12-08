using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonBedrock.Core.ErrorResponse;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models;

namespace AmazonBedrock.Errors;

public sealed class InvokeAgentRuntimeCommandError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BedrockAgentcoreValidationException> _bedrockAgentcoreValidationExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<RetryableConflictException> _retryableConflictExceptionValue;

    private readonly Optional<RuntimeClientError> _runtimeClientErrorValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private InvokeAgentRuntimeCommandError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BedrockAgentcoreValidationException> bedrockAgentcoreValidationExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RetryableConflictException> retryableConflictExceptionValue,
        Optional<RuntimeClientError> runtimeClientErrorValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _bedrockAgentcoreValidationExceptionValue = bedrockAgentcoreValidationExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _retryableConflictExceptionValue = retryableConflictExceptionValue;
        _runtimeClientErrorValue = runtimeClientErrorValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static InvokeAgentRuntimeCommandError AsAccessDeniedException(AccessDeniedException value) =>
        new(
            Optional<AccessDeniedException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static InvokeAgentRuntimeCommandError AsBedrockAgentcoreValidationException(BedrockAgentcoreValidationException value) =>
        new(
            default,
            Optional<BedrockAgentcoreValidationException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static InvokeAgentRuntimeCommandError AsInternalServerException(InternalServerException value) =>
        new(
            default,
            default,
            Optional<InternalServerException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static InvokeAgentRuntimeCommandError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            Optional<ResourceNotFoundException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static InvokeAgentRuntimeCommandError AsRetryableConflictException(RetryableConflictException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<RetryableConflictException>.Some(value),
            default,
            default,
            default,
            default);

    private static InvokeAgentRuntimeCommandError AsRuntimeClientError(RuntimeClientError value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<RuntimeClientError>.Some(value),
            default,
            default,
            default);

    private static InvokeAgentRuntimeCommandError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ServiceQuotaExceededException>.Some(value),
            default,
            default);

    private static InvokeAgentRuntimeCommandError AsThrottlingException(ThrottlingException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ThrottlingException>.Some(value),
            default);

    private static InvokeAgentRuntimeCommandError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value) =>
        _bedrockAgentcoreValidationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetRetryableConflictException([NotNullWhen(true)] out RetryableConflictException? value) =>
        _retryableConflictExceptionValue.TryGetValue(out value);

    public bool TryGetRuntimeClientError([NotNullWhen(true)] out RuntimeClientError? value) =>
        _runtimeClientErrorValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BedrockAgentcoreValidationException, TResult> onBedrockAgentcoreValidationException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<RetryableConflictException, TResult> onRetryableConflictException,
        Func<RuntimeClientError, TResult> onRuntimeClientError,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBedrockAgentcoreValidationException(
                out var bedrockAgentcoreValidationExceptionValue) => onBedrockAgentcoreValidationException(
                bedrockAgentcoreValidationExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRetryableConflictException(
                out var retryableConflictExceptionValue) => onRetryableConflictException(
                retryableConflictExceptionValue),
            _ when TryGetRuntimeClientError(out var runtimeClientErrorValue) => onRuntimeClientError(
                runtimeClientErrorValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(InvokeAgentRuntimeCommandError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BedrockAgentcoreValidationException> onBedrockAgentcoreValidationException,
        Action<InternalServerException> onInternalServerException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RetryableConflictException> onRetryableConflictException,
        Action<RuntimeClientError> onRuntimeClientError,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBedrockAgentcoreValidationException(
            out var bedrockAgentcoreValidationExceptionValue)) onBedrockAgentcoreValidationException(
            bedrockAgentcoreValidationExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRetryableConflictException(
            out var retryableConflictExceptionValue)) onRetryableConflictException(retryableConflictExceptionValue);
        else if (TryGetRuntimeClientError(out var runtimeClientErrorValue)) onRuntimeClientError(
            runtimeClientErrorValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(InvokeAgentRuntimeCommandError)} holds no value.");
    }

    private static Task<InvokeAgentRuntimeCommandError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BedrockAgentcoreValidationException>().As(AsBedrockAgentcoreValidationException),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<RetryableConflictException>().As(AsRetryableConflictException),
            424 => response.Json<RuntimeClientError>().As(AsRuntimeClientError),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<InvokeAgentRuntimeCommandError> Response { get; } = new(Create);
}
