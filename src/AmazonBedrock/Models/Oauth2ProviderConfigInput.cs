using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record Oauth2ProviderConfigInput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customOauth2ProviderConfig")]
    public CustomOauth2ProviderConfigInput? CustomOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("googleOauth2ProviderConfig")]
    public GoogleOauth2ProviderConfigInput? GoogleOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("githubOauth2ProviderConfig")]
    public GithubOauth2ProviderConfigInput? GithubOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slackOauth2ProviderConfig")]
    public SlackOauth2ProviderConfigInput? SlackOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("salesforceOauth2ProviderConfig")]
    public SalesforceOauth2ProviderConfigInput? SalesforceOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("microsoftOauth2ProviderConfig")]
    public MicrosoftOauth2ProviderConfigInput? MicrosoftOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("atlassianOauth2ProviderConfig")]
    public AtlassianOauth2ProviderConfigInput? AtlassianOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkedinOauth2ProviderConfig")]
    public LinkedinOauth2ProviderConfigInput? LinkedinOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includedOauth2ProviderConfig")]
    public IncludedOauth2ProviderConfigInput? IncludedOauth2ProviderConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
