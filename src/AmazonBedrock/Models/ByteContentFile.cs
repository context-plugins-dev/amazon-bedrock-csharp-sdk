using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ByteContentFile
{
    /// <summary>
    /// The MIME type of data contained in the file used for chat.
    /// </summary>
    [JsonPropertyName("mediaType")]
    public required string MediaType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The raw bytes of the file to attach. The maximum size of all files that is attached is 10MB. You can attach a maximum of 5 files.
    /// </summary>
    [JsonPropertyName("data")]
    public required string Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
