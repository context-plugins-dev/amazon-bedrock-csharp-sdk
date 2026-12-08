using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonBedrock.Core.ErrorResponse;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models;

namespace AmazonBedrock.Errors;

public sealed class DeleteMemoryError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BedrockAgentcoreControlServiceException> _bedrockAgentcoreControlServiceExceptionValue;

    private readonly Optional<BedrockAgentcoreControlThrottledException> _bedrockAgentcoreControlThrottledExceptionValue;

    private readonly Optional<BedrockAgentcoreControlValidationException> _bedrockAgentcoreControlValidationExceptionValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private DeleteMemoryError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BedrockAgentcoreControlServiceException> bedrockAgentcoreControlServiceExceptionValue,
        Optional<BedrockAgentcoreControlThrottledException> bedrockAgentcoreControlThrottledExceptionValue,
        Optional<BedrockAgentcoreControlValidationException> bedrockAgentcoreControlValidationExceptionValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _bedrockAgentcoreControlServiceExceptionValue = bedrockAgentcoreControlServiceExceptionValue;
        _bedrockAgentcoreControlThrottledExceptionValue = bedrockAgentcoreControlThrottledExceptionValue;
        _bedrockAgentcoreControlValidationExceptionValue = bedrockAgentcoreControlValidationExceptionValue;
        _conflictExceptionValue = conflictExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
    }

    private static DeleteMemoryError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static DeleteMemoryError AsBedrockAgentcoreControlServiceException(BedrockAgentcoreControlServiceException value) =>
        new(
            default,
            Optional<BedrockAgentcoreControlServiceException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static DeleteMemoryError AsBedrockAgentcoreControlThrottledException(BedrockAgentcoreControlThrottledException value) =>
        new(
            default,
            default,
            Optional<BedrockAgentcoreControlThrottledException>.Some(value),
            default,
            default,
            default,
            default);

    private static DeleteMemoryError AsBedrockAgentcoreControlValidationException(BedrockAgentcoreControlValidationException value) =>
        new(
            default,
            default,
            default,
            Optional<BedrockAgentcoreControlValidationException>.Some(value),
            default,
            default,
            default);

    private static DeleteMemoryError AsConflictException(ConflictException value) =>
        new(default, default, default, default, Optional<ConflictException>.Some(value), default, default);

    private static DeleteMemoryError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, default, default, Optional<ResourceNotFoundException>.Some(value), default);

    private static DeleteMemoryError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockAgentcoreControlServiceException([NotNullWhen(true)] out BedrockAgentcoreControlServiceException? value) =>
        _bedrockAgentcoreControlServiceExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockAgentcoreControlThrottledException([NotNullWhen(true)] out BedrockAgentcoreControlThrottledException? value) =>
        _bedrockAgentcoreControlThrottledExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value) =>
        _bedrockAgentcoreControlValidationExceptionValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BedrockAgentcoreControlServiceException, TResult> onBedrockAgentcoreControlServiceException,
        Func<BedrockAgentcoreControlThrottledException, TResult> onBedrockAgentcoreControlThrottledException,
        Func<BedrockAgentcoreControlValidationException, TResult> onBedrockAgentcoreControlValidationException,
        Func<ConflictException, TResult> onConflictException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBedrockAgentcoreControlServiceException(
                out var bedrockAgentcoreControlServiceExceptionValue) => onBedrockAgentcoreControlServiceException(
                bedrockAgentcoreControlServiceExceptionValue),
            _ when TryGetBedrockAgentcoreControlThrottledException(
                out var bedrockAgentcoreControlThrottledExceptionValue) => onBedrockAgentcoreControlThrottledException(
                bedrockAgentcoreControlThrottledExceptionValue),
            _ when TryGetBedrockAgentcoreControlValidationException(
                out var bedrockAgentcoreControlValidationExceptionValue) => onBedrockAgentcoreControlValidationException(
                bedrockAgentcoreControlValidationExceptionValue),
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteMemoryError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BedrockAgentcoreControlServiceException> onBedrockAgentcoreControlServiceException,
        Action<BedrockAgentcoreControlThrottledException> onBedrockAgentcoreControlThrottledException,
        Action<BedrockAgentcoreControlValidationException> onBedrockAgentcoreControlValidationException,
        Action<ConflictException> onConflictException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBedrockAgentcoreControlServiceException(
            out var bedrockAgentcoreControlServiceExceptionValue)) onBedrockAgentcoreControlServiceException(
            bedrockAgentcoreControlServiceExceptionValue);
        else if (TryGetBedrockAgentcoreControlThrottledException(
            out var bedrockAgentcoreControlThrottledExceptionValue)) onBedrockAgentcoreControlThrottledException(
            bedrockAgentcoreControlThrottledExceptionValue);
        else if (TryGetBedrockAgentcoreControlValidationException(
            out var bedrockAgentcoreControlValidationExceptionValue)) onBedrockAgentcoreControlValidationException(
            bedrockAgentcoreControlValidationExceptionValue);
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteMemoryError)} holds no value.");
    }

    private static Task<DeleteMemoryError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BedrockAgentcoreControlValidationException>().As(
                AsBedrockAgentcoreControlValidationException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            429 => response.Json<BedrockAgentcoreControlThrottledException>().As(
                AsBedrockAgentcoreControlThrottledException),
            500 => response.Json<BedrockAgentcoreControlServiceException>().As(
                AsBedrockAgentcoreControlServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteMemoryError> Response { get; } = new(Create);
}
