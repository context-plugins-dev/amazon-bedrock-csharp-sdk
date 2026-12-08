using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonBedrock.Core;
using AmazonBedrock.Core.Exceptions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Core.Request;
using AmazonBedrock.Core.Response;
using AmazonBedrock.Errors;
using AmazonBedrock.Models;
using AmazonBedrock.Requests.Rules;

namespace AmazonBedrock.Api;

public sealed class Rules
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Rules(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Gateway Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateGatewayRuleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateGatewayRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a rule for a gateway. Rules define conditions and actions that control how requests are routed and processed through the gateway, including principal-based access control and path-based routing.
    /// </remarks>
    public Task<CreateGatewayRuleResponse> CreateGatewayRule(CreateGatewayRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/rules"),
            [new TemplateParam("gatewayIdentifier", request.GatewayIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateGatewayRuleResponse>(),
            CreateGatewayRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Gateway Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteGatewayRuleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteGatewayRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a gateway rule.
    /// </remarks>
    public Task<DeleteGatewayRuleResponse> DeleteGatewayRule(DeleteGatewayRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/rules/{ruleId}"),
            [
                new TemplateParam("gatewayIdentifier", request.GatewayIdentifier),
                new TemplateParam("ruleId", request.RuleId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteGatewayRuleResponse>(),
            DeleteGatewayRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Gateway Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetGatewayRuleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetGatewayRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about a specific gateway rule.
    /// </remarks>
    public Task<GetGatewayRuleResponse> GetGatewayRule(GetGatewayRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/rules/{ruleId}"),
            [
                new TemplateParam("gatewayIdentifier", request.GatewayIdentifier),
                new TemplateParam("ruleId", request.RuleId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetGatewayRuleResponse>(),
            GetGatewayRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Gateway Rules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListGatewayRulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListGatewayRulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all rules for a gateway.
    /// </remarks>
    public Task<ListGatewayRulesResponse> ListGatewayRules(ListGatewayRulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/rules"),
            [new TemplateParam("gatewayIdentifier", request.GatewayIdentifier)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListGatewayRulesResponse>(),
            ListGatewayRulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Gateway Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateGatewayRuleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateGatewayRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a gateway rule's priority, conditions, actions, or description.
    /// </remarks>
    public Task<UpdateGatewayRuleResponse> UpdateGatewayRule(UpdateGatewayRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/rules/{ruleId}"),
            [
                new TemplateParam("gatewayIdentifier", request.GatewayIdentifier),
                new TemplateParam("ruleId", request.RuleId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateGatewayRuleResponse>(),
            UpdateGatewayRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
