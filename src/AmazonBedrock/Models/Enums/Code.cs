using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Stable, machine-readable classification by fault attribution. Valid values: CONTENT_REJECTED – The review rejected the named field's content; revise the text and resubmit. CLIENT_ERROR – The review could not run for a customer-side reason, for example the customer managed AWS KMS key could not be used; fix the configuration and resubmit. INTERNAL_ERROR – The review could not complete due to a service fault; retry the create or update. New values may be added over time; your client should tolerate values it does not recognize and treat them as a failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code ContentRejected = new("CONTENT_REJECTED");

    public static readonly Code ClientError = new("CLIENT_ERROR");

    public static readonly Code InternalError = new("INTERNAL_ERROR");

    public TResult Match<TResult>(Func<TResult> onContentRejected,
        Func<TResult> onClientError,
        Func<TResult> onInternalError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContentRejected => onContentRejected(),
            _ when this == ClientError => onClientError(),
            _ when this == InternalError => onInternalError(),
            _ => otherwise(Value)
        };

    public void Match(Action onContentRejected, Action onClientError, Action onInternalError, Action<string> otherwise)
    {
        if (this == ContentRejected) onContentRejected();
        else if (this == ClientError) onClientError();
        else if (this == InternalError) onInternalError();
        else otherwise(Value);
    }
}
