using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CustomModelSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the custom model.
    /// </summary>
    [JsonPropertyName("modelArn")]
    public required string ModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the custom model.
    /// </summary>
    [JsonPropertyName("modelName")]
    public required string ModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creation time of the model.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The base model Amazon Resource Name (ARN).
    /// </summary>
    [JsonPropertyName("baseModelArn")]
    public required string BaseModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The base model name.
    /// </summary>
    [JsonPropertyName("baseModelName")]
    public required string BaseModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to carry out continued pre-training of a model or whether to fine-tune it. For more information, see Custom models.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customizationType")]
    public CustomizationType? CustomizationType { get; init; }

    /// <summary>
    /// The unique identifier of the account that owns the model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownerAccountId")]
    public string? OwnerAccountId { get; init; }

    /// <summary>
    /// The current status of the custom model. Possible values include: Creating - The model is being created and validated. Active - The model has been successfully created and is ready for use. Failed - The model creation process failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelStatus")]
    public ModelStatus? ModelStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
