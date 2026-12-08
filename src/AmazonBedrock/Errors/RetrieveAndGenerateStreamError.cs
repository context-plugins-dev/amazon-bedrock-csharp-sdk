using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonBedrock.Core.ErrorResponse;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models;

namespace AmazonBedrock.Errors;

public sealed class RetrieveAndGenerateStreamError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BadGatewayException> _badGatewayExceptionValue;

    private readonly Optional<BedrockAgentRuntimeInternalServerException> _bedrockAgentRuntimeInternalServerExceptionValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<DependencyFailedException> _dependencyFailedExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private RetrieveAndGenerateStreamError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BadGatewayException> badGatewayExceptionValue,
        Optional<BedrockAgentRuntimeInternalServerException> bedrockAgentRuntimeInternalServerExceptionValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<DependencyFailedException> dependencyFailedExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _badGatewayExceptionValue = badGatewayExceptionValue;
        _bedrockAgentRuntimeInternalServerExceptionValue = bedrockAgentRuntimeInternalServerExceptionValue;
        _conflictExceptionValue = conflictExceptionValue;
        _dependencyFailedExceptionValue = dependencyFailedExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static RetrieveAndGenerateStreamError AsAccessDeniedException(AccessDeniedException value) =>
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

    private static RetrieveAndGenerateStreamError AsBadGatewayException(BadGatewayException value) =>
        new(
            default,
            Optional<BadGatewayException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static RetrieveAndGenerateStreamError AsBedrockAgentRuntimeInternalServerException(BedrockAgentRuntimeInternalServerException value) =>
        new(
            default,
            default,
            Optional<BedrockAgentRuntimeInternalServerException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static RetrieveAndGenerateStreamError AsConflictException(ConflictException value) =>
        new(
            default,
            default,
            default,
            Optional<ConflictException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static RetrieveAndGenerateStreamError AsDependencyFailedException(DependencyFailedException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<DependencyFailedException>.Some(value),
            default,
            default,
            default,
            default);

    private static RetrieveAndGenerateStreamError AsResourceNotFoundException(ResourceNotFoundException value) =>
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

    private static RetrieveAndGenerateStreamError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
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

    private static RetrieveAndGenerateStreamError AsThrottlingException(ThrottlingException value) =>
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

    private static RetrieveAndGenerateStreamError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value) =>
        _badGatewayExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value) =>
        _bedrockAgentRuntimeInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value) =>
        _dependencyFailedExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BadGatewayException, TResult> onBadGatewayException,
        Func<BedrockAgentRuntimeInternalServerException, TResult> onBedrockAgentRuntimeInternalServerException,
        Func<ConflictException, TResult> onConflictException,
        Func<DependencyFailedException, TResult> onDependencyFailedException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<ThrottlingException, TResult> onThrottlingException,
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
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetDependencyFailedException(
                out var dependencyFailedExceptionValue) => onDependencyFailedException(dependencyFailedExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RetrieveAndGenerateStreamError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BadGatewayException> onBadGatewayException,
        Action<BedrockAgentRuntimeInternalServerException> onBedrockAgentRuntimeInternalServerException,
        Action<ConflictException> onConflictException,
        Action<DependencyFailedException> onDependencyFailedException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBadGatewayException(out var badGatewayExceptionValue)) onBadGatewayException(
            badGatewayExceptionValue);
        else if (TryGetBedrockAgentRuntimeInternalServerException(
            out var bedrockAgentRuntimeInternalServerExceptionValue)) onBedrockAgentRuntimeInternalServerException(
            bedrockAgentRuntimeInternalServerExceptionValue);
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetDependencyFailedException(out var dependencyFailedExceptionValue)) onDependencyFailedException(
            dependencyFailedExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RetrieveAndGenerateStreamError)} holds no value.");
    }

    private static Task<RetrieveAndGenerateStreamError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            424 => response.Json<DependencyFailedException>().As(AsDependencyFailedException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<BedrockAgentRuntimeInternalServerException>().As(
                AsBedrockAgentRuntimeInternalServerException),
            502 => response.Json<BadGatewayException>().As(AsBadGatewayException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RetrieveAndGenerateStreamError> Response { get; } = new(Create);
}
