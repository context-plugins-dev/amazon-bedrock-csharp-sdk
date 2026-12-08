using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonBedrock.Core.ErrorResponse;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models;

namespace AmazonBedrock.Errors;

public sealed class CreateEventError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InvalidInputException> _invalidInputExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<RetryableConflictException> _retryableConflictExceptionValue;

    private readonly Optional<ServiceException> _serviceExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<ThrottledException> _throttledExceptionValue;

    private CreateEventError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InvalidInputException> invalidInputExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RetryableConflictException> retryableConflictExceptionValue,
        Optional<ServiceException> serviceExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<ThrottledException> throttledExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _invalidInputExceptionValue = invalidInputExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _retryableConflictExceptionValue = retryableConflictExceptionValue;
        _serviceExceptionValue = serviceExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _throttledExceptionValue = throttledExceptionValue;
    }

    private static CreateEventError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default, default);

    private static CreateEventError AsInvalidInputException(InvalidInputException value) =>
        new(default, Optional<InvalidInputException>.Some(value), default, default, default, default, default, default);

    private static CreateEventError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(
            default,
            default,
            Optional<ResourceNotFoundException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static CreateEventError AsRetryableConflictException(RetryableConflictException value) =>
        new(
            default,
            default,
            default,
            Optional<RetryableConflictException>.Some(value),
            default,
            default,
            default,
            default);

    private static CreateEventError AsServiceException(ServiceException value) =>
        new(default, default, default, default, Optional<ServiceException>.Some(value), default, default, default);

    private static CreateEventError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ServiceQuotaExceededException>.Some(value),
            default,
            default);

    private static CreateEventError AsThrottledException(ThrottledException value) =>
        new(default, default, default, default, default, default, Optional<ThrottledException>.Some(value), default);

    private static CreateEventError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value) =>
        _invalidInputExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetRetryableConflictException([NotNullWhen(true)] out RetryableConflictException? value) =>
        _retryableConflictExceptionValue.TryGetValue(out value);

    public bool TryGetServiceException([NotNullWhen(true)] out ServiceException? value) =>
        _serviceExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value) =>
        _throttledExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InvalidInputException, TResult> onInvalidInputException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<RetryableConflictException, TResult> onRetryableConflictException,
        Func<ServiceException, TResult> onServiceException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<ThrottledException, TResult> onThrottledException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInvalidInputException(out var invalidInputExceptionValue) => onInvalidInputException(
                invalidInputExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRetryableConflictException(
                out var retryableConflictExceptionValue) => onRetryableConflictException(
                retryableConflictExceptionValue),
            _ when TryGetServiceException(out var serviceExceptionValue) => onServiceException(serviceExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetThrottledException(out var throttledExceptionValue) => onThrottledException(
                throttledExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateEventError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InvalidInputException> onInvalidInputException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RetryableConflictException> onRetryableConflictException,
        Action<ServiceException> onServiceException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<ThrottledException> onThrottledException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInvalidInputException(out var invalidInputExceptionValue)) onInvalidInputException(
            invalidInputExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRetryableConflictException(
            out var retryableConflictExceptionValue)) onRetryableConflictException(retryableConflictExceptionValue);
        else if (TryGetServiceException(out var serviceExceptionValue)) onServiceException(serviceExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetThrottledException(out var throttledExceptionValue)) onThrottledException(
            throttledExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateEventError)} holds no value.");
    }

    private static Task<CreateEventError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidInputException>().As(AsInvalidInputException),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<RetryableConflictException>().As(AsRetryableConflictException),
            429 => response.Json<ThrottledException>().As(AsThrottledException),
            500 => response.Json<ServiceException>().As(AsServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateEventError> Response { get; } = new(Create);
}
