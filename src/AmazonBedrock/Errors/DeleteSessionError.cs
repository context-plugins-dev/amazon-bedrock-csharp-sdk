using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonBedrock.Core.ErrorResponse;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models;

namespace AmazonBedrock.Errors;

public sealed class DeleteSessionError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BedrockAgentRuntimeInternalServerException> _bedrockAgentRuntimeInternalServerExceptionValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private DeleteSessionError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BedrockAgentRuntimeInternalServerException> bedrockAgentRuntimeInternalServerExceptionValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _bedrockAgentRuntimeInternalServerExceptionValue = bedrockAgentRuntimeInternalServerExceptionValue;
        _conflictExceptionValue = conflictExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static DeleteSessionError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default, default);

    private static DeleteSessionError AsBedrockAgentRuntimeInternalServerException(BedrockAgentRuntimeInternalServerException value) =>
        new(
            default,
            Optional<BedrockAgentRuntimeInternalServerException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static DeleteSessionError AsConflictException(ConflictException value) =>
        new(default, default, Optional<ConflictException>.Some(value), default, default, default, default);

    private static DeleteSessionError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default, default, default);

    private static DeleteSessionError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default, default);

    private static DeleteSessionError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static DeleteSessionError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value) =>
        _bedrockAgentRuntimeInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BedrockAgentRuntimeInternalServerException, TResult> onBedrockAgentRuntimeInternalServerException,
        Func<ConflictException, TResult> onConflictException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBedrockAgentRuntimeInternalServerException(
                out var bedrockAgentRuntimeInternalServerExceptionValue) => onBedrockAgentRuntimeInternalServerException(
                bedrockAgentRuntimeInternalServerExceptionValue),
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteSessionError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BedrockAgentRuntimeInternalServerException> onBedrockAgentRuntimeInternalServerException,
        Action<ConflictException> onConflictException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ThrottlingException> onThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBedrockAgentRuntimeInternalServerException(
            out var bedrockAgentRuntimeInternalServerExceptionValue)) onBedrockAgentRuntimeInternalServerException(
            bedrockAgentRuntimeInternalServerExceptionValue);
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteSessionError)} holds no value.");
    }

    private static Task<DeleteSessionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<BedrockAgentRuntimeInternalServerException>().As(
                AsBedrockAgentRuntimeInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteSessionError> Response { get; } = new(Create);
}
