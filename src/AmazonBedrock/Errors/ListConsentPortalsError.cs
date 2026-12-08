using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonBedrock.Core.ErrorResponse;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models;

namespace AmazonBedrock.Errors;

public sealed class ListConsentPortalsError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BedrockAgentcoreControlValidationException> _bedrockAgentcoreControlValidationExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private ListConsentPortalsError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BedrockAgentcoreControlValidationException> bedrockAgentcoreControlValidationExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _bedrockAgentcoreControlValidationExceptionValue = bedrockAgentcoreControlValidationExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
    }

    private static ListConsentPortalsError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default);

    private static ListConsentPortalsError AsBedrockAgentcoreControlValidationException(BedrockAgentcoreControlValidationException value) =>
        new(
            default,
            Optional<BedrockAgentcoreControlValidationException>.Some(value),
            default,
            default,
            default,
            default);

    private static ListConsentPortalsError AsInternalServerException(InternalServerException value) =>
        new(default, default, Optional<InternalServerException>.Some(value), default, default, default);

    private static ListConsentPortalsError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, Optional<ThrottlingException>.Some(value), default, default);

    private static ListConsentPortalsError AsUnauthorizedException(UnauthorizedException value) =>
        new(default, default, default, default, Optional<UnauthorizedException>.Some(value), default);

    private static ListConsentPortalsError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value) =>
        _bedrockAgentcoreControlValidationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BedrockAgentcoreControlValidationException, TResult> onBedrockAgentcoreControlValidationException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBedrockAgentcoreControlValidationException(
                out var bedrockAgentcoreControlValidationExceptionValue) => onBedrockAgentcoreControlValidationException(
                bedrockAgentcoreControlValidationExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListConsentPortalsError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BedrockAgentcoreControlValidationException> onBedrockAgentcoreControlValidationException,
        Action<InternalServerException> onInternalServerException,
        Action<ThrottlingException> onThrottlingException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBedrockAgentcoreControlValidationException(
            out var bedrockAgentcoreControlValidationExceptionValue)) onBedrockAgentcoreControlValidationException(
            bedrockAgentcoreControlValidationExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListConsentPortalsError)} holds no value.");
    }

    private static Task<ListConsentPortalsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BedrockAgentcoreControlValidationException>().As(
                AsBedrockAgentcoreControlValidationException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListConsentPortalsError> Response { get; } = new(Create);
}
