using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonBedrock.Core.ErrorResponse;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models;

namespace AmazonBedrock.Errors;

public sealed class InvokeModelWithBidirectionalStreamError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ModelErrorException> _modelErrorExceptionValue;

    private readonly Optional<ModelNotReadyException> _modelNotReadyExceptionValue;

    private readonly Optional<ModelTimeoutException> _modelTimeoutExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private InvokeModelWithBidirectionalStreamError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ModelErrorException> modelErrorExceptionValue,
        Optional<ModelNotReadyException> modelNotReadyExceptionValue,
        Optional<ModelTimeoutException> modelTimeoutExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _modelErrorExceptionValue = modelErrorExceptionValue;
        _modelNotReadyExceptionValue = modelNotReadyExceptionValue;
        _modelTimeoutExceptionValue = modelTimeoutExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
    }

    private static InvokeModelWithBidirectionalStreamError AsAccessDeniedException(AccessDeniedException value) =>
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

    private static InvokeModelWithBidirectionalStreamError AsInternalServerException(InternalServerException value) =>
        new(
            default,
            Optional<InternalServerException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static InvokeModelWithBidirectionalStreamError AsModelErrorException(ModelErrorException value) =>
        new(
            default,
            default,
            Optional<ModelErrorException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static InvokeModelWithBidirectionalStreamError AsModelNotReadyException(ModelNotReadyException value) =>
        new(
            default,
            default,
            default,
            Optional<ModelNotReadyException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static InvokeModelWithBidirectionalStreamError AsModelTimeoutException(ModelTimeoutException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ModelTimeoutException>.Some(value),
            default,
            default,
            default,
            default);

    private static InvokeModelWithBidirectionalStreamError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ResourceNotFoundException>.Some(value),
            default,
            default,
            default);

    private static InvokeModelWithBidirectionalStreamError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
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

    private static InvokeModelWithBidirectionalStreamError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ServiceUnavailableException>.Some(value),
            default);

    private static InvokeModelWithBidirectionalStreamError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetModelErrorException([NotNullWhen(true)] out ModelErrorException? value) =>
        _modelErrorExceptionValue.TryGetValue(out value);

    public bool TryGetModelNotReadyException([NotNullWhen(true)] out ModelNotReadyException? value) =>
        _modelNotReadyExceptionValue.TryGetValue(out value);

    public bool TryGetModelTimeoutException([NotNullWhen(true)] out ModelTimeoutException? value) =>
        _modelTimeoutExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ModelErrorException, TResult> onModelErrorException,
        Func<ModelNotReadyException, TResult> onModelNotReadyException,
        Func<ModelTimeoutException, TResult> onModelTimeoutException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetModelErrorException(out var modelErrorExceptionValue) => onModelErrorException(
                modelErrorExceptionValue),
            _ when TryGetModelNotReadyException(out var modelNotReadyExceptionValue) => onModelNotReadyException(
                modelNotReadyExceptionValue),
            _ when TryGetModelTimeoutException(out var modelTimeoutExceptionValue) => onModelTimeoutException(
                modelTimeoutExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(InvokeModelWithBidirectionalStreamError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InternalServerException> onInternalServerException,
        Action<ModelErrorException> onModelErrorException,
        Action<ModelNotReadyException> onModelNotReadyException,
        Action<ModelTimeoutException> onModelTimeoutException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetModelErrorException(out var modelErrorExceptionValue)) onModelErrorException(
            modelErrorExceptionValue);
        else if (TryGetModelNotReadyException(out var modelNotReadyExceptionValue)) onModelNotReadyException(
            modelNotReadyExceptionValue);
        else if (TryGetModelTimeoutException(out var modelTimeoutExceptionValue)) onModelTimeoutException(
            modelTimeoutExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(InvokeModelWithBidirectionalStreamError)} holds no value.");
    }

    private static Task<InvokeModelWithBidirectionalStreamError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            408 => response.Json<ModelTimeoutException>().As(AsModelTimeoutException),
            424 => response.Json<ModelErrorException>().As(AsModelErrorException),
            429 => response.Json<ModelNotReadyException>().As(AsModelNotReadyException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<InvokeModelWithBidirectionalStreamError> Response { get; } = new(Create);
}
