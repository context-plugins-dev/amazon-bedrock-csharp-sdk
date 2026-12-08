using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Converse;

/// <summary>
/// The inputs of the ConverseStream operation.
/// </summary>
public sealed record ConverseStreamRequest
{
    /// <summary>
    /// Specifies the model or throughput with which to run inference, or the prompt resource to use in inference. The value depends on the resource that you use: If you use a base model, specify the model ID or its ARN. For a list of model IDs for base models, see Amazon Bedrock base model IDs (on-demand throughput) in the Amazon Bedrock User Guide. If you use an inference profile, specify the inference profile ID or its ARN. For a list of inference profile IDs, see Supported Regions and models for cross-region inference in the Amazon Bedrock User Guide. If you use a provisioned model, specify the AR
    /// </summary>
    public required string ModelId { get; init; }

    public ModelConverseStreamRequest? Body { get; init; }
}
