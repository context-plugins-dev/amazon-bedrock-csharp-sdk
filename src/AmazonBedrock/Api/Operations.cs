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
using AmazonBedrock.Requests.Operations;

namespace AmazonBedrock.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Agentic Retrieve Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AgenticRetrieveStreamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AgenticRetrieveStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information from one or more knowledge bases using an agentic approach. Agentic retrieval uses a foundation model to intelligently decompose complex queries into sub-queries and iteratively retrieve relevant information from your knowledge bases. This approach improves retrieval accuracy for complex, multi-step questions that a single retrieval pass might not fully address. The operation returns results through a stream that includes retrieval results, trace events for visibility into the process, and a generated response synthesized from the results by default, which can be turned off.
    /// </remarks>
    public Task<AgenticRetrieveStreamResponse> AgenticRetrieveStream(AgenticRetrieveStreamOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/agenticRetrieveStream"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AgenticRetrieveStreamResponse>(),
            AgenticRetrieveStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Apply Guardrail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApplyGuardrailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ApplyGuardrailError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The action to apply a guardrail. For troubleshooting some of the common errors you might encounter when using the ApplyGuardrail API, see Troubleshooting Amazon Bedrock API Error Codes in the Amazon Bedrock User Guide
    /// </remarks>
    public Task<ApplyGuardrailResponse> ApplyGuardrail(ApplyGuardrailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAsyncInvokeApi(
                "/guardrail/{guardrailIdentifier}/version/{guardrailVersion}/apply"),
            [
                new TemplateParam("guardrailIdentifier", request.GuardrailIdentifier),
                new TemplateParam("guardrailVersion", request.GuardrailVersion),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApplyGuardrailResponse>(),
            ApplyGuardrailError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Automated Reasoning Policy Build Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelAutomatedReasoningPolicyBuildWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a running Automated Reasoning policy build workflow. This stops the policy generation process and prevents further processing of the source documents.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CancelAutomatedReasoningPolicyBuildWorkflow(CancelAutomatedReasoningPolicyBuildWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows/{buildWorkflowId}/cancel"),
            [
                new TemplateParam("policyArn", request.PolicyArn),
                new TemplateParam("buildWorkflowId", request.BuildWorkflowId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CancelAutomatedReasoningPolicyBuildWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Check Ingested Document Acl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CheckIngestedDocumentAclResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CheckIngestedDocumentAclError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Checks whether a user has access to a specific document by verifying against the ingested access control list (ACL) in a knowledge base. Use this operation to validate that document-level access control is working as expected after ingestion. To use this operation, you must have the bedrock:CheckIngestedDocumentAcl permission.
    /// </remarks>
    public Task<CheckIngestedDocumentAclResponse> CheckIngestedDocumentAcl(CheckIngestedDocumentAclRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary(
                "/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}/check-ingested-document-acl"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CheckIngestedDocumentAclResponse>(),
            CheckIngestedDocumentAclError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Copy Blueprint Stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CopyBlueprintStageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Copies a Blueprint from one stage to another
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CopyBlueprintStage(CopyBlueprintStageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/blueprints/{blueprintArn}/copy-stage"),
            [new TemplateParam("blueprintArn", request.BlueprintArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CopyBlueprintStageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Count Tokens
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CountTokensResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CountTokensError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the token count for a given inference request. This operation helps you estimate token usage before sending requests to foundation models by returning the token count that would be used if the same input were sent to the model in an inference request. Token counting is model-specific because different models use different tokenization strategies. The token count returned by this operation will match the token count that would be charged if the same input were sent to the model in an InvokeModel or Converse request. You can use this operation to: Estimate costs before sending inference requests. Optimize prompts to fit within token limits. Plan for token usage in your applications. This operation accepts the same input formats as InvokeModel and Converse, allowing you to count tokens for both raw text inputs and structured conversation formats. The following operations are related to CountTokens: InvokeModel - Sends inference requests to foundation models Converse - Sends conversation-based inference requests to foundation models
    /// </remarks>
    public Task<CountTokensResponse> CountTokens(CountTokensRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAsyncInvokeApi("/model/{modelId}/count-tokens"),
            [new TemplateParam("modelId", request.ModelId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CountTokensResponse>(),
            CountTokensError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Automated Reasoning Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAutomatedReasoningPolicyVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAutomatedReasoningPolicyVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new version of an existing Automated Reasoning policy. This allows you to iterate on your policy rules while maintaining previous versions for rollback or comparison purposes.
    /// </remarks>
    public Task<CreateAutomatedReasoningPolicyVersionResponse> CreateAutomatedReasoningPolicyVersion(CreateAutomatedReasoningPolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/versions"),
            [new TemplateParam("policyArn", request.PolicyArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAutomatedReasoningPolicyVersionResponse>(),
            CreateAutomatedReasoningPolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Foundation Model Agreement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateFoundationModelAgreementResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateFoundationModelAgreementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Request a model access agreement for the specified model.
    /// </remarks>
    public Task<CreateFoundationModelAgreementResponse> CreateFoundationModelAgreement(CreateFoundationModelAgreementOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/create-foundation-model-agreement"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFoundationModelAgreementResponse>(),
            CreateFoundationModelAgreementError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Model Invocation Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateModelInvocationJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateModelInvocationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a batch inference job to invoke a model on multiple prompts. Format your data according to Format your inference data and upload it to an Amazon S3 bucket. For more information, see Process multiple prompts with batch inference. The response returns a jobArn that you can use to stop or get details about the job.
    /// </remarks>
    public Task<CreateModelInvocationJobResponse> CreateModelInvocationJob(CreateModelInvocationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/model-invocation-job"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateModelInvocationJobResponse>(),
            CreateModelInvocationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Foundation Model Agreement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteFoundationModelAgreementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete the model access agreement for the specified model.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteFoundationModelAgreement(DeleteFoundationModelAgreementOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/delete-foundation-model-agreement"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteFoundationModelAgreementError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Memory
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteMemoryOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMemoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an Amazon Bedrock AgentCore Memory resource. When you delete a memory resource, it is permanently removed.
    /// </remarks>
    public Task<DeleteMemoryOutput> DeleteMemory(DeleteMemoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/memories/{memoryId}/delete"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteMemoryOutput>(),
            DeleteMemoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Marketplace Model Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeregisterMarketplaceModelEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deregisters an endpoint for a model from Amazon Bedrock Marketplace. This operation removes the endpoint's association with Amazon Bedrock but does not delete the underlying Amazon SageMaker endpoint.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeregisterMarketplaceModelEndpoint(DeregisterMarketplaceModelEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/marketplace-model/endpoints/{endpointArn}/registration"),
            [new TemplateParam("endpointArn", request.EndpointArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeregisterMarketplaceModelEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Export Automated Reasoning Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ExportAutomatedReasoningPolicyVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExportAutomatedReasoningPolicyVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Exports the policy definition for an Automated Reasoning policy version. Returns the complete policy definition including rules, variables, and custom variable types in a structured format.
    /// </remarks>
    public Task<ExportAutomatedReasoningPolicyVersionResponse> ExportAutomatedReasoningPolicyVersion(ExportAutomatedReasoningPolicyVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/export"),
            [new TemplateParam("policyArn", request.PolicyArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ExportAutomatedReasoningPolicyVersionResponse>(),
            ExportAutomatedReasoningPolicyVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate Query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenerateQueryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GenerateQueryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Generates an SQL query from a natural language query. For more information, see Generate a query for structured data in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<GenerateQueryResponse> GenerateQuery(GenerateQueryOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/generateQuery"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenerateQueryResponse>(),
            GenerateQueryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Account Data Retention
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAccountDataRetentionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccountDataRetentionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the account-wide data retention mode for Amazon Bedrock.
    /// </remarks>
    public Task<GetAccountDataRetentionResponse> GetAccountDataRetention(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/data-retention"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAccountDataRetentionResponse>(),
            GetAccountDataRetentionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Automated Reasoning Policy Annotations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAutomatedReasoningPolicyAnnotationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAutomatedReasoningPolicyAnnotationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the current annotations for an Automated Reasoning policy build workflow. Annotations contain corrections to the rules, variables and types to be applied to the policy.
    /// </remarks>
    public Task<GetAutomatedReasoningPolicyAnnotationsResponse> GetAutomatedReasoningPolicyAnnotations(GetAutomatedReasoningPolicyAnnotationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows/{buildWorkflowId}/annotations"),
            [
                new TemplateParam("policyArn", request.PolicyArn),
                new TemplateParam("buildWorkflowId", request.BuildWorkflowId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAutomatedReasoningPolicyAnnotationsResponse>(),
            GetAutomatedReasoningPolicyAnnotationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Automated Reasoning Policy Build Workflow Result Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAutomatedReasoningPolicyBuildWorkflowResultAssetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAutomatedReasoningPolicyBuildWorkflowResultAssetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the resulting assets from a completed Automated Reasoning policy build workflow, including build logs, quality reports, and generated policy artifacts.
    /// </remarks>
    public Task<GetAutomatedReasoningPolicyBuildWorkflowResultAssetsResponse> GetAutomatedReasoningPolicyBuildWorkflowResultAssets(GetAutomatedReasoningPolicyBuildWorkflowResultAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows/{buildWorkflowId}/result-assets"),
            [
                new TemplateParam("policyArn", request.PolicyArn),
                new TemplateParam("buildWorkflowId", request.BuildWorkflowId),
            ],
            [new Param("assetType", request.AssetType), new Param("assetId", request.AssetId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAutomatedReasoningPolicyBuildWorkflowResultAssetsResponse>(),
            GetAutomatedReasoningPolicyBuildWorkflowResultAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Automated Reasoning Policy Next Scenario
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAutomatedReasoningPolicyNextScenarioResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAutomatedReasoningPolicyNextScenarioError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the next test scenario for validating an Automated Reasoning policy. This is used during the interactive policy refinement process to test policy behavior.
    /// </remarks>
    public Task<GetAutomatedReasoningPolicyNextScenarioResponse> GetAutomatedReasoningPolicyNextScenario(GetAutomatedReasoningPolicyNextScenarioRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows/{buildWorkflowId}/scenarios"),
            [
                new TemplateParam("policyArn", request.PolicyArn),
                new TemplateParam("buildWorkflowId", request.BuildWorkflowId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAutomatedReasoningPolicyNextScenarioResponse>(),
            GetAutomatedReasoningPolicyNextScenarioError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Automated Reasoning Policy Test Result
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAutomatedReasoningPolicyTestResultResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAutomatedReasoningPolicyTestResultError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the test result for a specific Automated Reasoning policy test. Returns detailed validation findings and execution status.
    /// </remarks>
    public Task<GetAutomatedReasoningPolicyTestResultResponse> GetAutomatedReasoningPolicyTestResult(GetAutomatedReasoningPolicyTestResultRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows/{buildWorkflowId}/test-cases/{testCaseId}/test-results"),
            [
                new TemplateParam("policyArn", request.PolicyArn),
                new TemplateParam("buildWorkflowId", request.BuildWorkflowId),
                new TemplateParam("testCaseId", request.TestCaseId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAutomatedReasoningPolicyTestResultResponse>(),
            GetAutomatedReasoningPolicyTestResultError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Blueprint Optimization Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetBlueprintOptimizationStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBlueprintOptimizationStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// API used to get blueprint optimization status.
    /// </remarks>
    public Task<GetBlueprintOptimizationStatusResponse> GetBlueprintOptimizationStatus(GetBlueprintOptimizationStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/getBlueprintOptimizationStatus/{invocationArn}"),
            [new TemplateParam("invocationArn", request.InvocationArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetBlueprintOptimizationStatusResponse>(),
            GetBlueprintOptimizationStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Automation Library Entity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataAutomationLibraryEntityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataAutomationLibraryEntityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an existing entity based on entity type from the library
    /// </remarks>
    public Task<GetDataAutomationLibraryEntityResponse> GetDataAutomationLibraryEntity(GetDataAutomationLibraryEntityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi(
                "/data-automation-libraries/{libraryArn}/entityType/{entityType}/entities/{entityId}"),
            [
                new TemplateParam("libraryArn", request.LibraryArn),
                new TemplateParam("entityType", request.EntityType),
                new TemplateParam("entityId", request.EntityId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataAutomationLibraryEntityResponse>(),
            GetDataAutomationLibraryEntityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Automation Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataAutomationStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// API used to get data automation status.
    /// </remarks>
    public Task GetDataAutomationStatus(GetDataAutomationStatusOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.SecondaryAmazonBedrockOperationsApi("/#GetDataAutomationStatus"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            GetDataAutomationStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Document Content
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDocumentContentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDocumentContentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the content of an ingested document from a knowledge base, or of an image embedded in the document. Returns a pre-signed URL for downloading the content. Use this operation to display the source of a Retrieve result.
    /// </remarks>
    public Task<GetDocumentContentResponse> GetDocumentContent(GetDocumentContentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary(
                "/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}/documents/{documentId}/content"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
                new TemplateParam("documentId", request.DocumentId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetDocumentContentResponse>(),
            GetDocumentContentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Execution Flow Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetExecutionFlowSnapshotResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetExecutionFlowSnapshotError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the flow definition snapshot used for a flow execution. The snapshot represents the flow metadata and definition as it existed at the time the execution was started. Note that even if the flow is edited after an execution starts, the snapshot connected to the execution remains unchanged. Flow executions is in preview release for Amazon Bedrock and is subject to change.
    /// </remarks>
    public Task<GetExecutionFlowSnapshotResponse> GetExecutionFlowSnapshot(GetExecutionFlowSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary(
                "/flows/{flowIdentifier}/aliases/{flowAliasIdentifier}/executions/{executionIdentifier}/flowsnapshot"),
            [
                new TemplateParam("flowIdentifier", request.FlowIdentifier),
                new TemplateParam("flowAliasIdentifier", request.FlowAliasIdentifier),
                new TemplateParam("executionIdentifier", request.ExecutionIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetExecutionFlowSnapshotResponse>(),
            GetExecutionFlowSnapshotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Foundation Model Availability
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFoundationModelAvailabilityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFoundationModelAvailabilityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get information about the Foundation model availability.
    /// </remarks>
    public Task<GetFoundationModelAvailabilityResponse> GetFoundationModelAvailability(GetFoundationModelAvailabilityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/foundation-model-availability/{modelId}"),
            [new TemplateParam("modelId", request.ModelId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFoundationModelAvailabilityResponse>(),
            GetFoundationModelAvailabilityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Ingested Document Acl
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIngestedDocumentAclResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIngestedDocumentAclError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the ingested access control list (ACL) for a specific document in a knowledge base. Use this operation to inspect the allow and deny lists that were ingested for a document to troubleshoot access control issues. To use this operation, you must have the bedrock:GetIngestedDocumentAcl permission.
    /// </remarks>
    public Task<GetIngestedDocumentAclResponse> GetIngestedDocumentAcl(GetIngestedDocumentAclRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/knowledgebases/{knowledgeBaseId}/datasources/{dataSourceId}/get-ingested-document-acl"),
            [
                new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId),
                new TemplateParam("dataSourceId", request.DataSourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetIngestedDocumentAclResponse>(),
            GetIngestedDocumentAclError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Memory
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMemoryOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMemoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve an existing Amazon Bedrock AgentCore Memory resource.
    /// </remarks>
    public Task<GetMemoryOutput> GetMemory(GetMemoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/memories/{memoryId}/details"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [new Param("view", request.View)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMemoryOutput>(),
            GetMemoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Memory Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMemoryRecordOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMemoryRecord2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a specific memory record from an AgentCore Memory resource. To use this operation, you must have the bedrock-agentcore:GetMemoryRecord permission.
    /// </remarks>
    public Task<GetMemoryRecordOutput> GetMemoryRecord2(GetMemoryRecord2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/memoryRecord/{memoryRecordId}"),
            [
                new TemplateParam("memoryId", request.MemoryId),
                new TemplateParam("memoryRecordId", request.MemoryRecordId),
            ],
            [new Param("namespace", request.Namespace)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMemoryRecordOutput>(),
            GetMemoryRecord2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Model Invocation Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetModelInvocationJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetModelInvocationJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets details about a batch inference job. For more information, see Monitor batch inference jobs
    /// </remarks>
    public Task<GetModelInvocationJobResponse> GetModelInvocationJob(GetModelInvocationJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/model-invocation-job/{jobIdentifier}"),
            [new TemplateParam("jobIdentifier", request.JobIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetModelInvocationJobResponse>(),
            GetModelInvocationJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Policy Engine Summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPolicyEngineSummaryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolicyEngineSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a metadata-only summary of a specific policy engine without decrypting customer content. This lightweight read operation returns resource identifiers, status, timestamps, and the encryption key ARN, but does not include the description or status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.
    /// </remarks>
    public Task<GetPolicyEngineSummaryResponse> GetPolicyEngineSummary(GetPolicyEngineSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/policy-engine-summaries/{policyEngineId}"),
            [new TemplateParam("policyEngineId", request.PolicyEngineId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyEngineSummaryResponse>(),
            GetPolicyEngineSummaryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Policy Generation Summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPolicyGenerationSummaryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolicyGenerationSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a metadata-only summary of a specific policy generation request without decrypting customer content. This lightweight read operation returns resource identifiers, status, timestamps, and findings, but does not include status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.
    /// </remarks>
    public Task<GetPolicyGenerationSummaryResponse> GetPolicyGenerationSummary(GetPolicyGenerationSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/policy-engines/{policyEngineId}/policy-generation-summaries/{policyGenerationId}"),
            [
                new TemplateParam("policyGenerationId", request.PolicyGenerationId),
                new TemplateParam("policyEngineId", request.PolicyEngineId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyGenerationSummaryResponse>(),
            GetPolicyGenerationSummaryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Policy Summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPolicySummaryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolicySummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a metadata-only summary of a specific policy without decrypting customer content. This lightweight read operation returns resource identifiers, status, and timestamps, but does not include the policy definition, description, or status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.
    /// </remarks>
    public Task<GetPolicySummaryResponse> GetPolicySummary(GetPolicySummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/policy-engines/{policyEngineId}/policy-summaries/{policyId}"),
            [
                new TemplateParam("policyEngineId", request.PolicyEngineId),
                new TemplateParam("policyId", request.PolicyId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicySummaryResponse>(),
            GetPolicySummaryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Use Case For Model Access
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetUseCaseForModelAccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetUseCaseForModelAccessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get usecase for model access.
    /// </remarks>
    public Task<GetUseCaseForModelAccessResponse> GetUseCaseForModelAccess(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/use-case-for-model-access"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetUseCaseForModelAccessResponse>(),
            GetUseCaseForModelAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ingest Data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IngestDataOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="IngestDataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submits content directly for ingestion to generate long-term memory records in a AgentCore Memory resource. To use this operation, you must have the bedrock-agentcore:IngestData permission.
    /// </remarks>
    public Task<IngestDataOutput> IngestData(IngestDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/ingest"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IngestDataOutput>(),
            IngestDataError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeAgentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Amazon Bedrock Agents (now Amazon Bedrock Agents Classic) is no longer open to new customers. For capabilities similar to Bedrock Agents Classic, explore Amazon Bedrock AgentCore. Existing customers can continue to use the service as normal. For more information, see Amazon Bedrock Agents Classic availability change. Sends a prompt for the agent to process and respond to. Note the following fields for the request: To continue the same conversation with an agent, use the same sessionId value in the request. To activate trace enablement, turn enableTrace to true. Trace enablement helps you follow the agent's reasoning process that led it to the information it processed, the actions it took, and the final result it yielded. For more information, see Trace enablement. End a conversation by setting endSession to true. In the sessionState object, you can include attributes for the session or prompt or, if you configured an action group to return control, results from invocation of the action group. The response contains both chunk and trace attributes. The final response is returned in the bytes field of the chunk object. The InvokeAgent returns one chunk for the entire interaction. The
    /// </remarks>
    public Task<InvokeAgentResponse> InvokeAgent(InvokeAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/agents/{agentId}/agentAliases/{agentAliasId}/sessions/{sessionId}/text"),
            [
                new TemplateParam("agentId", request.AgentId),
                new TemplateParam("agentAliasId", request.AgentAliasId),
                new TemplateParam("sessionId", request.SessionId),
            ],
            [],
            [
                new HeaderParam("x-amz-source-arn", request.XAmzSourceArn),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeAgentResponse>(),
            InvokeAgentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Agent Runtime Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeAgentRuntimeCommandResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeAgentRuntimeCommandError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Executes a command in a runtime session container and streams the output back to the caller. This operation allows you to run shell commands within the agent runtime environment and receive real-time streaming responses including standard output and standard error. To invoke a command, you must specify the agent runtime ARN and a runtime session ID. The command execution supports streaming responses, allowing you to receive output as it becomes available through contentStart, contentDelta, and contentStop events. To use this operation, you must have the bedrock-agentcore:InvokeAgentRuntimeCommand permission.
    /// </remarks>
    public Task<InvokeAgentRuntimeCommandResponse> InvokeAgentRuntimeCommand(InvokeAgentRuntimeCommandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/runtimes/{agentRuntimeArn}/commands"),
            [new TemplateParam("agentRuntimeArn", request.AgentRuntimeArn)],
            [new Param("qualifier", request.Qualifier), new Param("accountId", request.AccountId)],
            [
                new HeaderParam("Accept", request.Accept),
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Runtime-Session-Id",
                    request.XAmznBedrockAgentCoreRuntimeSessionId),
                new HeaderParam("X-Amzn-Trace-Id", request.XAmznTraceId),
                new HeaderParam("traceparent", request.Traceparent),
                new HeaderParam("tracestate", request.Tracestate),
                new HeaderParam("baggage", request.Baggage),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeAgentRuntimeCommandResponse>(),
            InvokeAgentRuntimeCommandError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Blueprint Optimization Async
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeBlueprintOptimizationAsyncResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeBlueprintOptimizationAsyncError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Invoke an async job to perform Blueprint Optimization
    /// </remarks>
    public Task<InvokeBlueprintOptimizationAsyncResponse> InvokeBlueprintOptimizationAsync(InvokeBlueprintOptimizationAsyncOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/invokeBlueprintOptimizationAsync"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeBlueprintOptimizationAsyncResponse>(),
            InvokeBlueprintOptimizationAsyncError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Code Interpreter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeCodeInterpreterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeCodeInterpreterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Executes code within an active code interpreter session in Amazon Bedrock AgentCore. This operation processes the provided code, runs it in a secure environment, and returns the execution results including output, errors, and generated visualizations. To execute code, you must specify the code interpreter identifier, session ID, and the code to run in the arguments parameter. The operation returns a stream containing the execution results, which can include text output, error messages, and data visualizations. This operation is subject to request rate limiting based on your account's service quotas. The following operations are related to InvokeCodeInterpreter: StartCodeInterpreterSession GetCodeInterpreterSession
    /// </remarks>
    public Task<InvokeCodeInterpreterResponse> InvokeCodeInterpreter(InvokeCodeInterpreterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/code-interpreters/{codeInterpreterIdentifier}/tools/invoke"),
            [new TemplateParam("codeInterpreterIdentifier", request.CodeInterpreterIdentifier)],
            [],
            [
                new HeaderParam("x-amzn-code-interpreter-session-id", request.XAmznCodeInterpreterSessionId),
                new HeaderParam("X-Amzn-Trace-Id", request.XAmznTraceId),
                new HeaderParam("traceparent", request.Traceparent),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeCodeInterpreterResponse>(),
            InvokeCodeInterpreterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Data Automation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeDataAutomationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sync API: Invoke data automation.
    /// </remarks>
    public Task InvokeDataAutomation(InvokeDataAutomationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.SecondaryAmazonBedrockOperationsApi("/#InvokeDataAutomation"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            InvokeDataAutomationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Data Automation Async
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeDataAutomationAsyncError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Async API: Invoke data automation.
    /// </remarks>
    public Task InvokeDataAutomationAsync(InvokeDataAutomationAsyncOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.SecondaryAmazonBedrockOperationsApi("/#InvokeDataAutomationAsync"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            InvokeDataAutomationAsyncError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Guardrail Checks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeGuardrailChecksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeGuardrailChecksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Evaluates messages against inline guardrail checks. You specify the check configurations directly in the request, and Amazon Bedrock returns per-check results with severity or confidence scores.
    /// </remarks>
    public Task<InvokeGuardrailChecksResponse> InvokeGuardrailChecks(InvokeGuardrailChecksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAsyncInvokeApi("/guardrail-checks/invoke"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeGuardrailChecksResponse>(),
            InvokeGuardrailChecksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Model With Bidirectional Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeModelWithBidirectionalStreamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeModelWithBidirectionalStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Invoke the specified Amazon Bedrock model to run inference using the bidirectional stream. The response is returned in a stream that remains open for 8 minutes. A single session can contain multiple prompts and responses from the model. The prompts to the model are provided as audio files and the model's responses are spoken back to the user and transcribed. It is possible for users to interrupt the model's response with a new prompt, which will halt the response speech. The model will retain contextual awareness of the conversation while pivoting to respond to the new prompt.
    /// </remarks>
    public Task<InvokeModelWithBidirectionalStreamResponse> InvokeModelWithBidirectionalStream(InvokeModelWithBidirectionalStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAsyncInvokeApi("/model/{modelId}/invoke-with-bidirectional-stream"),
            [new TemplateParam("modelId", request.ModelId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeModelWithBidirectionalStreamResponse>(),
            InvokeModelWithBidirectionalStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invoke Web Search
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InvokeWebSearchOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InvokeWebSearchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches the web and returns a ranked list of results. Each result includes a text extract from the page. You can filter the results by domain and by publication date. To use this operation, you must have the bedrock-agentcore:InvokeWebSearch permission on the resource arn:${Partition}:bedrock-agentcore:${Region}:aws:tool/web-search.v1.
    /// </remarks>
    public Task<InvokeWebSearchOutput> InvokeWebSearch(InvokeWebSearchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/web-search/{webSearchId}/invoke"),
            [new TemplateParam("webSearchId", request.WebSearchId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InvokeWebSearchOutput>(),
            InvokeWebSearchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Actors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListActorsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListActorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all actors in an AgentCore Memory resource. We recommend using pagination to ensure that the operation returns quickly and successfully. To use this operation, you must have the bedrock-agentcore:ListActors permission.
    /// </remarks>
    public Task<ListActorsOutput> ListActors(ListActorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/actors"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListActorsOutput>(),
            ListActorsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Runtime Versions By Capacity Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAgentRuntimeVersionsByCapacityProviderOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAgentRuntimeVersionsByCapacityProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the agent runtime versions that are associated with a capacity provider. Use this operation to identify the runtimes you must disassociate before you can delete the capacity provider. Results are paginated; use the nextToken parameter to retrieve additional results.
    /// </remarks>
    public Task<ListAgentRuntimeVersionsByCapacityProviderOutput> ListAgentRuntimeVersionsByCapacityProvider(ListAgentRuntimeVersionsByCapacityProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/capacity-providers/{capacityProviderId}/runtime-versions"),
            [new TemplateParam("capacityProviderId", request.CapacityProviderId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListAgentRuntimeVersionsByCapacityProviderOutput>(),
            ListAgentRuntimeVersionsByCapacityProviderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Automated Reasoning Policy Test Results
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAutomatedReasoningPolicyTestResultsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAutomatedReasoningPolicyTestResultsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists test results for an Automated Reasoning policy, showing how the policy performed against various test scenarios and validation checks.
    /// </remarks>
    public Task<ListAutomatedReasoningPolicyTestResultsResponse> ListAutomatedReasoningPolicyTestResults(ListAutomatedReasoningPolicyTestResultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows/{buildWorkflowId}/test-results"),
            [
                new TemplateParam("policyArn", request.PolicyArn),
                new TemplateParam("buildWorkflowId", request.BuildWorkflowId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAutomatedReasoningPolicyTestResultsResponse>(),
            ListAutomatedReasoningPolicyTestResultsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Automation Library Entities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataAutomationLibraryEntitiesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataAutomationLibraryEntitiesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all stored entities in the library
    /// </remarks>
    public Task<ListDataAutomationLibraryEntitiesResponse> ListDataAutomationLibraryEntities(ListDataAutomationLibraryEntitiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi(
                "/data-automation-libraries/{libraryArn}/entityType/{entityType}/entities/"),
            [new TemplateParam("libraryArn", request.LibraryArn), new TemplateParam("entityType", request.EntityType)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDataAutomationLibraryEntitiesResponse>(),
            ListDataAutomationLibraryEntitiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Foundation Model Agreement Offers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFoundationModelAgreementOffersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFoundationModelAgreementOffersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the offers associated with the specified model.
    /// </remarks>
    public Task<ListFoundationModelAgreementOffersResponse> ListFoundationModelAgreementOffers(ListFoundationModelAgreementOffersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/list-foundation-model-agreement-offers/{modelId}"),
            [new TemplateParam("modelId", request.ModelId)],
            [new Param("offerType", request.OfferType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFoundationModelAgreementOffersResponse>(),
            ListFoundationModelAgreementOffersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Memory Extraction Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMemoryExtractionJobsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMemoryExtractionJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all long-term memory extraction jobs that are eligible to be started with optional filtering. To use this operation, you must have the bedrock-agentcore:ListMemoryExtractionJobs permission.
    /// </remarks>
    public Task<ListMemoryExtractionJobsOutput> ListMemoryExtractionJobs(ListMemoryExtractionJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/extractionJobs"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListMemoryExtractionJobsOutput>(),
            ListMemoryExtractionJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Model Invocation Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListModelInvocationJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListModelInvocationJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all batch inference jobs in the account. For more information, see View details about a batch inference job.
    /// </remarks>
    public Task<ListModelInvocationJobsResponse> ListModelInvocationJobs(ListModelInvocationJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/model-invocation-jobs"),
            [],
            [
                new Param("submitTimeAfter", request.SubmitTimeAfter?.ToIso8601()),
                new Param("submitTimeBefore", request.SubmitTimeBefore?.ToIso8601()),
                new Param("statusEquals", request.StatusEquals),
                new Param("nameContains", request.NameContains),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("sortBy", request.SortBy),
                new Param("sortOrder", request.SortOrder),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListModelInvocationJobsResponse>(),
            ListModelInvocationJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Payment Connectors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPaymentConnectorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPaymentConnectorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all payment connectors for a specified payment manager.
    /// </remarks>
    public Task<ListPaymentConnectorsResponse> ListPaymentConnectors(ListPaymentConnectorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/payments/managers/{paymentManagerId}/connectors-list"),
            [new TemplateParam("paymentManagerId", request.PaymentManagerId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListPaymentConnectorsResponse>(),
            ListPaymentConnectorsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policy Engine Summaries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPolicyEngineSummariesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPolicyEngineSummariesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of metadata-only policy engine summaries without decrypting customer content. This lightweight read operation returns resource identifiers, status, and timestamps for each policy engine, but does not include descriptions or status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.
    /// </remarks>
    public Task<ListPolicyEngineSummariesResponse> ListPolicyEngineSummaries(ListPolicyEngineSummariesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/policy-engine-summaries"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPolicyEngineSummariesResponse>(),
            ListPolicyEngineSummariesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policy Generation Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPolicyGenerationAssetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPolicyGenerationAssetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of generated policy assets from a policy generation request within the AgentCore Policy system. This operation returns the actual Dogwood policies and related artifacts produced by the AI-powered policy generation process, allowing users to review and select from multiple generated policy options.
    /// </remarks>
    public Task<ListPolicyGenerationAssetsResponse> ListPolicyGenerationAssets(ListPolicyGenerationAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/policy-engines/{policyEngineId}/policy-generations/{policyGenerationId}/assets"),
            [
                new TemplateParam("policyGenerationId", request.PolicyGenerationId),
                new TemplateParam("policyEngineId", request.PolicyEngineId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPolicyGenerationAssetsResponse>(),
            ListPolicyGenerationAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policy Generation Summaries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPolicyGenerationSummariesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPolicyGenerationSummariesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of metadata-only policy generation summaries within a policy engine without decrypting customer content. This lightweight read operation returns resource identifiers, status, timestamps, and findings for each policy generation, but does not include status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.
    /// </remarks>
    public Task<ListPolicyGenerationSummariesResponse> ListPolicyGenerationSummaries(ListPolicyGenerationSummariesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/policy-engines/{policyEngineId}/policy-generation-summaries"),
            [new TemplateParam("policyEngineId", request.PolicyEngineId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPolicyGenerationSummariesResponse>(),
            ListPolicyGenerationSummariesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Policy Summaries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPolicySummariesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPolicySummariesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a paginated list of metadata-only policy summaries within a policy engine without decrypting customer content. This lightweight read operation returns resource identifiers, status, and timestamps for each policy, but does not include policy definitions, descriptions, or status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.
    /// </remarks>
    public Task<ListPolicySummariesResponse> ListPolicySummaries(ListPolicySummariesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/policy-engines/{policyEngineId}/policy-summaries"),
            [new TemplateParam("policyEngineId", request.PolicyEngineId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("targetResourceScope", request.TargetResourceScope),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPolicySummariesResponse>(),
            ListPolicySummariesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Tags For Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTagsForResourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTagsForResourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the tags associated with the specified resource. For more information, see Tagging resources in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<ListTagsForResourceResponse> ListTagsForResource(ListTagsForResourceOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/listTagsForResource"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListTagsForResourceResponse>(),
            ListTagsForResourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Tags For Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BedrockAgentListTagsForResourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTagsForResourceAmazonBedrockOperationsApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all the tags for the resource you specify.
    /// </remarks>
    public Task<BedrockAgentListTagsForResourceResponse> ListTagsForResourceAmazonBedrockOperationsApi(ListTagsForResourceAmazonBedrockOperationsApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/tags/{resourceArn}"),
            [new TemplateParam("resourceArn", request.ResourceArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BedrockAgentListTagsForResourceResponse>(),
            ListTagsForResourceAmazonBedrockOperationsApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Tags For Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTagsForResourceAmazonBedrockOperationsApiPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List tags for an Amazon Bedrock Data Automation resource
    /// </remarks>
    public Task ListTagsForResourceAmazonBedrockOperationsApiPost(ListTagsForResourceAmazonBedrockOperationsApiPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.SecondaryAmazonBedrockOperationsApi("/#ListTagsForResource"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            ListTagsForResourceAmazonBedrockOperationsApiPostError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Optimize Prompt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="OptimizePromptResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OptimizePromptError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Optimizes a prompt for the task that you specify. For more information, see Optimize a prompt in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<OptimizePromptResponse> OptimizePrompt(OptimizePromptOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/optimize-prompt"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<OptimizePromptResponse>(),
            OptimizePromptError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Account Data Retention
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutAccountDataRetentionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutAccountDataRetentionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the account-wide data retention mode for Amazon Bedrock.
    /// </remarks>
    public Task<PutAccountDataRetentionResponse> PutAccountDataRetention(PutAccountDataRetentionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/data-retention"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutAccountDataRetentionResponse>(),
            PutAccountDataRetentionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Use Case For Model Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutUseCaseForModelAccessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Put usecase for model access.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> PutUseCaseForModelAccess(PutUseCaseForModelAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/use-case-for-model-access"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            PutUseCaseForModelAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Marketplace Model Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterMarketplaceModelEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterMarketplaceModelEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Registers an existing Amazon SageMaker endpoint with Amazon Bedrock Marketplace, allowing it to be used with Amazon Bedrock APIs.
    /// </remarks>
    public Task<RegisterMarketplaceModelEndpointResponse> RegisterMarketplaceModelEndpoint(RegisterMarketplaceModelEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/marketplace-model/endpoints/{endpointIdentifier}/registration"),
            [new TemplateParam("endpointIdentifier", request.EndpointIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterMarketplaceModelEndpointResponse>(),
            RegisterMarketplaceModelEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rerank
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RerankResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RerankError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Reranks the relevance of sources based on queries. For more information, see Improve the relevance of query responses with a reranker model.
    /// </remarks>
    public Task<RerankResponse> Rerank(RerankOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/rerank"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RerankResponse>(),
            RerankError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RetrieveResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Queries a knowledge base and retrieves information from it.
    /// </remarks>
    public Task<RetrieveResponse> Retrieve(RetrieveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/knowledgebases/{knowledgeBaseId}/retrieve"),
            [new TemplateParam("knowledgeBaseId", request.KnowledgeBaseId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RetrieveResponse>(),
            RetrieveError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve And Generate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RetrieveAndGenerateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveAndGenerateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Queries a knowledge base and generates responses based on the retrieved results and using the specified foundation model or inference profile. The response only cites sources that are relevant to the query. This API cannot be used with managed knowledge bases. Use AgenticRetrieveStream or Retrieve with managed knowledge bases.
    /// </remarks>
    public Task<RetrieveAndGenerateResponse> RetrieveAndGenerate(RetrieveAndGenerateOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/retrieveAndGenerate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RetrieveAndGenerateResponse>(),
            RetrieveAndGenerateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve And Generate Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RetrieveAndGenerateStreamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveAndGenerateStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Queries a knowledge base and generates responses based on the retrieved results, with output in streaming format. This API cannot be used with managed knowledge bases. Use AgenticRetrieveStream or Retrieve with managed knowledge bases. The CLI doesn't support streaming operations in Amazon Bedrock, including InvokeModelWithResponseStream. This operation requires permission for the bedrock:RetrieveAndGenerate action.
    /// </remarks>
    public Task<RetrieveAndGenerateStreamResponse> RetrieveAndGenerateStream(RetrieveAndGenerateStreamOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary("/retrieveAndGenerateStream"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RetrieveAndGenerateStreamResponse>(),
            RetrieveAndGenerateStreamError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve Memory Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RetrieveMemoryRecordsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveMemoryRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for and retrieves memory records from an AgentCore Memory resource based on specified search criteria. We recommend using pagination to ensure that the operation returns quickly and successfully. To use this operation, you must have the bedrock-agentcore:RetrieveMemoryRecords permission.
    /// </remarks>
    public Task<RetrieveMemoryRecordsOutput> RetrieveMemoryRecords(RetrieveMemoryRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/retrieve"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RetrieveMemoryRecordsOutput>(),
            RetrieveMemoryRecordsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate Payment Connector Credentials
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RotatePaymentConnectorCredentialsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RotatePaymentConnectorCredentialsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Replaces the service-managed credentials of a payment connector with newly issued credentials. Use this operation only for payment connectors with a provisionMode of QUICK_CREATE. For payment connectors with a provisionMode of MANUAL, call UpdatePaymentCredentialProvider instead after rotating credentials with the payment provider directly. The rotation finishes before the response is returned, and only one rotation runs at a time for a given payment connector. When it succeeds, the new credential is in effect and the payment connector stays in the READY state. When it fails, an error is returned, the payment connector and its existing credential are left unchanged, and you can retry the request. Rotation replaces the credential on the connector's credential provider, so every payment connector that uses that provider is affected. Replace any copy of the previous credential that you use outside AgentCore.
    /// </remarks>
    public Task<RotatePaymentConnectorCredentialsResponse> RotatePaymentConnectorCredentials(RotatePaymentConnectorCredentialsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/payments/managers/{paymentManagerId}/connectors/{paymentConnectorId}/rotate-credentials"),
            [
                new TemplateParam("paymentManagerId", request.PaymentManagerId),
                new TemplateParam("paymentConnectorId", request.PaymentConnectorId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RotatePaymentConnectorCredentialsResponse>(),
            RotatePaymentConnectorCredentialsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Save Browser Session Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SaveBrowserSessionProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SaveBrowserSessionProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Saves the current state of a browser session as a reusable profile in Amazon Bedrock AgentCore. A browser profile captures persistent browser data such as cookies and local storage from an active session, enabling you to reuse this data in future browser sessions. To save a browser session profile, you must specify the profile identifier, browser identifier, and session ID. The session must be active when saving the profile. Once saved, the profile can be used with the StartBrowserSession operation to initialize new sessions with the stored browser state. Browser profiles are useful for scenarios that require persistent authentication, maintaining user preferences across sessions, or continuing tasks that depend on previously stored browser data. The following operations are related to SaveBrowserSessionProfile: StartBrowserSession GetBrowserSession
    /// </remarks>
    public Task<SaveBrowserSessionProfileResponse> SaveBrowserSessionProfile(SaveBrowserSessionProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/browser-profiles/{profileIdentifier}/save"),
            [new TemplateParam("profileIdentifier", request.ProfileIdentifier)],
            [],
            [
                new HeaderParam("X-Amzn-Trace-Id", request.XAmznTraceId),
                new HeaderParam("traceparent", request.Traceparent),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SaveBrowserSessionProfileResponse>(),
            SaveBrowserSessionProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Registry Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchRegistryRecordsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchRegistryRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Searches for registry records using semantic, lexical, or hybrid queries. Returns metadata for matching records ordered by relevance within the specified registry.
    /// </remarks>
    public Task<SearchRegistryRecordsResponse> SearchRegistryRecords(SearchRegistryRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/registry-records/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchRegistryRecordsResponse>(),
            SearchRegistryRecordsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Automated Reasoning Policy Build Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartAutomatedReasoningPolicyBuildWorkflowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartAutomatedReasoningPolicyBuildWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a new build workflow for an Automated Reasoning policy. This initiates the process of analyzing source documents and generating policy rules, variables, and types.
    /// </remarks>
    public Task<StartAutomatedReasoningPolicyBuildWorkflowResponse> StartAutomatedReasoningPolicyBuildWorkflow(StartAutomatedReasoningPolicyBuildWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows/{buildWorkflowType}/start"),
            [
                new TemplateParam("policyArn", request.PolicyArn),
                new TemplateParam("buildWorkflowType", request.BuildWorkflowType),
            ],
            [],
            [
                new HeaderParam("x-amz-client-token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartAutomatedReasoningPolicyBuildWorkflowResponse>(),
            StartAutomatedReasoningPolicyBuildWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Automated Reasoning Policy Test Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartAutomatedReasoningPolicyTestWorkflowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartAutomatedReasoningPolicyTestWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Initiates a test workflow to validate Automated Reasoning policy tests. The workflow executes the specified tests against the policy and generates validation results.
    /// </remarks>
    public Task<StartAutomatedReasoningPolicyTestWorkflowResponse> StartAutomatedReasoningPolicyTestWorkflow(StartAutomatedReasoningPolicyTestWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows/{buildWorkflowId}/test-workflows"),
            [
                new TemplateParam("policyArn", request.PolicyArn),
                new TemplateParam("buildWorkflowId", request.BuildWorkflowId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartAutomatedReasoningPolicyTestWorkflowResponse>(),
            StartAutomatedReasoningPolicyTestWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Memory Extraction Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartMemoryExtractionJobOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartMemoryExtractionJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a memory extraction job that processes events that failed extraction previously in an AgentCore Memory resource and produces structured memory records. When earlier extraction attempts have left events unprocessed, this job will pick up and extract those as well. To use this operation, you must have the bedrock-agentcore:StartMemoryExtractionJob permission.
    /// </remarks>
    public Task<StartMemoryExtractionJobOutput> StartMemoryExtractionJob(StartMemoryExtractionJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memories/{memoryId}/extractionJobs/start"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartMemoryExtractionJobOutput>(),
            StartMemoryExtractionJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Runtime Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopRuntimeSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopRuntimeSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a session that is running in an running AgentCore Runtime agent.
    /// </remarks>
    public Task<StopRuntimeSessionResponse> StopRuntimeSession(StopRuntimeSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/runtimes/{agentRuntimeArn}/stopruntimesession"),
            [new TemplateParam("agentRuntimeArn", request.AgentRuntimeArn)],
            [new Param("qualifier", request.Qualifier)],
            [
                new HeaderParam(
                    "X-Amzn-Bedrock-AgentCore-Runtime-Session-Id",
                    request.XAmznBedrockAgentCoreRuntimeSessionId),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StopRuntimeSessionResponse>(),
            StopRuntimeSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Submit Registry Record For Approval
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SubmitRegistryRecordForApprovalResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SubmitRegistryRecordForApprovalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submits a registry record for approval. This transitions the record from DRAFT status to PENDING_APPROVAL status. If the registry has auto-approval enabled, the record is automatically approved.
    /// </remarks>
    public Task<SubmitRegistryRecordForApprovalResponse> SubmitRegistryRecordForApproval(SubmitRegistryRecordForApprovalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi(
                "/registries/{registryId}/records/{recordId}/submit-for-approval"),
            [new TemplateParam("registryId", request.RegistryId), new TemplateParam("recordId", request.RecordId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<SubmitRegistryRecordForApprovalResponse>(),
            SubmitRegistryRecordForApprovalError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Synchronize Gateway Targets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SynchronizeGatewayTargetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SynchronizeGatewayTargetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Synchronizes the gateway targets by fetching the latest tool definitions from the target endpoints. You cannot synchronize a target that is in a pending authorization state (CREATE_PENDING_AUTH, UPDATE_PENDING_AUTH, or SYNCHRONIZE_PENDING_AUTH). Wait for the authorization to complete or fail before synchronizing. You cannot synchronize a target that has a static tool schema (mcpToolSchema) configured. Remove the static schema through an UpdateGatewayTarget call to enable dynamic tool synchronization.
    /// </remarks>
    public Task<SynchronizeGatewayTargetsResponse> SynchronizeGatewayTargets(SynchronizeGatewayTargetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/gateways/{gatewayIdentifier}/synchronizeTargets"),
            [new TemplateParam("gatewayIdentifier", request.GatewayIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SynchronizeGatewayTargetsResponse>(),
            SynchronizeGatewayTargetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tag Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TagResourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associate tags with a resource. For more information, see Tagging resources in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> TagResource(TagResourceOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/tagResource"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TagResourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tag Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TagResourceAmazonBedrockOperationsApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associate tags with a resource. For more information, see Tagging resources in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> TagResourceAmazonBedrockOperationsApi(TagResourceAmazonBedrockOperationsApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/tags/{resourceArn}"),
            [new TemplateParam("resourceArn", request.ResourceArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TagResourceAmazonBedrockOperationsApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tag Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TagResourceAmazonBedrockOperationsApiVariantDygmknError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Tag an Amazon Bedrock Data Automation resource
    /// </remarks>
    public Task TagResourceAmazonBedrockOperationsApiVariantDygmkn(TagResourceAmazonBedrockOperationsApiVariantDygmknRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.SecondaryAmazonBedrockOperationsApi("/#TagResource"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            TagResourceAmazonBedrockOperationsApiVariantDygmknError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Untag Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UntagResourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove one or more tags from a resource. For more information, see Tagging resources in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UntagResource(UntagResourceOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi("/untagResource"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UntagResourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Untag Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UntagResourceAmazonBedrockOperationsApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove tags from a resource.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UntagResourceAmazonBedrockOperationsApi(UntagResourceAmazonBedrockOperationsApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/tags/{resourceArn}"),
            [new TemplateParam("resourceArn", request.ResourceArn)],
            [new Param("tagKeys", request.TagKeys)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UntagResourceAmazonBedrockOperationsApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Untag Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UntagResourceAmazonBedrockOperationsApiPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Untag an Amazon Bedrock Data Automation resource
    /// </remarks>
    public Task UntagResourceAmazonBedrockOperationsApiPost(UntagResourceAmazonBedrockOperationsApiPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.SecondaryAmazonBedrockOperationsApi("/#UntagResource"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            UntagResourceAmazonBedrockOperationsApiPostError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Automated Reasoning Policy Annotations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAutomatedReasoningPolicyAnnotationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAutomatedReasoningPolicyAnnotationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the annotations for an Automated Reasoning policy build workflow. This allows you to modify extracted rules, variables, and types before finalizing the policy.
    /// </remarks>
    public Task<UpdateAutomatedReasoningPolicyAnnotationsResponse> UpdateAutomatedReasoningPolicyAnnotations(UpdateAutomatedReasoningPolicyAnnotationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi(
                "/automated-reasoning-policies/{policyArn}/build-workflows/{buildWorkflowId}/annotations"),
            [
                new TemplateParam("policyArn", request.PolicyArn),
                new TemplateParam("buildWorkflowId", request.BuildWorkflowId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAutomatedReasoningPolicyAnnotationsResponse>(),
            UpdateAutomatedReasoningPolicyAnnotationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Memory
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateMemoryOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMemoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an Amazon Bedrock AgentCore Memory resource memory.
    /// </remarks>
    public Task<UpdateMemoryOutput> UpdateMemory(UpdateMemoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/memories/{memoryId}/update"),
            [new TemplateParam("memoryId", request.MemoryId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateMemoryOutput>(),
            UpdateMemoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Registry Record Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRegistryRecordStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRegistryRecordStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the status of a registry record. Use this operation to approve, reject, or deprecate a registry record.
    /// </remarks>
    public Task<UpdateRegistryRecordStatusResponse> UpdateRegistryRecordStatus(UpdateRegistryRecordStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/registries/{registryId}/records/{recordId}/status"),
            [new TemplateParam("registryId", request.RegistryId), new TemplateParam("recordId", request.RecordId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRegistryRecordStatusResponse>(),
            UpdateRegistryRecordStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
