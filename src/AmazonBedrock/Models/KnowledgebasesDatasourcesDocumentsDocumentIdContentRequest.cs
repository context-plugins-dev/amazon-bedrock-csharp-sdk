using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record KnowledgebasesDatasourcesDocumentsDocumentIdContentRequest
{
    /// <summary>
    /// The unique identifier (in UUID format) of an image embedded in the specified document. Set this parameter to the _media_id value in the metadata of the corresponding Retrieve result. If you specify this parameter, the response contains a pre-signed URL for the image instead of the document, and you must omit outputFormat or set it to RAW.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mediaId")]
    public string? MediaId { get; init; }

    /// <summary>
    /// The output format for the content. You can specify one of the following values: RAW Returns the original document, or the selected image if you specify mediaId. EXTRACTED Returns parsed document text as JSON. If you omit this parameter, the default is RAW. You can't use EXTRACTED with mediaId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputFormat")]
    public OutputFormatAmazonBedrockOperationsApi? OutputFormat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userContext")]
    public UserContext? UserContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
