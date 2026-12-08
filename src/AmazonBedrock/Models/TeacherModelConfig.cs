using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record TeacherModelConfig
{
    /// <summary>
    /// The identifier of the teacher model.
    /// </summary>
    [JsonPropertyName("teacherModelIdentifier")]
    public required string TeacherModelIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of tokens requested when the customization job invokes the teacher model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResponseLengthForInference")]
    public int? MaxResponseLengthForInference { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
