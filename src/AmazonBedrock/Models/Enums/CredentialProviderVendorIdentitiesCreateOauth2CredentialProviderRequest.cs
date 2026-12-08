using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The vendor of the OAuth2 credential provider. This specifies which OAuth2 implementation to use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest>))]
public sealed class CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest : OpenStringEnum<CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest>
{
    private CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest(string value) : base(value)
    {
    }

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest GoogleOauth2 = new(
        "GoogleOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest GithubOauth2 = new(
        "GithubOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest SlackOauth2 = new(
        "SlackOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest SalesforceOauth2 = new(
        "SalesforceOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest MicrosoftOauth2 = new(
        "MicrosoftOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest CustomOauth2 = new(
        "CustomOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest AtlassianOauth2 = new(
        "AtlassianOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest LinkedinOauth2 = new(
        "LinkedinOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest XOauth2 = new(
        "XOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest OktaOauth2 = new(
        "OktaOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest OneLoginOauth2 = new(
        "OneLoginOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest PingOneOauth2 = new(
        "PingOneOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest FacebookOauth2 = new(
        "FacebookOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest YandexOauth2 = new(
        "YandexOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest RedditOauth2 = new(
        "RedditOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest ZoomOauth2 = new(
        "ZoomOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest TwitchOauth2 = new(
        "TwitchOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest SpotifyOauth2 = new(
        "SpotifyOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest DropboxOauth2 = new(
        "DropboxOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest NotionOauth2 = new(
        "NotionOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest HubspotOauth2 = new(
        "HubspotOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest CyberArkOauth2 = new(
        "CyberArkOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest FusionAuthOauth2 = new(
        "FusionAuthOauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest Auth0Oauth2 = new(
        "Auth0Oauth2");

    public static readonly CredentialProviderVendorIdentitiesCreateOauth2CredentialProviderRequest CognitoOauth2 = new(
        "CognitoOauth2");

    public TResult Match<TResult>(Func<TResult> onGoogleOauth2,
        Func<TResult> onGithubOauth2,
        Func<TResult> onSlackOauth2,
        Func<TResult> onSalesforceOauth2,
        Func<TResult> onMicrosoftOauth2,
        Func<TResult> onCustomOauth2,
        Func<TResult> onAtlassianOauth2,
        Func<TResult> onLinkedinOauth2,
        Func<TResult> onXOauth2,
        Func<TResult> onOktaOauth2,
        Func<TResult> onOneLoginOauth2,
        Func<TResult> onPingOneOauth2,
        Func<TResult> onFacebookOauth2,
        Func<TResult> onYandexOauth2,
        Func<TResult> onRedditOauth2,
        Func<TResult> onZoomOauth2,
        Func<TResult> onTwitchOauth2,
        Func<TResult> onSpotifyOauth2,
        Func<TResult> onDropboxOauth2,
        Func<TResult> onNotionOauth2,
        Func<TResult> onHubspotOauth2,
        Func<TResult> onCyberArkOauth2,
        Func<TResult> onFusionAuthOauth2,
        Func<TResult> onAuth0Oauth2,
        Func<TResult> onCognitoOauth2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GoogleOauth2 => onGoogleOauth2(),
            _ when this == GithubOauth2 => onGithubOauth2(),
            _ when this == SlackOauth2 => onSlackOauth2(),
            _ when this == SalesforceOauth2 => onSalesforceOauth2(),
            _ when this == MicrosoftOauth2 => onMicrosoftOauth2(),
            _ when this == CustomOauth2 => onCustomOauth2(),
            _ when this == AtlassianOauth2 => onAtlassianOauth2(),
            _ when this == LinkedinOauth2 => onLinkedinOauth2(),
            _ when this == XOauth2 => onXOauth2(),
            _ when this == OktaOauth2 => onOktaOauth2(),
            _ when this == OneLoginOauth2 => onOneLoginOauth2(),
            _ when this == PingOneOauth2 => onPingOneOauth2(),
            _ when this == FacebookOauth2 => onFacebookOauth2(),
            _ when this == YandexOauth2 => onYandexOauth2(),
            _ when this == RedditOauth2 => onRedditOauth2(),
            _ when this == ZoomOauth2 => onZoomOauth2(),
            _ when this == TwitchOauth2 => onTwitchOauth2(),
            _ when this == SpotifyOauth2 => onSpotifyOauth2(),
            _ when this == DropboxOauth2 => onDropboxOauth2(),
            _ when this == NotionOauth2 => onNotionOauth2(),
            _ when this == HubspotOauth2 => onHubspotOauth2(),
            _ when this == CyberArkOauth2 => onCyberArkOauth2(),
            _ when this == FusionAuthOauth2 => onFusionAuthOauth2(),
            _ when this == Auth0Oauth2 => onAuth0Oauth2(),
            _ when this == CognitoOauth2 => onCognitoOauth2(),
            _ => otherwise(Value)
        };

    public void Match(Action onGoogleOauth2,
        Action onGithubOauth2,
        Action onSlackOauth2,
        Action onSalesforceOauth2,
        Action onMicrosoftOauth2,
        Action onCustomOauth2,
        Action onAtlassianOauth2,
        Action onLinkedinOauth2,
        Action onXOauth2,
        Action onOktaOauth2,
        Action onOneLoginOauth2,
        Action onPingOneOauth2,
        Action onFacebookOauth2,
        Action onYandexOauth2,
        Action onRedditOauth2,
        Action onZoomOauth2,
        Action onTwitchOauth2,
        Action onSpotifyOauth2,
        Action onDropboxOauth2,
        Action onNotionOauth2,
        Action onHubspotOauth2,
        Action onCyberArkOauth2,
        Action onFusionAuthOauth2,
        Action onAuth0Oauth2,
        Action onCognitoOauth2,
        Action<string> otherwise)
    {
        if (this == GoogleOauth2) onGoogleOauth2();
        else if (this == GithubOauth2) onGithubOauth2();
        else if (this == SlackOauth2) onSlackOauth2();
        else if (this == SalesforceOauth2) onSalesforceOauth2();
        else if (this == MicrosoftOauth2) onMicrosoftOauth2();
        else if (this == CustomOauth2) onCustomOauth2();
        else if (this == AtlassianOauth2) onAtlassianOauth2();
        else if (this == LinkedinOauth2) onLinkedinOauth2();
        else if (this == XOauth2) onXOauth2();
        else if (this == OktaOauth2) onOktaOauth2();
        else if (this == OneLoginOauth2) onOneLoginOauth2();
        else if (this == PingOneOauth2) onPingOneOauth2();
        else if (this == FacebookOauth2) onFacebookOauth2();
        else if (this == YandexOauth2) onYandexOauth2();
        else if (this == RedditOauth2) onRedditOauth2();
        else if (this == ZoomOauth2) onZoomOauth2();
        else if (this == TwitchOauth2) onTwitchOauth2();
        else if (this == SpotifyOauth2) onSpotifyOauth2();
        else if (this == DropboxOauth2) onDropboxOauth2();
        else if (this == NotionOauth2) onNotionOauth2();
        else if (this == HubspotOauth2) onHubspotOauth2();
        else if (this == CyberArkOauth2) onCyberArkOauth2();
        else if (this == FusionAuthOauth2) onFusionAuthOauth2();
        else if (this == Auth0Oauth2) onAuth0Oauth2();
        else if (this == CognitoOauth2) onCognitoOauth2();
        else otherwise(Value);
    }
}
