using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record Oauth2ProviderConfigOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customOauth2ProviderConfig")]
    public CustomOauth2ProviderConfigOutput? CustomOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("googleOauth2ProviderConfig")]
    public GoogleOauth2ProviderConfigOutput? GoogleOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("githubOauth2ProviderConfig")]
    public GithubOauth2ProviderConfigOutput? GithubOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slackOauth2ProviderConfig")]
    public SlackOauth2ProviderConfigOutput? SlackOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("salesforceOauth2ProviderConfig")]
    public SalesforceOauth2ProviderConfigOutput? SalesforceOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("microsoftOauth2ProviderConfig")]
    public MicrosoftOauth2ProviderConfigOutput? MicrosoftOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("atlassianOauth2ProviderConfig")]
    public AtlassianOauth2ProviderConfigOutput? AtlassianOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkedinOauth2ProviderConfig")]
    public LinkedinOauth2ProviderConfigOutput? LinkedinOauth2ProviderConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includedOauth2ProviderConfig")]
    public IncludedOauth2ProviderConfigOutput? IncludedOauth2ProviderConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
