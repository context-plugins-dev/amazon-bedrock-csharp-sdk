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
using AmazonBedrock.Requests.FoundationModels;

namespace AmazonBedrock.Api;

public sealed class FoundationModels
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FoundationModels(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Foundation Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFoundationModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFoundationModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get details about a Amazon Bedrock foundation model.
    /// </remarks>
    public Task<GetFoundationModelResponse> GetFoundationModel(GetFoundationModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/foundation-models/{modelIdentifier}"),
            [new TemplateParam("modelIdentifier", request.ModelIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFoundationModelResponse>(),
            GetFoundationModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Foundation Models
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFoundationModelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFoundationModelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists Amazon Bedrock foundation models that you can use. You can filter the results with the request parameters. For more information, see Foundation models in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<ListFoundationModelsResponse> ListFoundationModels(ListFoundationModelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/foundation-models"),
            [],
            [
                new Param("byProvider", request.ByProvider),
                new Param("byCustomizationType", request.ByCustomizationType),
                new Param("byOutputModality", request.ByOutputModality),
                new Param("byInferenceType", request.ByInferenceType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFoundationModelsResponse>(),
            ListFoundationModelsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
