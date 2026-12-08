using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Prompts;

/// <summary>
/// The inputs of the GetPrompt operation.
/// </summary>
public sealed record GetPromptRequest
{
    /// <summary>
    /// The unique identifier of the prompt.
    /// </summary>
    public required string PromptIdentifier { get; init; }

    /// <summary>
    /// The version of the prompt about which you want to retrieve information. Omit this field to return information about the working draft of the prompt.
    /// </summary>
    public string? PromptVersion { get; init; }

    /// <summary>
    /// Controls the scope of data returned. Set to METADATA_ONLY to return only resource metadata. Set to ALL_DATA or omit this field to return the full response.
    /// </summary>
    public IncludedData? IncludedData { get; init; }
}
