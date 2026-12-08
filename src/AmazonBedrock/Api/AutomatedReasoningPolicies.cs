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
using AmazonBedrock.Requests.AutomatedReasoningPolicies;

namespace AmazonBedrock.Api;

public sealed class AutomatedReasoningPolicies
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AutomatedReasoningPolicies(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Automated Reasoning Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAutomatedReasoningPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAutomatedReasoningPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Automated Reasoning policy for Amazon Bedrock Guardrails. Automated Reasoning policies use mathematical techniques to detect hallucinations, suggest corrections, and highlight unstated assumptions in the responses of your GenAI application. To create a policy, you upload a source document that describes the rules that you're encoding. Automated Reasoning extracts important concepts from the source document that will become variables in the policy and infers policy rules.
    /// </remarks>
    public Task<CreateAutomatedReasoningPolicyResponse> CreateAutomatedReasoningPolicy(CreateAutomatedReasoningPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/automated-reasoning-policies"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAutomatedReasoningPolicyResponse>(),
            CreateAutomatedReasoningPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Automated Reasoning Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAutomatedReasoningPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an Automated Reasoning policy or policy version. This operation is idempotent. If you delete a policy more than once, each call succeeds. Deleting a policy removes it permanently and cannot be undone.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAutomatedReasoningPolicy(DeleteAutomatedReasoningPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/automated-reasoning-policies/{policyArn}"),
            [new TemplateParam("policyArn", request.PolicyArn)],
            [new Param("force", request.Force)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAutomatedReasoningPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Automated Reasoning Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAutomatedReasoningPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAutomatedReasoningPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves details about an Automated Reasoning policy or policy version. Returns information including the policy definition, metadata, and timestamps.
    /// </remarks>
    public Task<GetAutomatedReasoningPolicyResponse> GetAutomatedReasoningPolicy(GetAutomatedReasoningPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/automated-reasoning-policies/{policyArn}"),
            [new TemplateParam("policyArn", request.PolicyArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAutomatedReasoningPolicyResponse>(),
            GetAutomatedReasoningPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Automated Reasoning Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAutomatedReasoningPoliciesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAutomatedReasoningPoliciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all Automated Reasoning policies in your account, with optional filtering by policy ARN. This helps you manage and discover existing policies.
    /// </remarks>
    public Task<ListAutomatedReasoningPoliciesResponse> ListAutomatedReasoningPolicies(ListAutomatedReasoningPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/automated-reasoning-policies"),
            [],
            [
                new Param("policyArn", request.PolicyArn),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAutomatedReasoningPoliciesResponse>(),
            ListAutomatedReasoningPoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Automated Reasoning Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAutomatedReasoningPolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAutomatedReasoningPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing Automated Reasoning policy with new rules, variables, or configuration. This creates a new version of the policy while preserving the previous version.
    /// </remarks>
    public Task<UpdateAutomatedReasoningPolicyResponse> UpdateAutomatedReasoningPolicy(UpdateAutomatedReasoningPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/automated-reasoning-policies/{policyArn}"),
            [new TemplateParam("policyArn", request.PolicyArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAutomatedReasoningPolicyResponse>(),
            UpdateAutomatedReasoningPolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
