using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LicenseSpecification
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the license configuration.
    /// </summary>
    [JsonPropertyName("licenseConfigurationArn")]
    public required string LicenseConfigurationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
