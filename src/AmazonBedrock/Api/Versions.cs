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
using AmazonBedrock.Requests.Versions;

namespace AmazonBedrock.Api;

public sealed class Versions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Versions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Automated Reasoning Policy Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAutomatedReasoningPolicyVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAutomatedReasoningPolicyVersion2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new version of an existing Automated Reasoning policy. This allows you to iterate on your policy rules while maintaining previous versions for rollback or comparison purposes.
    /// </remarks>
    public Task<CreateAutomatedReasoningPolicyVersionResponse> CreateAutomatedReasoningPolicyVersion2(CreateAutomatedReasoningPolicyVersion2Request request,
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
            CreateAutomatedReasoningPolicyVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Blueprint Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateBlueprintVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBlueprintVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new version of an existing Amazon Bedrock Data Automation Blueprint
    /// </remarks>
    public Task<CreateBlueprintVersionResponse> CreateBlueprintVersion(CreateBlueprintVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBlueprintsApi("/blueprints/{blueprintArn}/versions/"),
            [new TemplateParam("blueprintArn", request.BlueprintArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateBlueprintVersionResponse>(),
            CreateBlueprintVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Dataset Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDatasetVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDatasetVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Publishes the current DRAFT as a new numbered version. The DRAFT is preserved and remains editable after publishing. Returns immediately with status UPDATING. Poll GetDataset until status transitions to ACTIVE or UPDATE_FAILED.
    /// </remarks>
    public Task<CreateDatasetVersionResponse> CreateDatasetVersion(CreateDatasetVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/datasets/{datasetId}/versions"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDatasetVersionResponse>(),
            CreateDatasetVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Flow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateFlowVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateFlowVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a version of the flow that you can deploy. For more information, see Deploy a flow in Amazon Bedrock in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<CreateFlowVersionResponse> CreateFlowVersion(CreateFlowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/flows/{flowIdentifier}/versions"),
            [new TemplateParam("flowIdentifier", request.FlowIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFlowVersionResponse>(),
            CreateFlowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Prompt Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePromptVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePromptVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a static snapshot of your prompt that can be deployed to production. For more information, see Deploy prompts using Prompt management by creating versions in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<CreatePromptVersionResponse> CreatePromptVersion(CreatePromptVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/prompts/{promptIdentifier}/versions"),
            [new TemplateParam("promptIdentifier", request.PromptIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePromptVersionResponse>(),
            CreatePromptVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Retrieval Instruction Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRetrievalInstructionVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRetrievalInstructionVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an immutable numbered version from the retrieval instruction's current reviewed content. The service creates the version synchronously. The service numbers versions from 1 and assigns them in order, never reusing a number.
    /// </remarks>
    public Task<CreateRetrievalInstructionVersionResponse> CreateRetrievalInstructionVersion(CreateRetrievalInstructionVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/retrievalinstructions/{retrievalInstructionId}/versions"),
            [new TemplateParam("retrievalInstructionId", request.RetrievalInstructionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRetrievalInstructionVersionResponse>(),
            CreateRetrievalInstructionVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Flow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteFlowVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteFlowVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a version of a flow.
    /// </remarks>
    public Task<DeleteFlowVersionResponse> DeleteFlowVersion(DeleteFlowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/flows/{flowIdentifier}/versions/{flowVersion}/"),
            [
                new TemplateParam("flowIdentifier", request.FlowIdentifier),
                new TemplateParam("flowVersion", request.FlowVersion),
            ],
            [new Param("skipResourceInUseCheck", request.SkipResourceInUseCheck)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteFlowVersionResponse>(),
            DeleteFlowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Configuration Bundle Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConfigurationBundleVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConfigurationBundleVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a specific version of a configuration bundle by its version identifier.
    /// </remarks>
    public Task<GetConfigurationBundleVersionResponse> GetConfigurationBundleVersion(GetConfigurationBundleVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/configuration-bundles/{bundleId}/versions/{versionId}"),
            [new TemplateParam("bundleId", request.BundleId), new TemplateParam("versionId", request.VersionId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConfigurationBundleVersionResponse>(),
            GetConfigurationBundleVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Flow Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFlowVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFlowVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a version of a flow. For more information, see Deploy a flow in Amazon Bedrock in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<GetFlowVersionResponse> GetFlowVersion(GetFlowVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/flows/{flowIdentifier}/versions/{flowVersion}/"),
            [
                new TemplateParam("flowIdentifier", request.FlowIdentifier),
                new TemplateParam("flowVersion", request.FlowVersion),
            ],
            [new Param("includedData", request.IncludedData)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFlowVersionResponse>(),
            GetFlowVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Runtime Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAgentRuntimeVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAgentRuntimeVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all versions of a specific Amazon Secure Agent.
    /// </remarks>
    public Task<ListAgentRuntimeVersionsResponse> ListAgentRuntimeVersions(ListAgentRuntimeVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/runtimes/{agentRuntimeId}/versions/"),
            [new TemplateParam("agentRuntimeId", request.AgentRuntimeId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListAgentRuntimeVersionsResponse>(),
            ListAgentRuntimeVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Configuration Bundle Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConfigurationBundleVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConfigurationBundleVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all versions of a configuration bundle, with optional filtering by branch name or creation source.
    /// </remarks>
    public Task<ListConfigurationBundleVersionsResponse> ListConfigurationBundleVersions(ListConfigurationBundleVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/configuration-bundles/{bundleId}/versions"),
            [new TemplateParam("bundleId", request.BundleId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListConfigurationBundleVersionsResponse>(),
            ListConfigurationBundleVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dataset Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDatasetVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDatasetVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all published versions of a dataset, sorted by version number descending (newest first). Does not include the DRAFT working copy.
    /// </remarks>
    public Task<ListDatasetVersionsResponse> ListDatasetVersions(ListDatasetVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/datasets/{datasetId}/versions"),
            [new TemplateParam("datasetId", request.DatasetId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDatasetVersionsResponse>(),
            ListDatasetVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Flow Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFlowVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFlowVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of information about each flow. For more information, see Deploy a flow in Amazon Bedrock in the Amazon Bedrock User Guide.
    /// </remarks>
    public Task<ListFlowVersionsResponse> ListFlowVersions(ListFlowVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/flows/{flowIdentifier}/versions"),
            [new TemplateParam("flowIdentifier", request.FlowIdentifier)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFlowVersionsResponse>(),
            ListFlowVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Harness Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListHarnessVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListHarnessVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation to list the versions of a Harness.
    /// </remarks>
    public Task<ListHarnessVersionsResponse> ListHarnessVersions(ListHarnessVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockBrowserProfilesApi("/harnesses/{harnessId}/versions"),
            [new TemplateParam("harnessId", request.HarnessId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListHarnessVersionsResponse>(),
            ListHarnessVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Retrieval Instruction Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRetrievalInstructionVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRetrievalInstructionVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the numbered versions of a retrieval instruction, newest first. DRAFT is not listed; read it with GetRetrievalInstruction without retrievalInstructionVersion. Results are paginated. Use the nextToken parameter to retrieve additional results.
    /// </remarks>
    public Task<ListRetrievalInstructionVersionsResponse> ListRetrievalInstructionVersions(ListRetrievalInstructionVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonBedrockActiongroupsApi("/retrievalinstructions/{retrievalInstructionId}/versions"),
            [new TemplateParam("retrievalInstructionId", request.RetrievalInstructionId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRetrievalInstructionVersionsResponse>(),
            ListRetrievalInstructionVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
