using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RetrievalInstructionFailureReason
{
    /// <summary>
    /// The instruction field this entry is about. Present on review rejections of a specific field; absent when the failure applies to the whole review, because a client-side execution failure or a service fault has no single field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldName")]
    public FieldName? FieldName { get; init; }

    /// <summary>
    /// Stable, machine-readable classification by fault attribution. Valid values: CONTENT_REJECTED – The review rejected the named field's content; revise the text and resubmit. CLIENT_ERROR – The review could not run for a customer-side reason, for example the customer managed AWS KMS key could not be used; fix the configuration and resubmit. INTERNAL_ERROR – The review could not complete due to a service fault; retry the create or update. New values may be added over time; your client should tolerate values it does not recognize and treat them as a failure.
    /// </summary>
    [JsonPropertyName("code")]
    public required Code Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Human-readable explanation of the specific cause. Never contains the customer's own text.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
