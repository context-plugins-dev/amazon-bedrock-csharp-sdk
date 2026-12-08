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
using AmazonBedrock.Requests.Inference;

namespace AmazonBedrock.Api;

public sealed class Inference
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Inference(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Invoke Model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeModelResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeModelError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Invokes the specified Amazon Bedrock model to run inference using the prompt and inference parameters provided in the request body. You use model inference to generate text, images, and embeddings. For example code, see Invoke model code examples in the Amazon Bedrock User Guide. This operation requires permission for the bedrock:InvokeModel action. To deny all inference access to resources that you specify in the modelId field, you need to deny access to the bedrock:InvokeModel and bedrock:InvokeModelWithResponseStream actions. Doing this also denies access to the resource through the Converse API actions (Converse and ConverseStream). For more information see Deny access for inference on specific models. For troubleshooting some of the common errors you might encounter when using the InvokeModel API, see Troubleshooting Amazon Bedrock API Error Codes in the Amazon Bedrock User Guide
    /// </remarks>
    public Task<InvokeModelResponse> InvokeModel(InvokeModelRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAsyncInvokeApi("/model/{modelId}/invoke"),
            [new TemplateParam("modelId", request.ModelId)],
            [],
            [
                new HeaderParam("Accept", request.Accept),
                new HeaderParam("X-Amzn-Bedrock-Trace", request.XAmznBedrockTrace),
                new HeaderParam("X-Amzn-Bedrock-GuardrailIdentifier", request.XAmznBedrockGuardrailIdentifier),
                new HeaderParam("X-Amzn-Bedrock-GuardrailVersion", request.XAmznBedrockGuardrailVersion),
                new HeaderParam(
                    "X-Amzn-Bedrock-PerformanceConfig-Latency",
                    request.XAmznBedrockPerformanceConfigLatency),
                new HeaderParam("X-Amzn-Bedrock-Service-Tier", request.XAmznBedrockServiceTier),
                new HeaderParam("X-Amzn-Bedrock-Request-Metadata", request.XAmznBedrockRequestMetadata),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeModelResponse>(),
            InvokeModelError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Model With Response Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeModelWithResponseStreamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeModelWithResponseStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Invoke the specified Amazon Bedrock model to run inference using the prompt and inference parameters provided in the request body. The response is returned in a stream. To see if a model supports streaming, call GetFoundationModel and check the responseStreamingSupported field in the response. The CLI doesn't support streaming operations in Amazon Bedrock, including InvokeModelWithResponseStream. For example code, see Invoke model with streaming code example in the Amazon Bedrock User Guide. This operation requires permissions to perform the bedrock:InvokeModelWithResponseStream action. To deny all inference access to resources that you specify in the modelId field, you need to deny access to the bedrock:InvokeModel and bedrock:InvokeModelWithResponseStream actions. Doing this also denies access to the resource through the Converse API actions (Converse and ConverseStream). For more information see Deny access for inference on specific models. For troubleshooting some of the common errors you might encounter when using the InvokeModelWithResponseStream API, see Troubleshooting Amazon Bedrock API Error Codes in the Amazon Bedrock User Guide
    /// </remarks>
    public Task<InvokeModelWithResponseStreamResponse> InvokeModelWithResponseStream(InvokeModelWithResponseStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAsyncInvokeApi("/model/{modelId}/invoke-with-response-stream"),
            [new TemplateParam("modelId", request.ModelId)],
            [],
            [
                new HeaderParam("X-Amzn-Bedrock-Accept", request.XAmznBedrockAccept),
                new HeaderParam("X-Amzn-Bedrock-Trace", request.XAmznBedrockTrace),
                new HeaderParam("X-Amzn-Bedrock-GuardrailIdentifier", request.XAmznBedrockGuardrailIdentifier),
                new HeaderParam("X-Amzn-Bedrock-GuardrailVersion", request.XAmznBedrockGuardrailVersion),
                new HeaderParam(
                    "X-Amzn-Bedrock-PerformanceConfig-Latency",
                    request.XAmznBedrockPerformanceConfigLatency),
                new HeaderParam("X-Amzn-Bedrock-Service-Tier", request.XAmznBedrockServiceTier),
                new HeaderParam("X-Amzn-Bedrock-Request-Metadata", request.XAmznBedrockRequestMetadata),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeModelWithResponseStreamResponse>(),
            InvokeModelWithResponseStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
