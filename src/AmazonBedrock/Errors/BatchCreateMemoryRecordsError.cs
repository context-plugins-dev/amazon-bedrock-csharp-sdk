using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonBedrock.Core.ErrorResponse;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models;

namespace AmazonBedrock.Errors;

public sealed class BatchCreateMemoryRecordsError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BedrockAgentcoreValidationException> _bedrockAgentcoreValidationExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceException> _serviceExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<ThrottledException> _throttledExceptionValue;

    private BatchCreateMemoryRecordsError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BedrockAgentcoreValidationException> bedrockAgentcoreValidationExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceException> serviceExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<ThrottledException> throttledExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _bedrockAgentcoreValidationExceptionValue = bedrockAgentcoreValidationExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceExceptionValue = serviceExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _throttledExceptionValue = throttledExceptionValue;
    }

    private static BatchCreateMemoryRecordsError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static BatchCreateMemoryRecordsError AsBedrockAgentcoreValidationException(BedrockAgentcoreValidationException value) =>
        new(
            default,
            Optional<BedrockAgentcoreValidationException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static BatchCreateMemoryRecordsError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, Optional<ResourceNotFoundException>.Some(value), default, default, default, default);

    private static BatchCreateMemoryRecordsError AsServiceException(ServiceException value) =>
        new(default, default, default, Optional<ServiceException>.Some(value), default, default, default);

    private static BatchCreateMemoryRecordsError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(default, default, default, default, Optional<ServiceQuotaExceededException>.Some(value), default, default);

    private static BatchCreateMemoryRecordsError AsThrottledException(ThrottledException value) =>
        new(default, default, default, default, default, Optional<ThrottledException>.Some(value), default);

    private static BatchCreateMemoryRecordsError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value) =>
        _bedrockAgentcoreValidationExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceException([NotNullWhen(true)] out ServiceException? value) =>
        _serviceExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value) =>
        _throttledExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BedrockAgentcoreValidationException, TResult> onBedrockAgentcoreValidationException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceException, TResult> onServiceException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<ThrottledException, TResult> onThrottledException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBedrockAgentcoreValidationException(
                out var bedrockAgentcoreValidationExceptionValue) => onBedrockAgentcoreValidationException(
                bedrockAgentcoreValidationExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceException(out var serviceExceptionValue) => onServiceException(serviceExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetThrottledException(out var throttledExceptionValue) => onThrottledException(
                throttledExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(BatchCreateMemoryRecordsError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BedrockAgentcoreValidationException> onBedrockAgentcoreValidationException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceException> onServiceException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<ThrottledException> onThrottledException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBedrockAgentcoreValidationException(
            out var bedrockAgentcoreValidationExceptionValue)) onBedrockAgentcoreValidationException(
            bedrockAgentcoreValidationExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceException(out var serviceExceptionValue)) onServiceException(serviceExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetThrottledException(out var throttledExceptionValue)) onThrottledException(
            throttledExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BatchCreateMemoryRecordsError)} holds no value.");
    }

    private static Task<BatchCreateMemoryRecordsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BedrockAgentcoreValidationException>().As(AsBedrockAgentcoreValidationException),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 => response.Json<ThrottledException>().As(AsThrottledException),
            500 => response.Json<ServiceException>().As(AsServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BatchCreateMemoryRecordsError> Response { get; } = new(Create);
}
