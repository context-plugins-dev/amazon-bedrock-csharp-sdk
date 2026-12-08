using System;
using System.Net.Http;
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
using AmazonBedrock.Requests.ProvisionedThroughput;

namespace AmazonBedrock.Api;

public sealed class ProvisionedThroughput
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ProvisionedThroughput(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Provisioned Model Throughput
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProvisionedModelThroughputResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProvisionedModelThroughput2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates dedicated throughput for a base or custom model with the model units and for the duration that you specify. For pricing details, see Amazon Bedrock Pricing. For more information, see Provisioned Throughput in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<CreateProvisionedModelThroughputResponse> CreateProvisionedModelThroughput2(CreateProvisionedModelThroughput2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/provisioned-model-throughput"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateProvisionedModelThroughputResponse>(),
            CreateProvisionedModelThroughput2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Provisioned Model Throughputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProvisionedModelThroughputsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProvisionedModelThroughputs2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the Provisioned Throughputs in the account. For more information, see Provisioned Throughput in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<ListProvisionedModelThroughputsResponse> ListProvisionedModelThroughputs2(ListProvisionedModelThroughputs2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/provisioned-model-throughputs"),
            [],
            [
                new Param("creationTimeAfter", request.CreationTimeAfter?.ToIso8601()),
                new Param("creationTimeBefore", request.CreationTimeBefore?.ToIso8601()),
                new Param("statusEquals", request.StatusEquals),
                new Param("modelArnEquals", request.ModelArnEquals),
                new Param("nameContains", request.NameContains),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProvisionedModelThroughputsResponse>(),
            ListProvisionedModelThroughputs2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
