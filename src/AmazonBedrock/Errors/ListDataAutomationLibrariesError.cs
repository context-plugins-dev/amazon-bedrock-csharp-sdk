using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonBedrock.Core.ErrorResponse;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models;

namespace AmazonBedrock.Errors;

public sealed class ListDataAutomationLibrariesError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<BedrockDataAutomationValidationException> _bedrockDataAutomationValidationExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private ListDataAutomationLibrariesError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<BedrockDataAutomationValidationException> bedrockDataAutomationValidationExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _bedrockDataAutomationValidationExceptionValue = bedrockDataAutomationValidationExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static ListDataAutomationLibrariesError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default);

    private static ListDataAutomationLibrariesError AsBedrockDataAutomationValidationException(BedrockDataAutomationValidationException value) =>
        new(default, Optional<BedrockDataAutomationValidationException>.Some(value), default, default, default);

    private static ListDataAutomationLibrariesError AsInternalServerException(InternalServerException value) =>
        new(default, default, Optional<InternalServerException>.Some(value), default, default);

    private static ListDataAutomationLibrariesError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static ListDataAutomationLibrariesError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value) =>
        _bedrockDataAutomationValidationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<BedrockDataAutomationValidationException, TResult> onBedrockDataAutomationValidationException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetBedrockDataAutomationValidationException(
                out var bedrockDataAutomationValidationExceptionValue) => onBedrockDataAutomationValidationException(
                bedrockDataAutomationValidationExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListDataAutomationLibrariesError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<BedrockDataAutomationValidationException> onBedrockDataAutomationValidationException,
        Action<InternalServerException> onInternalServerException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetBedrockDataAutomationValidationException(
            out var bedrockDataAutomationValidationExceptionValue)) onBedrockDataAutomationValidationException(
            bedrockDataAutomationValidationExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListDataAutomationLibrariesError)} holds no value.");
    }

    private static Task<ListDataAutomationLibrariesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BedrockDataAutomationValidationException>().As(
                AsBedrockDataAutomationValidationException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListDataAutomationLibrariesError> Response { get; } = new(Create);
}
