using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.FoundationModels;

/// <summary>
/// The inputs of the ListFoundationModels operation.
/// </summary>
public sealed record ListFoundationModelsRequest
{
    /// <summary>
    /// Return models belonging to the model provider that you specify.
    /// </summary>
    public string? ByProvider { get; init; }

    /// <summary>
    /// Return models that support the customization type that you specify. For more information, see Custom models in the Amazon Bedrock User Guide.
    /// </summary>
    public ByCustomizationType? ByCustomizationType { get; init; }

    /// <summary>
    /// Return models that support the output modality that you specify.
    /// </summary>
    public ByOutputModality? ByOutputModality { get; init; }

    /// <summary>
    /// Return models that support the inference type that you specify. For more information, see Provisioned Throughput in the Amazon Bedrock User Guide.
    /// </summary>
    public ByInferenceType? ByInferenceType { get; init; }
}
