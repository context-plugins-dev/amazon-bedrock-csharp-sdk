using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetInferenceProfileResponse
{
    /// <summary>
    /// The name of the inference profile.
    /// </summary>
    [JsonPropertyName("inferenceProfileName")]
    public required string InferenceProfileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the inference profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The time at which the inference profile was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The time at which the inference profile was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the inference profile.
    /// </summary>
    [JsonPropertyName("inferenceProfileArn")]
    public required string InferenceProfileArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of information about each model in the inference profile.
    /// </summary>
    [JsonPropertyName("models")]
    public required IReadOnlyList<InferenceProfileModel> Models
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the inference profile.
    /// </summary>
    [JsonPropertyName("inferenceProfileId")]
    public required string InferenceProfileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the inference profile. ACTIVE means that the inference profile is ready to be used.
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; } = "ACTIVE";

    /// <summary>
    /// The type of the inference profile. The following types are possible: SYSTEM_DEFINED – The inference profile is defined by Amazon Bedrock. You can route inference requests across regions with these inference profiles. APPLICATION – The inference profile was created by a user. This type of inference profile can track metrics and costs when invoking the model in it. The inference profile may route requests to one or multiple regions.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeAmazonBedrockInferenceProfilesApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetInferenceProfileResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InferenceProfileName.ValueEquals(other.InferenceProfileName)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && InferenceProfileArn.ValueEquals(other.InferenceProfileArn)
            && Models.ValueEquals(other.Models)
            && InferenceProfileId.ValueEquals(other.InferenceProfileId)
            && Status.ValueEquals(other.Status)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InferenceProfileName);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(InferenceProfileArn);
        hash.AddValue(Models);
        hash.AddValue(InferenceProfileId);
        hash.AddValue(Status);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
