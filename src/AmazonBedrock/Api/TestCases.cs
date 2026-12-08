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
using AmazonBedrock.Requests.TestCases;

namespace AmazonBedrock.Api;

public sealed class TestCases
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TestCases(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Automated Reasoning Policy Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAutomatedReasoningPolicyTestCaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAutomatedReasoningPolicyTestCaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a test for an Automated Reasoning policy. Tests validate that your policy works as expected by providing sample inputs and expected outcomes. Use tests to verify policy behavior before deploying to production.
    /// </remarks>
    public Task<CreateAutomatedReasoningPolicyTestCaseResponse> CreateAutomatedReasoningPolicyTestCase(CreateAutomatedReasoningPolicyTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/test-cases"),
            [new TemplateParam("policyArn", request.PolicyArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAutomatedReasoningPolicyTestCaseResponse>(),
            CreateAutomatedReasoningPolicyTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Automated Reasoning Policy Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAutomatedReasoningPolicyTestCaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an Automated Reasoning policy test. This operation is idempotent; if you delete a test more than once, each call succeeds.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAutomatedReasoningPolicyTestCase(DeleteAutomatedReasoningPolicyTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/test-cases/{testCaseId}"),
            [new TemplateParam("policyArn", request.PolicyArn), new TemplateParam("testCaseId", request.TestCaseId)],
            [new Param("updatedAt", request.UpdatedAt.ToIso8601())],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAutomatedReasoningPolicyTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Automated Reasoning Policy Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAutomatedReasoningPolicyTestCaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAutomatedReasoningPolicyTestCaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves details about a specific Automated Reasoning policy test.
    /// </remarks>
    public Task<GetAutomatedReasoningPolicyTestCaseResponse> GetAutomatedReasoningPolicyTestCase(GetAutomatedReasoningPolicyTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/test-cases/{testCaseId}"),
            [new TemplateParam("policyArn", request.PolicyArn), new TemplateParam("testCaseId", request.TestCaseId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAutomatedReasoningPolicyTestCaseResponse>(),
            GetAutomatedReasoningPolicyTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Automated Reasoning Policy Test Cases
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAutomatedReasoningPolicyTestCasesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAutomatedReasoningPolicyTestCasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists tests for an Automated Reasoning policy. We recommend using pagination to ensure that the operation returns quickly and successfully.
    /// </remarks>
    public Task<ListAutomatedReasoningPolicyTestCasesResponse> ListAutomatedReasoningPolicyTestCases(ListAutomatedReasoningPolicyTestCasesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/test-cases"),
            [new TemplateParam("policyArn", request.PolicyArn)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAutomatedReasoningPolicyTestCasesResponse>(),
            ListAutomatedReasoningPolicyTestCasesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Automated Reasoning Policy Test Case
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAutomatedReasoningPolicyTestCaseResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAutomatedReasoningPolicyTestCaseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing Automated Reasoning policy test. You can modify the content, query, expected result, and confidence threshold.
    /// </remarks>
    public Task<UpdateAutomatedReasoningPolicyTestCaseResponse> UpdateAutomatedReasoningPolicyTestCase(UpdateAutomatedReasoningPolicyTestCaseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/test-cases/{testCaseId}"),
            [new TemplateParam("policyArn", request.PolicyArn), new TemplateParam("testCaseId", request.TestCaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAutomatedReasoningPolicyTestCaseResponse>(),
            UpdateAutomatedReasoningPolicyTestCaseError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
