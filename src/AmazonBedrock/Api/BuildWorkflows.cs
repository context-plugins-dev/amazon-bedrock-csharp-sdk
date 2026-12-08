using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonBedrock.Core;
using AmazonBedrock.Core.Exceptions;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Core.Request;
using AmazonBedrock.Core.Response;
using AmazonBedrock.Errors;
using AmazonBedrock.Models;
using AmazonBedrock.Requests.BuildWorkflows;

namespace AmazonBedrock.Api;

public sealed class BuildWorkflows
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal BuildWorkflows(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Automated Reasoning Policy Build Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAutomatedReasoningPolicyBuildWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an Automated Reasoning policy build workflow and its associated artifacts. This permanently removes the workflow history and any generated assets.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAutomatedReasoningPolicyBuildWorkflow(DeleteAutomatedReasoningPolicyBuildWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows/{buildWorkflowId}"),
            [
                new TemplateParam("policyArn", request.PolicyArn),
                new TemplateParam("buildWorkflowId", request.BuildWorkflowId),
            ],
            [new Param("updatedAt", request.UpdatedAt.ToIso8601())],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAutomatedReasoningPolicyBuildWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Automated Reasoning Policy Build Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAutomatedReasoningPolicyBuildWorkflowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAutomatedReasoningPolicyBuildWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about an Automated Reasoning policy build workflow, including its status, configuration, and metadata.
    /// </remarks>
    public Task<GetAutomatedReasoningPolicyBuildWorkflowResponse> GetAutomatedReasoningPolicyBuildWorkflow(GetAutomatedReasoningPolicyBuildWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows/{buildWorkflowId}"),
            [
                new TemplateParam("policyArn", request.PolicyArn),
                new TemplateParam("buildWorkflowId", request.BuildWorkflowId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAutomatedReasoningPolicyBuildWorkflowResponse>(),
            GetAutomatedReasoningPolicyBuildWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Automated Reasoning Policy Build Workflows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAutomatedReasoningPolicyBuildWorkflowsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAutomatedReasoningPolicyBuildWorkflowsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all build workflows for an Automated Reasoning policy, showing the history of policy creation and modification attempts.
    /// </remarks>
    public Task<ListAutomatedReasoningPolicyBuildWorkflowsResponse> ListAutomatedReasoningPolicyBuildWorkflows(ListAutomatedReasoningPolicyBuildWorkflowsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows"),
            [new TemplateParam("policyArn", request.PolicyArn)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAutomatedReasoningPolicyBuildWorkflowsResponse>(),
            ListAutomatedReasoningPolicyBuildWorkflowsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
