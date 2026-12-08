using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonBedrock.Core;
using AmazonBedrock.Core.Exceptions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Core.Request;
using AmazonBedrock.Core.Response;
using AmazonBedrock.Errors;
using AmazonBedrock.Models;
using AmazonBedrock.Requests.Identities;

namespace AmazonBedrock.Api;

public sealed class Identities
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Identities(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Complete Resource Token Auth
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompleteResourceTokenAuthError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Confirms the user authentication session for obtaining OAuth2.0 tokens for a resource.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CompleteResourceTokenAuth(CompleteResourceTokenAuthRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/identities/CompleteResourceTokenAuth"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CompleteResourceTokenAuthError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Api Key Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateApiKeyCredentialProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateApiKeyCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new API key credential provider.
    /// </remarks>
    public Task<CreateApiKeyCredentialProviderResponse> CreateApiKeyCredentialProvider(CreateApiKeyCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/CreateApiKeyCredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateApiKeyCredentialProviderResponse>(),
            CreateApiKeyCredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Consent Portal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConsentPortalResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConsentPortalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new consent portal.
    /// </remarks>
    public Task<CreateConsentPortalResponse> CreateConsentPortal(CreateConsentPortalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/CreateConsentPortal"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConsentPortalResponse>(),
            CreateConsentPortalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Oauth2Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateOauth2CredentialProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateOauth2CredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new OAuth2 credential provider.
    /// </remarks>
    public Task<CreateOauth2CredentialProviderResponse> CreateOauth2CredentialProvider(CreateOauth2CredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/CreateOauth2CredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateOauth2CredentialProviderResponse>(),
            CreateOauth2CredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Payment Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePaymentCredentialProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePaymentCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new payment credential provider for storing authentication credentials used by payment connectors to communicate with external payment providers.
    /// </remarks>
    public Task<CreatePaymentCredentialProviderResponse> CreatePaymentCredentialProvider(CreatePaymentCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/CreatePaymentCredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePaymentCredentialProviderResponse>(),
            CreatePaymentCredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Workload Identity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateWorkloadIdentityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWorkloadIdentityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new workload identity.
    /// </remarks>
    public Task<CreateWorkloadIdentityResponse> CreateWorkloadIdentity(CreateWorkloadIdentityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/CreateWorkloadIdentity"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWorkloadIdentityResponse>(),
            CreateWorkloadIdentityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Api Key Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteApiKeyCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an API key credential provider.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteApiKeyCredentialProvider(DeleteApiKeyCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/DeleteApiKeyCredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteApiKeyCredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Consent Portal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConsentPortalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a consent portal.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteConsentPortal(DeleteConsentPortalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/DeleteConsentPortal"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteConsentPortalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Oauth2Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteOauth2CredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an OAuth2 credential provider.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteOauth2CredentialProvider(DeleteOauth2CredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/DeleteOauth2CredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteOauth2CredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Payment Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePaymentCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a payment credential provider and its associated stored credentials.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeletePaymentCredentialProvider(DeletePaymentCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/DeletePaymentCredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeletePaymentCredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Workload Identity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWorkloadIdentityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a workload identity.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteWorkloadIdentity(DeleteWorkloadIdentityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/DeleteWorkloadIdentity"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWorkloadIdentityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Api Key Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetApiKeyCredentialProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiKeyCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an API key credential provider.
    /// </remarks>
    public Task<GetApiKeyCredentialProviderResponse> GetApiKeyCredentialProvider(GetApiKeyCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/GetApiKeyCredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetApiKeyCredentialProviderResponse>(),
            GetApiKeyCredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Consent Portal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConsentPortalResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConsentPortalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a consent portal.
    /// </remarks>
    public Task<GetConsentPortalResponse> GetConsentPortal(GetConsentPortalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/GetConsentPortal"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetConsentPortalResponse>(),
            GetConsentPortalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Oauth2Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetOauth2CredentialProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOauth2CredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about an OAuth2 credential provider.
    /// </remarks>
    public Task<GetOauth2CredentialProviderResponse> GetOauth2CredentialProvider(GetOauth2CredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/GetOauth2CredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetOauth2CredentialProviderResponse>(),
            GetOauth2CredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Payment Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPaymentCredentialProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPaymentCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific payment credential provider.
    /// </remarks>
    public Task<GetPaymentCredentialProviderResponse> GetPaymentCredentialProvider(GetPaymentCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/GetPaymentCredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetPaymentCredentialProviderResponse>(),
            GetPaymentCredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Api Key
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetResourceApiKeyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourceApiKeyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the API key associated with an API key credential provider.
    /// </remarks>
    public Task<GetResourceApiKeyResponse> GetResourceApiKey(GetResourceApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/identities/api-key"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetResourceApiKeyResponse>(),
            GetResourceApiKeyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Oauth2Token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetResourceOauth2TokenResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourceOauth2TokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the OAuth 2.0 token of the provided resource.
    /// </remarks>
    public Task<GetResourceOauth2TokenResponse> GetResourceOauth2Token(GetResourceOauth2TokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/identities/oauth2/token"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetResourceOauth2TokenResponse>(),
            GetResourceOauth2TokenError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Resource Payment Token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetResourcePaymentTokenResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourcePaymentTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Generates authentication tokens for payment providers that use vendor-specific authentication mechanisms.
    /// </remarks>
    public Task<GetResourcePaymentTokenResponse> GetResourcePaymentToken(GetResourcePaymentTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/identities/payment/token"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetResourcePaymentTokenResponse>(),
            GetResourcePaymentTokenError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Token Vault
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTokenVaultResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTokenVaultError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a token vault.
    /// </remarks>
    public Task<GetTokenVaultResponse> GetTokenVault(GetTokenVaultRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/get-token-vault"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetTokenVaultResponse>(),
            GetTokenVaultError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workload Access Token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWorkloadAccessTokenResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkloadAccessTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Obtains a workload access token for agentic workloads not acting on behalf of a user.
    /// </remarks>
    public Task<GetWorkloadAccessTokenResponse> GetWorkloadAccessToken(GetWorkloadAccessTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/identities/GetWorkloadAccessToken"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetWorkloadAccessTokenResponse>(),
            GetWorkloadAccessTokenError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workload Access Token For JWT
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWorkloadAccessTokenForJwtResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkloadAccessTokenForJwtError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Obtains a workload access token for agentic workloads acting on behalf of a user, using a JWT token.
    /// </remarks>
    public Task<GetWorkloadAccessTokenForJwtResponse> GetWorkloadAccessTokenForJwt(GetWorkloadAccessTokenForJwtRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/identities/GetWorkloadAccessTokenForJWT"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetWorkloadAccessTokenForJwtResponse>(),
            GetWorkloadAccessTokenForJwtError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workload Access Token For User Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWorkloadAccessTokenForUserIdResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkloadAccessTokenForUserIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Obtains a workload access token for agentic workloads acting on behalf of a user, using the user's ID.
    /// </remarks>
    public Task<GetWorkloadAccessTokenForUserIdResponse> GetWorkloadAccessTokenForUserId(GetWorkloadAccessTokenForUserIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/identities/GetWorkloadAccessTokenForUserId"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetWorkloadAccessTokenForUserIdResponse>(),
            GetWorkloadAccessTokenForUserIdError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workload Identity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWorkloadIdentityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkloadIdentityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a workload identity.
    /// </remarks>
    public Task<GetWorkloadIdentityResponse> GetWorkloadIdentity(GetWorkloadIdentityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/GetWorkloadIdentity"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetWorkloadIdentityResponse>(),
            GetWorkloadIdentityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Api Key Credential Providers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListApiKeyCredentialProvidersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListApiKeyCredentialProvidersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all API key credential providers in your account.
    /// </remarks>
    public Task<ListApiKeyCredentialProvidersResponse> ListApiKeyCredentialProviders(ListApiKeyCredentialProvidersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/ListApiKeyCredentialProviders"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListApiKeyCredentialProvidersResponse>(),
            ListApiKeyCredentialProvidersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Consent Portals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConsentPortalsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConsentPortalsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all of the consent portals in your account.
    /// </remarks>
    public Task<ListConsentPortalsResponse> ListConsentPortals(ListConsentPortalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/ListConsentPortals"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListConsentPortalsResponse>(),
            ListConsentPortalsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Oauth2Credential Providers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListOauth2CredentialProvidersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOauth2CredentialProvidersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all OAuth2 credential providers in your account.
    /// </remarks>
    public Task<ListOauth2CredentialProvidersResponse> ListOauth2CredentialProviders(ListOauth2CredentialProvidersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/ListOauth2CredentialProviders"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListOauth2CredentialProvidersResponse>(),
            ListOauth2CredentialProvidersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Payment Credential Providers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPaymentCredentialProvidersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPaymentCredentialProvidersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all payment credential providers in the account.
    /// </remarks>
    public Task<ListPaymentCredentialProvidersResponse> ListPaymentCredentialProviders(ListPaymentCredentialProvidersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/ListPaymentCredentialProviders"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListPaymentCredentialProvidersResponse>(),
            ListPaymentCredentialProvidersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workload Identities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListWorkloadIdentitiesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWorkloadIdentitiesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all workload identities in your account.
    /// </remarks>
    public Task<ListWorkloadIdentitiesResponse> ListWorkloadIdentities(ListWorkloadIdentitiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/ListWorkloadIdentities"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListWorkloadIdentitiesResponse>(),
            ListWorkloadIdentitiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reset Token Vault Key Material
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ResetTokenVaultKeyMaterialResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ResetTokenVaultKeyMaterialError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Resets the key material for a token vault whose customer managed KMS key has been deleted, and re-encrypts the token vault with an Amazon Web Services managed key so that you can use the token vault again. This operation can't be undone. The reset permanently deletes the OAuth2 access tokens and refresh tokens stored in the token vault, including tokens obtained through all supported flows. After the reset, your agents must complete these flows again to get new tokens, and for user-delegated flows your users must authorize access again. The reset doesn't delete your credential providers or their configuration. You can reset a token vault only if its customer managed key has been deleted. If the key still exists, including when it's disabled or scheduled for deletion, this operation returns a ValidationException. To use the token vault again, enable the key or cancel its scheduled deletion in KMS. To switch to a different key, use SetTokenVaultCMK.
    /// </remarks>
    public Task<ResetTokenVaultKeyMaterialResponse> ResetTokenVaultKeyMaterial(ResetTokenVaultKeyMaterialRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/reset-token-vault-key-material"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ResetTokenVaultKeyMaterialResponse>(),
            ResetTokenVaultKeyMaterialError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set Token Vault CMK
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SetTokenVaultCmkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SetTokenVaultCmkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the customer master key (CMK) for a token vault.
    /// </remarks>
    public Task<SetTokenVaultCmkResponse> SetTokenVaultCmk(SetTokenVaultCmkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/set-token-vault-cmk"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SetTokenVaultCmkResponse>(),
            SetTokenVaultCmkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Api Key Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateApiKeyCredentialProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateApiKeyCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing API key credential provider.
    /// </remarks>
    public Task<UpdateApiKeyCredentialProviderResponse> UpdateApiKeyCredentialProvider(UpdateApiKeyCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/UpdateApiKeyCredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateApiKeyCredentialProviderResponse>(),
            UpdateApiKeyCredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Consent Portal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateConsentPortalResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConsentPortalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing consent portal.
    /// </remarks>
    public Task<UpdateConsentPortalResponse> UpdateConsentPortal(UpdateConsentPortalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/UpdateConsentPortal"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConsentPortalResponse>(),
            UpdateConsentPortalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Oauth2Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateOauth2CredentialProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateOauth2CredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing OAuth2 credential provider.
    /// </remarks>
    public Task<UpdateOauth2CredentialProviderResponse> UpdateOauth2CredentialProvider(UpdateOauth2CredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/UpdateOauth2CredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateOauth2CredentialProviderResponse>(),
            UpdateOauth2CredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Payment Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdatePaymentCredentialProviderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePaymentCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing payment credential provider with new authentication credentials.
    /// </remarks>
    public Task<UpdatePaymentCredentialProviderResponse> UpdatePaymentCredentialProvider(UpdatePaymentCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/UpdatePaymentCredentialProvider"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePaymentCredentialProviderResponse>(),
            UpdatePaymentCredentialProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workload Identity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateWorkloadIdentityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWorkloadIdentityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing workload identity.
    /// </remarks>
    public Task<UpdateWorkloadIdentityResponse> UpdateWorkloadIdentity(UpdateWorkloadIdentityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/identities/UpdateWorkloadIdentity"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateWorkloadIdentityResponse>(),
            UpdateWorkloadIdentityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
