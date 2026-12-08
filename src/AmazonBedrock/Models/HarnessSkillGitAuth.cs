using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record HarnessSkillGitAuth
{
    /// <summary>
    /// The ARN of the credential in AgentCore Identity containing the password or personal access token.
    /// </summary>
    [JsonPropertyName("credentialArn")]
    public required string CredentialArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Username for authentication. Defaults to 'oauth2' if not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
