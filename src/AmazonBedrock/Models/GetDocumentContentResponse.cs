using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetDocumentContentResponse
{
    /// <summary>
    /// The MIME type of the returned content. For RAW format, this is the original file type (for example, application/pdf), or the image type (for example, image/png) if you specify mediaId. For EXTRACTED format, this is always application/json.
    /// </summary>
    [JsonPropertyName("mimeType")]
    public required string MimeType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A pre-signed URL for downloading the document content, or the selected image if you specify mediaId. The URL expires after 5 minutes.
    /// </summary>
    [JsonPropertyName("presignedUrl")]
    public required string PresignedUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The size, in bytes, of the content available at the pre-signed URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentContentLength")]
    public int? DocumentContentLength { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
