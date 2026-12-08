<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonBedrock/Api/Operations.cs` · 85 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AgenticRetrieveStream

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AgenticRetrieveStream(AgenticRetrieveStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AgenticRetrieveStreamResponse`
- **Error**: `ApiException<AgenticRetrieveStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AgenticRetrieveStreamOperationRequest` | `src/AmazonBedrock/Requests/Operations/AgenticRetrieveStreamOperationRequest.cs` |
| `AgenticRetrieveStreamRequest` | `src/AmazonBedrock/Models/AgenticRetrieveStreamRequest.cs` |
| `AgenticRetrieveStreamResponse` | `src/AmazonBedrock/Models/AgenticRetrieveStreamResponse.cs` |
| `AgenticRetrieveStreamError` | `src/AmazonBedrock/Errors/AgenticRetrieveStreamError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `DependencyFailedException` | `src/AmazonBedrock/Models/DependencyFailedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |
| `BadGatewayException` | `src/AmazonBedrock/Models/BadGatewayException.cs` |

### ApplyGuardrail

- **Server group**: `DefaultAmazonBedrockAsyncInvokeApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ApplyGuardrail(ApplyGuardrailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GuardrailIdentifier`, `GuardrailVersion`
- **Returns**: `ApplyGuardrailResponse`
- **Error**: `ApiException<ApplyGuardrailError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApplyGuardrailRequest` | `src/AmazonBedrock/Requests/Operations/ApplyGuardrailRequest.cs` |
| `GuardrailVersionApplyRequest` | `src/AmazonBedrock/Models/GuardrailVersionApplyRequest.cs` |
| `ApplyGuardrailResponse` | `src/AmazonBedrock/Models/ApplyGuardrailResponse.cs` |
| `ApplyGuardrailError` | `src/AmazonBedrock/Errors/ApplyGuardrailError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonBedrock/Models/ServiceUnavailableException.cs` |

### CancelAutomatedReasoningPolicyBuildWorkflow

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CancelAutomatedReasoningPolicyBuildWorkflow(CancelAutomatedReasoningPolicyBuildWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `BuildWorkflowId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CancelAutomatedReasoningPolicyBuildWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelAutomatedReasoningPolicyBuildWorkflowRequest` | `src/AmazonBedrock/Requests/Operations/CancelAutomatedReasoningPolicyBuildWorkflowRequest.cs` |
| `CancelAutomatedReasoningPolicyBuildWorkflowError` | `src/AmazonBedrock/Errors/CancelAutomatedReasoningPolicyBuildWorkflowError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CheckIngestedDocumentAcl

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CheckIngestedDocumentAcl(CheckIngestedDocumentAclRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`, `DataSourceId`
- **Returns**: `CheckIngestedDocumentAclResponse`
- **Error**: `ApiException<CheckIngestedDocumentAclError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CheckIngestedDocumentAclRequest` | `src/AmazonBedrock/Requests/Operations/CheckIngestedDocumentAclRequest.cs` |
| `KnowledgebasesDatasourcesCheckIngestedDocumentAclRequest` | `src/AmazonBedrock/Models/KnowledgebasesDatasourcesCheckIngestedDocumentAclRequest.cs` |
| `CheckIngestedDocumentAclResponse` | `src/AmazonBedrock/Models/CheckIngestedDocumentAclResponse.cs` |
| `CheckIngestedDocumentAclError` | `src/AmazonBedrock/Errors/CheckIngestedDocumentAclError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### CopyBlueprintStage

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CopyBlueprintStage(CopyBlueprintStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlueprintArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CopyBlueprintStageError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopyBlueprintStageRequest` | `src/AmazonBedrock/Requests/Operations/CopyBlueprintStageRequest.cs` |
| `BlueprintsCopyStageRequest` | `src/AmazonBedrock/Models/BlueprintsCopyStageRequest.cs` |
| `CopyBlueprintStageError` | `src/AmazonBedrock/Errors/CopyBlueprintStageError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CountTokens

- **Server group**: `DefaultAmazonBedrockAsyncInvokeApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CountTokens(CountTokensRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ModelId`
- **Returns**: `CountTokensResponse`
- **Error**: `ApiException<CountTokensError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CountTokensRequest` | `src/AmazonBedrock/Requests/Operations/CountTokensRequest.cs` |
| `ModelCountTokensRequest` | `src/AmazonBedrock/Models/ModelCountTokensRequest.cs` |
| `CountTokensResponse` | `src/AmazonBedrock/Models/CountTokensResponse.cs` |
| `CountTokensError` | `src/AmazonBedrock/Errors/CountTokensError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonBedrock/Models/ServiceUnavailableException.cs` |

### CreateAutomatedReasoningPolicyVersion

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateAutomatedReasoningPolicyVersion(CreateAutomatedReasoningPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`
- **Returns**: `CreateAutomatedReasoningPolicyVersionResponse`
- **Error**: `ApiException<CreateAutomatedReasoningPolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAutomatedReasoningPolicyVersionRequest` | `src/AmazonBedrock/Requests/Operations/CreateAutomatedReasoningPolicyVersionRequest.cs` |
| `AutomatedReasoningPoliciesVersionsRequest` | `src/AmazonBedrock/Models/AutomatedReasoningPoliciesVersionsRequest.cs` |
| `CreateAutomatedReasoningPolicyVersionResponse` | `src/AmazonBedrock/Models/CreateAutomatedReasoningPolicyVersionResponse.cs` |
| `CreateAutomatedReasoningPolicyVersionError` | `src/AmazonBedrock/Errors/CreateAutomatedReasoningPolicyVersionError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateFoundationModelAgreement

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateFoundationModelAgreement(CreateFoundationModelAgreementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateFoundationModelAgreementResponse`
- **Error**: `ApiException<CreateFoundationModelAgreementError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFoundationModelAgreementOperationRequest` | `src/AmazonBedrock/Requests/Operations/CreateFoundationModelAgreementOperationRequest.cs` |
| `CreateFoundationModelAgreementRequest` | `src/AmazonBedrock/Models/CreateFoundationModelAgreementRequest.cs` |
| `CreateFoundationModelAgreementResponse` | `src/AmazonBedrock/Models/CreateFoundationModelAgreementResponse.cs` |
| `CreateFoundationModelAgreementError` | `src/AmazonBedrock/Errors/CreateFoundationModelAgreementError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateModelInvocationJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateModelInvocationJob(CreateModelInvocationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateModelInvocationJobResponse`
- **Error**: `ApiException<CreateModelInvocationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateModelInvocationJobRequest` | `src/AmazonBedrock/Requests/Operations/CreateModelInvocationJobRequest.cs` |
| `ModelInvocationJobRequest` | `src/AmazonBedrock/Models/ModelInvocationJobRequest.cs` |
| `CreateModelInvocationJobResponse` | `src/AmazonBedrock/Models/CreateModelInvocationJobResponse.cs` |
| `CreateModelInvocationJobError` | `src/AmazonBedrock/Errors/CreateModelInvocationJobError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteFoundationModelAgreement

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFoundationModelAgreement(DeleteFoundationModelAgreementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteFoundationModelAgreementError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFoundationModelAgreementOperationRequest` | `src/AmazonBedrock/Requests/Operations/DeleteFoundationModelAgreementOperationRequest.cs` |
| `DeleteFoundationModelAgreementRequest` | `src/AmazonBedrock/Models/DeleteFoundationModelAgreementRequest.cs` |
| `DeleteFoundationModelAgreementError` | `src/AmazonBedrock/Errors/DeleteFoundationModelAgreementError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteMemory

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMemory(DeleteMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeleteMemoryOutput`
- **Error**: `ApiException<DeleteMemoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetBedrockAgentcoreControlThrottledException([NotNullWhen(true)] out BedrockAgentcoreControlThrottledException? value)` [429] · `TryGetBedrockAgentcoreControlServiceException([NotNullWhen(true)] out BedrockAgentcoreControlServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMemoryRequest` | `src/AmazonBedrock/Requests/Operations/DeleteMemoryRequest.cs` |
| `DeleteMemoryOutput` | `src/AmazonBedrock/Models/DeleteMemoryOutput.cs` |
| `DeleteMemoryError` | `src/AmazonBedrock/Errors/DeleteMemoryError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `BedrockAgentcoreControlThrottledException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlThrottledException.cs` |
| `BedrockAgentcoreControlServiceException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlServiceException.cs` |

### DeregisterMarketplaceModelEndpoint

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterMarketplaceModelEndpoint(DeregisterMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EndpointArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeregisterMarketplaceModelEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterMarketplaceModelEndpointRequest` | `src/AmazonBedrock/Requests/Operations/DeregisterMarketplaceModelEndpointRequest.cs` |
| `DeregisterMarketplaceModelEndpointError` | `src/AmazonBedrock/Errors/DeregisterMarketplaceModelEndpointError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonBedrock/Models/ServiceUnavailableException.cs` |

### ExportAutomatedReasoningPolicyVersion

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ExportAutomatedReasoningPolicyVersion(ExportAutomatedReasoningPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`
- **Returns**: `ExportAutomatedReasoningPolicyVersionResponse`
- **Error**: `ApiException<ExportAutomatedReasoningPolicyVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportAutomatedReasoningPolicyVersionRequest` | `src/AmazonBedrock/Requests/Operations/ExportAutomatedReasoningPolicyVersionRequest.cs` |
| `ExportAutomatedReasoningPolicyVersionResponse` | `src/AmazonBedrock/Models/ExportAutomatedReasoningPolicyVersionResponse.cs` |
| `ExportAutomatedReasoningPolicyVersionError` | `src/AmazonBedrock/Errors/ExportAutomatedReasoningPolicyVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GenerateQuery

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GenerateQuery(GenerateQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GenerateQueryResponse`
- **Error**: `ApiException<GenerateQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GenerateQueryOperationRequest` | `src/AmazonBedrock/Requests/Operations/GenerateQueryOperationRequest.cs` |
| `GenerateQueryRequest` | `src/AmazonBedrock/Models/GenerateQueryRequest.cs` |
| `GenerateQueryResponse` | `src/AmazonBedrock/Models/GenerateQueryResponse.cs` |
| `GenerateQueryError` | `src/AmazonBedrock/Errors/GenerateQueryError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `DependencyFailedException` | `src/AmazonBedrock/Models/DependencyFailedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |
| `BadGatewayException` | `src/AmazonBedrock/Models/BadGatewayException.cs` |

### GetAccountDataRetention

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAccountDataRetention(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetAccountDataRetentionResponse`
- **Error**: `ApiException<GetAccountDataRetentionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountDataRetentionResponse` | `src/AmazonBedrock/Models/GetAccountDataRetentionResponse.cs` |
| `GetAccountDataRetentionError` | `src/AmazonBedrock/Errors/GetAccountDataRetentionError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAutomatedReasoningPolicyAnnotations

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAutomatedReasoningPolicyAnnotations(GetAutomatedReasoningPolicyAnnotationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `BuildWorkflowId`
- **Returns**: `GetAutomatedReasoningPolicyAnnotationsResponse`
- **Error**: `ApiException<GetAutomatedReasoningPolicyAnnotationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutomatedReasoningPolicyAnnotationsRequest` | `src/AmazonBedrock/Requests/Operations/GetAutomatedReasoningPolicyAnnotationsRequest.cs` |
| `GetAutomatedReasoningPolicyAnnotationsResponse` | `src/AmazonBedrock/Models/GetAutomatedReasoningPolicyAnnotationsResponse.cs` |
| `GetAutomatedReasoningPolicyAnnotationsError` | `src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyAnnotationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAutomatedReasoningPolicyBuildWorkflowResultAssets

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAutomatedReasoningPolicyBuildWorkflowResultAssets(GetAutomatedReasoningPolicyBuildWorkflowResultAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `BuildWorkflowId`, `AssetType`
- **Query params (wire ← C#)**: `assetType` ← `AssetType`, `assetId` ← `AssetId`
- **Returns**: `GetAutomatedReasoningPolicyBuildWorkflowResultAssetsResponse`
- **Error**: `ApiException<GetAutomatedReasoningPolicyBuildWorkflowResultAssetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutomatedReasoningPolicyBuildWorkflowResultAssetsRequest` | `src/AmazonBedrock/Requests/Operations/GetAutomatedReasoningPolicyBuildWorkflowResultAssetsRequest.cs` |
| `AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets` | `src/AmazonBedrock/Models/Enums/AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets.cs` |
| `GetAutomatedReasoningPolicyBuildWorkflowResultAssetsResponse` | `src/AmazonBedrock/Models/GetAutomatedReasoningPolicyBuildWorkflowResultAssetsResponse.cs` |
| `GetAutomatedReasoningPolicyBuildWorkflowResultAssetsError` | `src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyBuildWorkflowResultAssetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAutomatedReasoningPolicyNextScenario

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAutomatedReasoningPolicyNextScenario(GetAutomatedReasoningPolicyNextScenarioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `BuildWorkflowId`
- **Returns**: `GetAutomatedReasoningPolicyNextScenarioResponse`
- **Error**: `ApiException<GetAutomatedReasoningPolicyNextScenarioError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutomatedReasoningPolicyNextScenarioRequest` | `src/AmazonBedrock/Requests/Operations/GetAutomatedReasoningPolicyNextScenarioRequest.cs` |
| `GetAutomatedReasoningPolicyNextScenarioResponse` | `src/AmazonBedrock/Models/GetAutomatedReasoningPolicyNextScenarioResponse.cs` |
| `GetAutomatedReasoningPolicyNextScenarioError` | `src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyNextScenarioError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAutomatedReasoningPolicyTestResult

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAutomatedReasoningPolicyTestResult(GetAutomatedReasoningPolicyTestResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `BuildWorkflowId`, `TestCaseId`
- **Returns**: `GetAutomatedReasoningPolicyTestResultResponse`
- **Error**: `ApiException<GetAutomatedReasoningPolicyTestResultError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutomatedReasoningPolicyTestResultRequest` | `src/AmazonBedrock/Requests/Operations/GetAutomatedReasoningPolicyTestResultRequest.cs` |
| `GetAutomatedReasoningPolicyTestResultResponse` | `src/AmazonBedrock/Models/GetAutomatedReasoningPolicyTestResultResponse.cs` |
| `GetAutomatedReasoningPolicyTestResultError` | `src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyTestResultError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetBlueprintOptimizationStatus

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetBlueprintOptimizationStatus(GetBlueprintOptimizationStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InvocationArn`
- **Returns**: `GetBlueprintOptimizationStatusResponse`
- **Error**: `ApiException<GetBlueprintOptimizationStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBlueprintOptimizationStatusRequest` | `src/AmazonBedrock/Requests/Operations/GetBlueprintOptimizationStatusRequest.cs` |
| `GetBlueprintOptimizationStatusResponse` | `src/AmazonBedrock/Models/GetBlueprintOptimizationStatusResponse.cs` |
| `GetBlueprintOptimizationStatusError` | `src/AmazonBedrock/Errors/GetBlueprintOptimizationStatusError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetDataAutomationLibraryEntity

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDataAutomationLibraryEntity(GetDataAutomationLibraryEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LibraryArn`, `EntityType`, `EntityId`
- **Returns**: `GetDataAutomationLibraryEntityResponse`
- **Error**: `ApiException<GetDataAutomationLibraryEntityError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataAutomationLibraryEntityRequest` | `src/AmazonBedrock/Requests/Operations/GetDataAutomationLibraryEntityRequest.cs` |
| `EntityType` | `src/AmazonBedrock/Models/Enums/EntityType.cs` |
| `GetDataAutomationLibraryEntityResponse` | `src/AmazonBedrock/Models/GetDataAutomationLibraryEntityResponse.cs` |
| `GetDataAutomationLibraryEntityError` | `src/AmazonBedrock/Errors/GetDataAutomationLibraryEntityError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetDataAutomationStatus

- **Server group**: `SecondaryAmazonBedrockOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDataAutomationStatus(GetDataAutomationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetDataAutomationStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataAutomationStatusOperationRequest` | `src/AmazonBedrock/Requests/Operations/GetDataAutomationStatusOperationRequest.cs` |
| `XAmzTargetGetDataAutomationStatus` | `src/AmazonBedrock/Models/Enums/XAmzTargetGetDataAutomationStatus.cs` |
| `GetDataAutomationStatusError` | `src/AmazonBedrock/Errors/GetDataAutomationStatusError.cs` |

### GetDocumentContent

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDocumentContent(GetDocumentContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`, `DataSourceId`, `DocumentId`
- **Returns**: `GetDocumentContentResponse`
- **Error**: `ApiException<GetDocumentContentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDocumentContentRequest` | `src/AmazonBedrock/Requests/Operations/GetDocumentContentRequest.cs` |
| `KnowledgebasesDatasourcesDocumentsDocumentIdContentRequest` | `src/AmazonBedrock/Models/KnowledgebasesDatasourcesDocumentsDocumentIdContentRequest.cs` |
| `GetDocumentContentResponse` | `src/AmazonBedrock/Models/GetDocumentContentResponse.cs` |
| `GetDocumentContentError` | `src/AmazonBedrock/Errors/GetDocumentContentError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### GetExecutionFlowSnapshot

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetExecutionFlowSnapshot(GetExecutionFlowSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`, `FlowAliasIdentifier`, `ExecutionIdentifier`
- **Returns**: `GetExecutionFlowSnapshotResponse`
- **Error**: `ApiException<GetExecutionFlowSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetExecutionFlowSnapshotRequest` | `src/AmazonBedrock/Requests/Operations/GetExecutionFlowSnapshotRequest.cs` |
| `GetExecutionFlowSnapshotResponse` | `src/AmazonBedrock/Models/GetExecutionFlowSnapshotResponse.cs` |
| `GetExecutionFlowSnapshotError` | `src/AmazonBedrock/Errors/GetExecutionFlowSnapshotError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### GetFoundationModelAvailability

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetFoundationModelAvailability(GetFoundationModelAvailabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ModelId`
- **Returns**: `GetFoundationModelAvailabilityResponse`
- **Error**: `ApiException<GetFoundationModelAvailabilityError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFoundationModelAvailabilityRequest` | `src/AmazonBedrock/Requests/Operations/GetFoundationModelAvailabilityRequest.cs` |
| `GetFoundationModelAvailabilityResponse` | `src/AmazonBedrock/Models/GetFoundationModelAvailabilityResponse.cs` |
| `GetFoundationModelAvailabilityError` | `src/AmazonBedrock/Errors/GetFoundationModelAvailabilityError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetIngestedDocumentAcl

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetIngestedDocumentAcl(GetIngestedDocumentAclRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`, `DataSourceId`
- **Returns**: `GetIngestedDocumentAclResponse`
- **Error**: `ApiException<GetIngestedDocumentAclError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIngestedDocumentAclRequest` | `src/AmazonBedrock/Requests/Operations/GetIngestedDocumentAclRequest.cs` |
| `KnowledgebasesDatasourcesGetIngestedDocumentAclRequest` | `src/AmazonBedrock/Models/KnowledgebasesDatasourcesGetIngestedDocumentAclRequest.cs` |
| `GetIngestedDocumentAclResponse` | `src/AmazonBedrock/Models/GetIngestedDocumentAclResponse.cs` |
| `GetIngestedDocumentAclError` | `src/AmazonBedrock/Errors/GetIngestedDocumentAclError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

### GetMemory

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMemory(GetMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Query params (wire ← C#)**: `view` ← `View`
- **Returns**: `GetMemoryOutput`
- **Error**: `ApiException<GetMemoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetBedrockAgentcoreControlThrottledException([NotNullWhen(true)] out BedrockAgentcoreControlThrottledException? value)` [429] · `TryGetBedrockAgentcoreControlServiceException([NotNullWhen(true)] out BedrockAgentcoreControlServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMemoryRequest` | `src/AmazonBedrock/Requests/Operations/GetMemoryRequest.cs` |
| `View` | `src/AmazonBedrock/Models/Enums/View.cs` |
| `GetMemoryOutput` | `src/AmazonBedrock/Models/GetMemoryOutput.cs` |
| `GetMemoryError` | `src/AmazonBedrock/Errors/GetMemoryError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `BedrockAgentcoreControlThrottledException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlThrottledException.cs` |
| `BedrockAgentcoreControlServiceException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlServiceException.cs` |

### GetMemoryRecord2

- **Auth**: `options.Sigv4`
- **Signature**: `GetMemoryRecord2(GetMemoryRecord2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`, `MemoryRecordId`
- **Query params (wire ← C#)**: `namespace` ← `Namespace`
- **Returns**: `GetMemoryRecordOutput`
- **Error**: `ApiException<GetMemoryRecord2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMemoryRecord2Request` | `src/AmazonBedrock/Requests/Operations/GetMemoryRecord2Request.cs` |
| `GetMemoryRecordOutput` | `src/AmazonBedrock/Models/GetMemoryRecordOutput.cs` |
| `GetMemoryRecord2Error` | `src/AmazonBedrock/Errors/GetMemoryRecord2Error.cs` |
| `InvalidInputException` | `src/AmazonBedrock/Models/InvalidInputException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### GetModelInvocationJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetModelInvocationJob(GetModelInvocationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobIdentifier`
- **Returns**: `GetModelInvocationJobResponse`
- **Error**: `ApiException<GetModelInvocationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetModelInvocationJobRequest` | `src/AmazonBedrock/Requests/Operations/GetModelInvocationJobRequest.cs` |
| `GetModelInvocationJobResponse` | `src/AmazonBedrock/Models/GetModelInvocationJobResponse.cs` |
| `GetModelInvocationJobError` | `src/AmazonBedrock/Errors/GetModelInvocationJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetPolicyEngineSummary

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicyEngineSummary(GetPolicyEngineSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyEngineId`
- **Returns**: `GetPolicyEngineSummaryResponse`
- **Error**: `ApiException<GetPolicyEngineSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyEngineSummaryRequest` | `src/AmazonBedrock/Requests/Operations/GetPolicyEngineSummaryRequest.cs` |
| `GetPolicyEngineSummaryResponse` | `src/AmazonBedrock/Models/GetPolicyEngineSummaryResponse.cs` |
| `GetPolicyEngineSummaryError` | `src/AmazonBedrock/Errors/GetPolicyEngineSummaryError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetPolicyGenerationSummary

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicyGenerationSummary(GetPolicyGenerationSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyGenerationId`, `PolicyEngineId`
- **Returns**: `GetPolicyGenerationSummaryResponse`
- **Error**: `ApiException<GetPolicyGenerationSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyGenerationSummaryRequest` | `src/AmazonBedrock/Requests/Operations/GetPolicyGenerationSummaryRequest.cs` |
| `GetPolicyGenerationSummaryResponse` | `src/AmazonBedrock/Models/GetPolicyGenerationSummaryResponse.cs` |
| `GetPolicyGenerationSummaryError` | `src/AmazonBedrock/Errors/GetPolicyGenerationSummaryError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetPolicySummary

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicySummary(GetPolicySummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyEngineId`, `PolicyId`
- **Returns**: `GetPolicySummaryResponse`
- **Error**: `ApiException<GetPolicySummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicySummaryRequest` | `src/AmazonBedrock/Requests/Operations/GetPolicySummaryRequest.cs` |
| `GetPolicySummaryResponse` | `src/AmazonBedrock/Models/GetPolicySummaryResponse.cs` |
| `GetPolicySummaryError` | `src/AmazonBedrock/Errors/GetPolicySummaryError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetUseCaseForModelAccess

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUseCaseForModelAccess(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetUseCaseForModelAccessResponse`
- **Error**: `ApiException<GetUseCaseForModelAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUseCaseForModelAccessResponse` | `src/AmazonBedrock/Models/GetUseCaseForModelAccessResponse.cs` |
| `GetUseCaseForModelAccessError` | `src/AmazonBedrock/Errors/GetUseCaseForModelAccessError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### IngestData

- **Auth**: `options.Sigv4`
- **Signature**: `IngestData(IngestDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Returns**: `IngestDataOutput`
- **Error**: `ApiException<IngestDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IngestDataRequest` | `src/AmazonBedrock/Requests/Operations/IngestDataRequest.cs` |
| `MemoriesIngestRequest` | `src/AmazonBedrock/Models/MemoriesIngestRequest.cs` |
| `IngestDataOutput` | `src/AmazonBedrock/Models/IngestDataOutput.cs` |
| `IngestDataError` | `src/AmazonBedrock/Errors/IngestDataError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### InvokeAgent

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `InvokeAgent(InvokeAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentId`, `AgentAliasId`, `SessionId`
- **Returns**: `InvokeAgentResponse`
- **Error**: `ApiException<InvokeAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeAgentRequest` | `src/AmazonBedrock/Requests/Operations/InvokeAgentRequest.cs` |
| `AgentsAgentAliasesSessionsSessionIdTextRequest` | `src/AmazonBedrock/Models/AgentsAgentAliasesSessionsSessionIdTextRequest.cs` |
| `InvokeAgentResponse` | `src/AmazonBedrock/Models/InvokeAgentResponse.cs` |
| `InvokeAgentError` | `src/AmazonBedrock/Errors/InvokeAgentError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `DependencyFailedException` | `src/AmazonBedrock/Models/DependencyFailedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |
| `BadGatewayException` | `src/AmazonBedrock/Models/BadGatewayException.cs` |

### InvokeAgentRuntimeCommand

- **Auth**: `options.Sigv4`
- **Signature**: `InvokeAgentRuntimeCommand(InvokeAgentRuntimeCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentRuntimeArn`
- **Query params (wire ← C#)**: `qualifier` ← `Qualifier`, `accountId` ← `AccountId`
- **Returns**: `InvokeAgentRuntimeCommandResponse`
- **Error**: `ApiException<InvokeAgentRuntimeCommandError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRetryableConflictException([NotNullWhen(true)] out RetryableConflictException? value)` [409] · `TryGetRuntimeClientError([NotNullWhen(true)] out RuntimeClientError? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeAgentRuntimeCommandRequest` | `src/AmazonBedrock/Requests/Operations/InvokeAgentRuntimeCommandRequest.cs` |
| `InvokeAgentRuntimeCommandRequestBody` | `src/AmazonBedrock/Models/InvokeAgentRuntimeCommandRequestBody.cs` |
| `InvokeAgentRuntimeCommandResponse` | `src/AmazonBedrock/Models/InvokeAgentRuntimeCommandResponse.cs` |
| `InvokeAgentRuntimeCommandError` | `src/AmazonBedrock/Errors/InvokeAgentRuntimeCommandError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `RetryableConflictException` | `src/AmazonBedrock/Models/RetryableConflictException.cs` |
| `RuntimeClientError` | `src/AmazonBedrock/Models/RuntimeClientError.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### InvokeBlueprintOptimizationAsync

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `InvokeBlueprintOptimizationAsync(InvokeBlueprintOptimizationAsyncOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `InvokeBlueprintOptimizationAsyncResponse`
- **Error**: `ApiException<InvokeBlueprintOptimizationAsyncError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeBlueprintOptimizationAsyncOperationRequest` | `src/AmazonBedrock/Requests/Operations/InvokeBlueprintOptimizationAsyncOperationRequest.cs` |
| `InvokeBlueprintOptimizationAsyncRequest` | `src/AmazonBedrock/Models/InvokeBlueprintOptimizationAsyncRequest.cs` |
| `InvokeBlueprintOptimizationAsyncResponse` | `src/AmazonBedrock/Models/InvokeBlueprintOptimizationAsyncResponse.cs` |
| `InvokeBlueprintOptimizationAsyncError` | `src/AmazonBedrock/Errors/InvokeBlueprintOptimizationAsyncError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### InvokeCodeInterpreter

- **Auth**: `options.Sigv4`
- **Signature**: `InvokeCodeInterpreter(InvokeCodeInterpreterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CodeInterpreterIdentifier`
- **Returns**: `InvokeCodeInterpreterResponse`
- **Error**: `ApiException<InvokeCodeInterpreterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeCodeInterpreterRequest` | `src/AmazonBedrock/Requests/Operations/InvokeCodeInterpreterRequest.cs` |
| `CodeInterpretersToolsInvokeRequest` | `src/AmazonBedrock/Models/CodeInterpretersToolsInvokeRequest.cs` |
| `InvokeCodeInterpreterResponse` | `src/AmazonBedrock/Models/InvokeCodeInterpreterResponse.cs` |
| `InvokeCodeInterpreterError` | `src/AmazonBedrock/Errors/InvokeCodeInterpreterError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### InvokeDataAutomation

- **Server group**: `SecondaryAmazonBedrockOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `InvokeDataAutomation(InvokeDataAutomationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<InvokeDataAutomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeDataAutomationOperationRequest` | `src/AmazonBedrock/Requests/Operations/InvokeDataAutomationOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonBedrock/Models/Enums/XAmzTarget.cs` |
| `InvokeDataAutomationError` | `src/AmazonBedrock/Errors/InvokeDataAutomationError.cs` |

### InvokeDataAutomationAsync

- **Server group**: `SecondaryAmazonBedrockOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `InvokeDataAutomationAsync(InvokeDataAutomationAsyncOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<InvokeDataAutomationAsyncError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeDataAutomationAsyncOperationRequest` | `src/AmazonBedrock/Requests/Operations/InvokeDataAutomationAsyncOperationRequest.cs` |
| `XAmzTargetInvokeDataAutomationAsync` | `src/AmazonBedrock/Models/Enums/XAmzTargetInvokeDataAutomationAsync.cs` |
| `InvokeDataAutomationAsyncError` | `src/AmazonBedrock/Errors/InvokeDataAutomationAsyncError.cs` |

### InvokeGuardrailChecks

- **Server group**: `DefaultAmazonBedrockAsyncInvokeApi`
- **Auth**: `options.Sigv4`
- **Signature**: `InvokeGuardrailChecks(InvokeGuardrailChecksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `InvokeGuardrailChecksResponse`
- **Error**: `ApiException<InvokeGuardrailChecksError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeGuardrailChecksRequest` | `src/AmazonBedrock/Requests/Operations/InvokeGuardrailChecksRequest.cs` |
| `GuardrailChecksInvokeRequest` | `src/AmazonBedrock/Models/GuardrailChecksInvokeRequest.cs` |
| `InvokeGuardrailChecksResponse` | `src/AmazonBedrock/Models/InvokeGuardrailChecksResponse.cs` |
| `InvokeGuardrailChecksError` | `src/AmazonBedrock/Errors/InvokeGuardrailChecksError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonBedrock/Models/ServiceUnavailableException.cs` |

### InvokeModelWithBidirectionalStream

- **Server group**: `DefaultAmazonBedrockAsyncInvokeApi`
- **Auth**: `options.Sigv4`
- **Signature**: `InvokeModelWithBidirectionalStream(InvokeModelWithBidirectionalStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ModelId`
- **Returns**: `InvokeModelWithBidirectionalStreamResponse`
- **Error**: `ApiException<InvokeModelWithBidirectionalStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetModelTimeoutException([NotNullWhen(true)] out ModelTimeoutException? value)` [408] · `TryGetModelErrorException([NotNullWhen(true)] out ModelErrorException? value)` [424] · `TryGetModelNotReadyException([NotNullWhen(true)] out ModelNotReadyException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeModelWithBidirectionalStreamRequest` | `src/AmazonBedrock/Requests/Operations/InvokeModelWithBidirectionalStreamRequest.cs` |
| `InvokeModelWithBidirectionalStreamInput` | `src/AmazonBedrock/Models/InvokeModelWithBidirectionalStreamInput.cs` |
| `InvokeModelWithBidirectionalStreamResponse` | `src/AmazonBedrock/Models/InvokeModelWithBidirectionalStreamResponse.cs` |
| `InvokeModelWithBidirectionalStreamError` | `src/AmazonBedrock/Errors/InvokeModelWithBidirectionalStreamError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ModelTimeoutException` | `src/AmazonBedrock/Models/ModelTimeoutException.cs` |
| `ModelErrorException` | `src/AmazonBedrock/Models/ModelErrorException.cs` |
| `ModelNotReadyException` | `src/AmazonBedrock/Models/ModelNotReadyException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonBedrock/Models/ServiceUnavailableException.cs` |

### InvokeWebSearch

- **Auth**: `options.Sigv4`
- **Signature**: `InvokeWebSearch(InvokeWebSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WebSearchId`
- **Returns**: `InvokeWebSearchOutput`
- **Error**: `ApiException<InvokeWebSearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetBedrockAgentcoreServiceUnavailableException([NotNullWhen(true)] out BedrockAgentcoreServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeWebSearchRequest` | `src/AmazonBedrock/Requests/Operations/InvokeWebSearchRequest.cs` |
| `WebSearchInvokeRequest` | `src/AmazonBedrock/Models/WebSearchInvokeRequest.cs` |
| `InvokeWebSearchOutput` | `src/AmazonBedrock/Models/InvokeWebSearchOutput.cs` |
| `InvokeWebSearchError` | `src/AmazonBedrock/Errors/InvokeWebSearchError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `BedrockAgentcoreServiceUnavailableException` | `src/AmazonBedrock/Models/BedrockAgentcoreServiceUnavailableException.cs` |

### ListActors

- **Auth**: `options.Sigv4`
- **Signature**: `ListActors(ListActorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Returns**: `ListActorsOutput`
- **Error**: `ApiException<ListActorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListActorsRequest` | `src/AmazonBedrock/Requests/Operations/ListActorsRequest.cs` |
| `MemoriesActorsRequest` | `src/AmazonBedrock/Models/MemoriesActorsRequest.cs` |
| `ListActorsOutput` | `src/AmazonBedrock/Models/ListActorsOutput.cs` |
| `ListActorsError` | `src/AmazonBedrock/Errors/ListActorsError.cs` |
| `InvalidInputException` | `src/AmazonBedrock/Models/InvalidInputException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### ListAgentRuntimeVersionsByCapacityProvider

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAgentRuntimeVersionsByCapacityProvider(ListAgentRuntimeVersionsByCapacityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CapacityProviderId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAgentRuntimeVersionsByCapacityProviderOutput`
- **Error**: `ApiException<ListAgentRuntimeVersionsByCapacityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAgentRuntimeVersionsByCapacityProviderRequest` | `src/AmazonBedrock/Requests/Operations/ListAgentRuntimeVersionsByCapacityProviderRequest.cs` |
| `ListAgentRuntimeVersionsByCapacityProviderOutput` | `src/AmazonBedrock/Models/ListAgentRuntimeVersionsByCapacityProviderOutput.cs` |
| `ListAgentRuntimeVersionsByCapacityProviderError` | `src/AmazonBedrock/Errors/ListAgentRuntimeVersionsByCapacityProviderError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListAutomatedReasoningPolicyTestResults

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAutomatedReasoningPolicyTestResults(ListAutomatedReasoningPolicyTestResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `BuildWorkflowId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAutomatedReasoningPolicyTestResultsResponse`
- **Error**: `ApiException<ListAutomatedReasoningPolicyTestResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAutomatedReasoningPolicyTestResultsRequest` | `src/AmazonBedrock/Requests/Operations/ListAutomatedReasoningPolicyTestResultsRequest.cs` |
| `ListAutomatedReasoningPolicyTestResultsResponse` | `src/AmazonBedrock/Models/ListAutomatedReasoningPolicyTestResultsResponse.cs` |
| `ListAutomatedReasoningPolicyTestResultsError` | `src/AmazonBedrock/Errors/ListAutomatedReasoningPolicyTestResultsError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListDataAutomationLibraryEntities

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDataAutomationLibraryEntities(ListDataAutomationLibraryEntitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LibraryArn`, `EntityType`
- **Returns**: `ListDataAutomationLibraryEntitiesResponse`
- **Error**: `ApiException<ListDataAutomationLibraryEntitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataAutomationLibraryEntitiesRequest` | `src/AmazonBedrock/Requests/Operations/ListDataAutomationLibraryEntitiesRequest.cs` |
| `EntityType` | `src/AmazonBedrock/Models/Enums/EntityType.cs` |
| `DataAutomationLibrariesEntityTypeEntitiesRequest` | `src/AmazonBedrock/Models/DataAutomationLibrariesEntityTypeEntitiesRequest.cs` |
| `ListDataAutomationLibraryEntitiesResponse` | `src/AmazonBedrock/Models/ListDataAutomationLibraryEntitiesResponse.cs` |
| `ListDataAutomationLibraryEntitiesError` | `src/AmazonBedrock/Errors/ListDataAutomationLibraryEntitiesError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListFoundationModelAgreementOffers

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFoundationModelAgreementOffers(ListFoundationModelAgreementOffersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ModelId`
- **Query params (wire ← C#)**: `offerType` ← `OfferType`
- **Returns**: `ListFoundationModelAgreementOffersResponse`
- **Error**: `ApiException<ListFoundationModelAgreementOffersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFoundationModelAgreementOffersRequest` | `src/AmazonBedrock/Requests/Operations/ListFoundationModelAgreementOffersRequest.cs` |
| `OfferType` | `src/AmazonBedrock/Models/Enums/OfferType.cs` |
| `ListFoundationModelAgreementOffersResponse` | `src/AmazonBedrock/Models/ListFoundationModelAgreementOffersResponse.cs` |
| `ListFoundationModelAgreementOffersError` | `src/AmazonBedrock/Errors/ListFoundationModelAgreementOffersError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListMemoryExtractionJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListMemoryExtractionJobs(ListMemoryExtractionJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Returns**: `ListMemoryExtractionJobsOutput`
- **Error**: `ApiException<ListMemoryExtractionJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMemoryExtractionJobsRequest` | `src/AmazonBedrock/Requests/Operations/ListMemoryExtractionJobsRequest.cs` |
| `MemoriesExtractionJobsRequest` | `src/AmazonBedrock/Models/MemoriesExtractionJobsRequest.cs` |
| `ListMemoryExtractionJobsOutput` | `src/AmazonBedrock/Models/ListMemoryExtractionJobsOutput.cs` |
| `ListMemoryExtractionJobsError` | `src/AmazonBedrock/Errors/ListMemoryExtractionJobsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### ListModelInvocationJobs

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListModelInvocationJobs(ListModelInvocationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `submitTimeAfter` ← `SubmitTimeAfter`, `submitTimeBefore` ← `SubmitTimeBefore`, `statusEquals` ← `StatusEquals`, `nameContains` ← `NameContains`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`
- **Returns**: `ListModelInvocationJobsResponse`
- **Error**: `ApiException<ListModelInvocationJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListModelInvocationJobsRequest` | `src/AmazonBedrock/Requests/Operations/ListModelInvocationJobsRequest.cs` |
| `StatusEqualsAmazonBedrockOperationsApi` | `src/AmazonBedrock/Models/Enums/StatusEqualsAmazonBedrockOperationsApi.cs` |
| `SortBy` | `src/AmazonBedrock/Models/Enums/SortBy.cs` |
| `SortOrder` | `src/AmazonBedrock/Models/Enums/SortOrder.cs` |
| `ListModelInvocationJobsResponse` | `src/AmazonBedrock/Models/ListModelInvocationJobsResponse.cs` |
| `ListModelInvocationJobsError` | `src/AmazonBedrock/Errors/ListModelInvocationJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListPaymentConnectors

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPaymentConnectors(ListPaymentConnectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentManagerId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPaymentConnectorsResponse`
- **Error**: `ApiException<ListPaymentConnectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPaymentConnectorsRequest` | `src/AmazonBedrock/Requests/Operations/ListPaymentConnectorsRequest.cs` |
| `ListPaymentConnectorsResponse` | `src/AmazonBedrock/Models/ListPaymentConnectorsResponse.cs` |
| `ListPaymentConnectorsError` | `src/AmazonBedrock/Errors/ListPaymentConnectorsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListPolicyEngineSummaries

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicyEngineSummaries(ListPolicyEngineSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPolicyEngineSummariesResponse`
- **Error**: `ApiException<ListPolicyEngineSummariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyEngineSummariesRequest` | `src/AmazonBedrock/Requests/Operations/ListPolicyEngineSummariesRequest.cs` |
| `ListPolicyEngineSummariesResponse` | `src/AmazonBedrock/Models/ListPolicyEngineSummariesResponse.cs` |
| `ListPolicyEngineSummariesError` | `src/AmazonBedrock/Errors/ListPolicyEngineSummariesError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListPolicyGenerationAssets

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicyGenerationAssets(ListPolicyGenerationAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyGenerationId`, `PolicyEngineId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPolicyGenerationAssetsResponse`
- **Error**: `ApiException<ListPolicyGenerationAssetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyGenerationAssetsRequest` | `src/AmazonBedrock/Requests/Operations/ListPolicyGenerationAssetsRequest.cs` |
| `ListPolicyGenerationAssetsResponse` | `src/AmazonBedrock/Models/ListPolicyGenerationAssetsResponse.cs` |
| `ListPolicyGenerationAssetsError` | `src/AmazonBedrock/Errors/ListPolicyGenerationAssetsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListPolicyGenerationSummaries

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicyGenerationSummaries(ListPolicyGenerationSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyEngineId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPolicyGenerationSummariesResponse`
- **Error**: `ApiException<ListPolicyGenerationSummariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicyGenerationSummariesRequest` | `src/AmazonBedrock/Requests/Operations/ListPolicyGenerationSummariesRequest.cs` |
| `ListPolicyGenerationSummariesResponse` | `src/AmazonBedrock/Models/ListPolicyGenerationSummariesResponse.cs` |
| `ListPolicyGenerationSummariesError` | `src/AmazonBedrock/Errors/ListPolicyGenerationSummariesError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListPolicySummaries

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicySummaries(ListPolicySummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyEngineId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `targetResourceScope` ← `TargetResourceScope`
- **Returns**: `ListPolicySummariesResponse`
- **Error**: `ApiException<ListPolicySummariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPolicySummariesRequest` | `src/AmazonBedrock/Requests/Operations/ListPolicySummariesRequest.cs` |
| `ListPolicySummariesResponse` | `src/AmazonBedrock/Models/ListPolicySummariesResponse.cs` |
| `ListPolicySummariesError` | `src/AmazonBedrock/Errors/ListPolicySummariesError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListTagsForResource

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListTagsForResourceResponse`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonBedrock/Requests/Operations/ListTagsForResourceOperationRequest.cs` |
| `ListTagsForResourceRequestListTagsForResource` | `src/AmazonBedrock/Models/ListTagsForResourceRequestListTagsForResource.cs` |
| `ListTagsForResourceResponse` | `src/AmazonBedrock/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonBedrock/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListTagsForResourceAmazonBedrockOperationsApi

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResourceAmazonBedrockOperationsApi(ListTagsForResourceAmazonBedrockOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `BedrockAgentListTagsForResourceResponse`
- **Error**: `ApiException<ListTagsForResourceAmazonBedrockOperationsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceAmazonBedrockOperationsApiRequest` | `src/AmazonBedrock/Requests/Operations/ListTagsForResourceAmazonBedrockOperationsApiRequest.cs` |
| `BedrockAgentListTagsForResourceResponse` | `src/AmazonBedrock/Models/BedrockAgentListTagsForResourceResponse.cs` |
| `ListTagsForResourceAmazonBedrockOperationsApiError` | `src/AmazonBedrock/Errors/ListTagsForResourceAmazonBedrockOperationsApiError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListTagsForResourceAmazonBedrockOperationsApiPost

- **Server group**: `SecondaryAmazonBedrockOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResourceAmazonBedrockOperationsApiPost(ListTagsForResourceAmazonBedrockOperationsApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceAmazonBedrockOperationsApiPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceAmazonBedrockOperationsApiPostRequest` | `src/AmazonBedrock/Requests/Operations/ListTagsForResourceAmazonBedrockOperationsApiPostRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonBedrock/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceAmazonBedrockOperationsApiPostError` | `src/AmazonBedrock/Errors/ListTagsForResourceAmazonBedrockOperationsApiPostError.cs` |

### OptimizePrompt

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `OptimizePrompt(OptimizePromptOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `OptimizePromptResponse`
- **Error**: `ApiException<OptimizePromptError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OptimizePromptOperationRequest` | `src/AmazonBedrock/Requests/Operations/OptimizePromptOperationRequest.cs` |
| `OptimizePromptRequest` | `src/AmazonBedrock/Models/OptimizePromptRequest.cs` |
| `OptimizePromptResponse` | `src/AmazonBedrock/Models/OptimizePromptResponse.cs` |
| `OptimizePromptError` | `src/AmazonBedrock/Errors/OptimizePromptError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `DependencyFailedException` | `src/AmazonBedrock/Models/DependencyFailedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |
| `BadGatewayException` | `src/AmazonBedrock/Models/BadGatewayException.cs` |

### PutAccountDataRetention

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutAccountDataRetention(PutAccountDataRetentionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutAccountDataRetentionResponse`
- **Error**: `ApiException<PutAccountDataRetentionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAccountDataRetentionRequest` | `src/AmazonBedrock/Requests/Operations/PutAccountDataRetentionRequest.cs` |
| `DataRetentionRequest` | `src/AmazonBedrock/Models/DataRetentionRequest.cs` |
| `PutAccountDataRetentionResponse` | `src/AmazonBedrock/Models/PutAccountDataRetentionResponse.cs` |
| `PutAccountDataRetentionError` | `src/AmazonBedrock/Errors/PutAccountDataRetentionError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### PutUseCaseForModelAccess

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutUseCaseForModelAccess(PutUseCaseForModelAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<PutUseCaseForModelAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutUseCaseForModelAccessRequest` | `src/AmazonBedrock/Requests/Operations/PutUseCaseForModelAccessRequest.cs` |
| `UseCaseForModelAccessRequest` | `src/AmazonBedrock/Models/UseCaseForModelAccessRequest.cs` |
| `PutUseCaseForModelAccessError` | `src/AmazonBedrock/Errors/PutUseCaseForModelAccessError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### RegisterMarketplaceModelEndpoint

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RegisterMarketplaceModelEndpoint(RegisterMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EndpointIdentifier`
- **Returns**: `RegisterMarketplaceModelEndpointResponse`
- **Error**: `ApiException<RegisterMarketplaceModelEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterMarketplaceModelEndpointRequest` | `src/AmazonBedrock/Requests/Operations/RegisterMarketplaceModelEndpointRequest.cs` |
| `MarketplaceModelEndpointsRegistrationRequest` | `src/AmazonBedrock/Models/MarketplaceModelEndpointsRegistrationRequest.cs` |
| `RegisterMarketplaceModelEndpointResponse` | `src/AmazonBedrock/Models/RegisterMarketplaceModelEndpointResponse.cs` |
| `RegisterMarketplaceModelEndpointError` | `src/AmazonBedrock/Errors/RegisterMarketplaceModelEndpointError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonBedrock/Models/ServiceUnavailableException.cs` |

### Rerank

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `Rerank(RerankOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RerankResponse`
- **Error**: `ApiException<RerankError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RerankOperationRequest` | `src/AmazonBedrock/Requests/Operations/RerankOperationRequest.cs` |
| `RerankRequest` | `src/AmazonBedrock/Models/RerankRequest.cs` |
| `RerankResponse` | `src/AmazonBedrock/Models/RerankResponse.cs` |
| `RerankError` | `src/AmazonBedrock/Errors/RerankError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `DependencyFailedException` | `src/AmazonBedrock/Models/DependencyFailedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |
| `BadGatewayException` | `src/AmazonBedrock/Models/BadGatewayException.cs` |

### Retrieve

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `Retrieve(RetrieveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`
- **Returns**: `RetrieveResponse`
- **Error**: `ApiException<RetrieveError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveRequest` | `src/AmazonBedrock/Requests/Operations/RetrieveRequest.cs` |
| `KnowledgebasesRetrieveRequest` | `src/AmazonBedrock/Models/KnowledgebasesRetrieveRequest.cs` |
| `RetrieveResponse` | `src/AmazonBedrock/Models/RetrieveResponse.cs` |
| `RetrieveError` | `src/AmazonBedrock/Errors/RetrieveError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `DependencyFailedException` | `src/AmazonBedrock/Models/DependencyFailedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |
| `BadGatewayException` | `src/AmazonBedrock/Models/BadGatewayException.cs` |

### RetrieveAndGenerate

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `RetrieveAndGenerate(RetrieveAndGenerateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RetrieveAndGenerateResponse`
- **Error**: `ApiException<RetrieveAndGenerateError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAndGenerateOperationRequest` | `src/AmazonBedrock/Requests/Operations/RetrieveAndGenerateOperationRequest.cs` |
| `RetrieveAndGenerateRequest` | `src/AmazonBedrock/Models/RetrieveAndGenerateRequest.cs` |
| `RetrieveAndGenerateResponse` | `src/AmazonBedrock/Models/RetrieveAndGenerateResponse.cs` |
| `RetrieveAndGenerateError` | `src/AmazonBedrock/Errors/RetrieveAndGenerateError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `DependencyFailedException` | `src/AmazonBedrock/Models/DependencyFailedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |
| `BadGatewayException` | `src/AmazonBedrock/Models/BadGatewayException.cs` |

### RetrieveAndGenerateStream

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `RetrieveAndGenerateStream(RetrieveAndGenerateStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RetrieveAndGenerateStreamResponse`
- **Error**: `ApiException<RetrieveAndGenerateStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetDependencyFailedException([NotNullWhen(true)] out DependencyFailedException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetBadGatewayException([NotNullWhen(true)] out BadGatewayException? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveAndGenerateStreamOperationRequest` | `src/AmazonBedrock/Requests/Operations/RetrieveAndGenerateStreamOperationRequest.cs` |
| `RetrieveAndGenerateStreamRequest` | `src/AmazonBedrock/Models/RetrieveAndGenerateStreamRequest.cs` |
| `RetrieveAndGenerateStreamResponse` | `src/AmazonBedrock/Models/RetrieveAndGenerateStreamResponse.cs` |
| `RetrieveAndGenerateStreamError` | `src/AmazonBedrock/Errors/RetrieveAndGenerateStreamError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `DependencyFailedException` | `src/AmazonBedrock/Models/DependencyFailedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |
| `BadGatewayException` | `src/AmazonBedrock/Models/BadGatewayException.cs` |

### RetrieveMemoryRecords

- **Auth**: `options.Sigv4`
- **Signature**: `RetrieveMemoryRecords(RetrieveMemoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Returns**: `RetrieveMemoryRecordsOutput`
- **Error**: `ApiException<RetrieveMemoryRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetrieveMemoryRecordsRequest` | `src/AmazonBedrock/Requests/Operations/RetrieveMemoryRecordsRequest.cs` |
| `MemoriesRetrieveRequest` | `src/AmazonBedrock/Models/MemoriesRetrieveRequest.cs` |
| `RetrieveMemoryRecordsOutput` | `src/AmazonBedrock/Models/RetrieveMemoryRecordsOutput.cs` |
| `RetrieveMemoryRecordsError` | `src/AmazonBedrock/Errors/RetrieveMemoryRecordsError.cs` |
| `InvalidInputException` | `src/AmazonBedrock/Models/InvalidInputException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### RotatePaymentConnectorCredentials

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RotatePaymentConnectorCredentials(RotatePaymentConnectorCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentManagerId`, `PaymentConnectorId`
- **Returns**: `RotatePaymentConnectorCredentialsResponse`
- **Error**: `ApiException<RotatePaymentConnectorCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RotatePaymentConnectorCredentialsRequest` | `src/AmazonBedrock/Requests/Operations/RotatePaymentConnectorCredentialsRequest.cs` |
| `PaymentsManagersConnectorsRotateCredentialsRequest` | `src/AmazonBedrock/Models/PaymentsManagersConnectorsRotateCredentialsRequest.cs` |
| `RotatePaymentConnectorCredentialsResponse` | `src/AmazonBedrock/Models/RotatePaymentConnectorCredentialsResponse.cs` |
| `RotatePaymentConnectorCredentialsError` | `src/AmazonBedrock/Errors/RotatePaymentConnectorCredentialsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### SaveBrowserSessionProfile

- **Auth**: `options.Sigv4`
- **Signature**: `SaveBrowserSessionProfile(SaveBrowserSessionProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProfileIdentifier`
- **Returns**: `SaveBrowserSessionProfileResponse`
- **Error**: `ApiException<SaveBrowserSessionProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SaveBrowserSessionProfileRequest` | `src/AmazonBedrock/Requests/Operations/SaveBrowserSessionProfileRequest.cs` |
| `BrowserProfilesSaveRequest` | `src/AmazonBedrock/Models/BrowserProfilesSaveRequest.cs` |
| `SaveBrowserSessionProfileResponse` | `src/AmazonBedrock/Models/SaveBrowserSessionProfileResponse.cs` |
| `SaveBrowserSessionProfileError` | `src/AmazonBedrock/Errors/SaveBrowserSessionProfileError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### SearchRegistryRecords

- **Auth**: `options.Sigv4`
- **Signature**: `SearchRegistryRecords(SearchRegistryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchRegistryRecordsResponse`
- **Error**: `ApiException<SearchRegistryRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchRegistryRecordsRequest` | `src/AmazonBedrock/Requests/Operations/SearchRegistryRecordsRequest.cs` |
| `RegistryRecordsSearchRequest` | `src/AmazonBedrock/Models/RegistryRecordsSearchRequest.cs` |
| `SearchRegistryRecordsResponse` | `src/AmazonBedrock/Models/SearchRegistryRecordsResponse.cs` |
| `SearchRegistryRecordsError` | `src/AmazonBedrock/Errors/SearchRegistryRecordsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### StartAutomatedReasoningPolicyBuildWorkflow

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartAutomatedReasoningPolicyBuildWorkflow(StartAutomatedReasoningPolicyBuildWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `BuildWorkflowType`
- **Returns**: `StartAutomatedReasoningPolicyBuildWorkflowResponse`
- **Error**: `ApiException<StartAutomatedReasoningPolicyBuildWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAutomatedReasoningPolicyBuildWorkflowRequest` | `src/AmazonBedrock/Requests/Operations/StartAutomatedReasoningPolicyBuildWorkflowRequest.cs` |
| `BuildWorkflowTypeAmazonBedrockOperationsApi` | `src/AmazonBedrock/Models/Enums/BuildWorkflowTypeAmazonBedrockOperationsApi.cs` |
| `AutomatedReasoningPolicyBuildWorkflowSource` | `src/AmazonBedrock/Models/AutomatedReasoningPolicyBuildWorkflowSource.cs` |
| `StartAutomatedReasoningPolicyBuildWorkflowResponse` | `src/AmazonBedrock/Models/StartAutomatedReasoningPolicyBuildWorkflowResponse.cs` |
| `StartAutomatedReasoningPolicyBuildWorkflowError` | `src/AmazonBedrock/Errors/StartAutomatedReasoningPolicyBuildWorkflowError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### StartAutomatedReasoningPolicyTestWorkflow

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartAutomatedReasoningPolicyTestWorkflow(StartAutomatedReasoningPolicyTestWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `BuildWorkflowId`
- **Returns**: `StartAutomatedReasoningPolicyTestWorkflowResponse`
- **Error**: `ApiException<StartAutomatedReasoningPolicyTestWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceInUseException([NotNullWhen(true)] out ResourceInUseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAutomatedReasoningPolicyTestWorkflowRequest` | `src/AmazonBedrock/Requests/Operations/StartAutomatedReasoningPolicyTestWorkflowRequest.cs` |
| `AutomatedReasoningPoliciesBuildWorkflowsTestWorkflowsRequest` | `src/AmazonBedrock/Models/AutomatedReasoningPoliciesBuildWorkflowsTestWorkflowsRequest.cs` |
| `StartAutomatedReasoningPolicyTestWorkflowResponse` | `src/AmazonBedrock/Models/StartAutomatedReasoningPolicyTestWorkflowResponse.cs` |
| `StartAutomatedReasoningPolicyTestWorkflowError` | `src/AmazonBedrock/Errors/StartAutomatedReasoningPolicyTestWorkflowError.cs` |
| `ResourceInUseException` | `src/AmazonBedrock/Models/ResourceInUseException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### StartMemoryExtractionJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartMemoryExtractionJob(StartMemoryExtractionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Returns**: `StartMemoryExtractionJobOutput`
- **Error**: `ApiException<StartMemoryExtractionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMemoryExtractionJobRequest` | `src/AmazonBedrock/Requests/Operations/StartMemoryExtractionJobRequest.cs` |
| `MemoriesExtractionJobsStartRequest` | `src/AmazonBedrock/Models/MemoriesExtractionJobsStartRequest.cs` |
| `StartMemoryExtractionJobOutput` | `src/AmazonBedrock/Models/StartMemoryExtractionJobOutput.cs` |
| `StartMemoryExtractionJobError` | `src/AmazonBedrock/Errors/StartMemoryExtractionJobError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### StopRuntimeSession

- **Auth**: `options.Sigv4`
- **Signature**: `StopRuntimeSession(StopRuntimeSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentRuntimeArn`, `XAmznBedrockAgentCoreRuntimeSessionId`
- **Query params (wire ← C#)**: `qualifier` ← `Qualifier`
- **Returns**: `StopRuntimeSessionResponse`
- **Error**: `ApiException<StopRuntimeSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRuntimeClientError([NotNullWhen(true)] out RuntimeClientError? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopRuntimeSessionRequest` | `src/AmazonBedrock/Requests/Operations/StopRuntimeSessionRequest.cs` |
| `RuntimesStopruntimesessionRequest` | `src/AmazonBedrock/Models/RuntimesStopruntimesessionRequest.cs` |
| `StopRuntimeSessionResponse` | `src/AmazonBedrock/Models/StopRuntimeSessionResponse.cs` |
| `StopRuntimeSessionError` | `src/AmazonBedrock/Errors/StopRuntimeSessionError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `RuntimeClientError` | `src/AmazonBedrock/Models/RuntimeClientError.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### SubmitRegistryRecordForApproval

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SubmitRegistryRecordForApproval(SubmitRegistryRecordForApprovalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RegistryId`, `RecordId`
- **Returns**: `SubmitRegistryRecordForApprovalResponse`
- **Error**: `ApiException<SubmitRegistryRecordForApprovalError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitRegistryRecordForApprovalRequest` | `src/AmazonBedrock/Requests/Operations/SubmitRegistryRecordForApprovalRequest.cs` |
| `SubmitRegistryRecordForApprovalResponse` | `src/AmazonBedrock/Models/SubmitRegistryRecordForApprovalResponse.cs` |
| `SubmitRegistryRecordForApprovalError` | `src/AmazonBedrock/Errors/SubmitRegistryRecordForApprovalError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### SynchronizeGatewayTargets

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SynchronizeGatewayTargets(SynchronizeGatewayTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GatewayIdentifier`
- **Returns**: `SynchronizeGatewayTargetsResponse`
- **Error**: `ApiException<SynchronizeGatewayTargetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SynchronizeGatewayTargetsRequest` | `src/AmazonBedrock/Requests/Operations/SynchronizeGatewayTargetsRequest.cs` |
| `GatewaysSynchronizeTargetsRequest` | `src/AmazonBedrock/Models/GatewaysSynchronizeTargetsRequest.cs` |
| `SynchronizeGatewayTargetsResponse` | `src/AmazonBedrock/Models/SynchronizeGatewayTargetsResponse.cs` |
| `SynchronizeGatewayTargetsError` | `src/AmazonBedrock/Errors/SynchronizeGatewayTargetsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### TagResource

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetTooManyTagsException([NotNullWhen(true)] out TooManyTagsException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonBedrock/Requests/Operations/TagResourceOperationRequest.cs` |
| `TagResourceRequestTagResource` | `src/AmazonBedrock/Models/TagResourceRequestTagResource.cs` |
| `TagResourceError` | `src/AmazonBedrock/Errors/TagResourceError.cs` |
| `TooManyTagsException` | `src/AmazonBedrock/Models/TooManyTagsException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### TagResourceAmazonBedrockOperationsApi

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResourceAmazonBedrockOperationsApi(TagResourceAmazonBedrockOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TagResourceAmazonBedrockOperationsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceAmazonBedrockOperationsApiRequest` | `src/AmazonBedrock/Requests/Operations/TagResourceAmazonBedrockOperationsApiRequest.cs` |
| `TagsRequest` | `src/AmazonBedrock/Models/TagsRequest.cs` |
| `TagResourceAmazonBedrockOperationsApiError` | `src/AmazonBedrock/Errors/TagResourceAmazonBedrockOperationsApiError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### TagResourceAmazonBedrockOperationsApiVariantDygmkn

- **Server group**: `SecondaryAmazonBedrockOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResourceAmazonBedrockOperationsApiVariantDygmkn(TagResourceAmazonBedrockOperationsApiVariantDygmknRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceAmazonBedrockOperationsApiVariantDygmknError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceAmazonBedrockOperationsApiVariantDygmknRequest` | `src/AmazonBedrock/Requests/Operations/TagResourceAmazonBedrockOperationsApiVariantDygmknRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonBedrock/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceAmazonBedrockOperationsApiVariantDygmknError` | `src/AmazonBedrock/Errors/TagResourceAmazonBedrockOperationsApiVariantDygmknError.cs` |

### UntagResource

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonBedrock/Requests/Operations/UntagResourceOperationRequest.cs` |
| `UntagResourceRequestUntagResource` | `src/AmazonBedrock/Models/UntagResourceRequestUntagResource.cs` |
| `UntagResourceError` | `src/AmazonBedrock/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UntagResourceAmazonBedrockOperationsApi

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResourceAmazonBedrockOperationsApi(UntagResourceAmazonBedrockOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UntagResourceAmazonBedrockOperationsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceAmazonBedrockOperationsApiRequest` | `src/AmazonBedrock/Requests/Operations/UntagResourceAmazonBedrockOperationsApiRequest.cs` |
| `UntagResourceAmazonBedrockOperationsApiError` | `src/AmazonBedrock/Errors/UntagResourceAmazonBedrockOperationsApiError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UntagResourceAmazonBedrockOperationsApiPost

- **Server group**: `SecondaryAmazonBedrockOperationsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResourceAmazonBedrockOperationsApiPost(UntagResourceAmazonBedrockOperationsApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceAmazonBedrockOperationsApiPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceAmazonBedrockOperationsApiPostRequest` | `src/AmazonBedrock/Requests/Operations/UntagResourceAmazonBedrockOperationsApiPostRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonBedrock/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceAmazonBedrockOperationsApiPostError` | `src/AmazonBedrock/Errors/UntagResourceAmazonBedrockOperationsApiPostError.cs` |

### UpdateAutomatedReasoningPolicyAnnotations

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAutomatedReasoningPolicyAnnotations(UpdateAutomatedReasoningPolicyAnnotationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `BuildWorkflowId`
- **Returns**: `UpdateAutomatedReasoningPolicyAnnotationsResponse`
- **Error**: `ApiException<UpdateAutomatedReasoningPolicyAnnotationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAutomatedReasoningPolicyAnnotationsRequest` | `src/AmazonBedrock/Requests/Operations/UpdateAutomatedReasoningPolicyAnnotationsRequest.cs` |
| `AutomatedReasoningPoliciesBuildWorkflowsAnnotationsRequest` | `src/AmazonBedrock/Models/AutomatedReasoningPoliciesBuildWorkflowsAnnotationsRequest.cs` |
| `UpdateAutomatedReasoningPolicyAnnotationsResponse` | `src/AmazonBedrock/Models/UpdateAutomatedReasoningPolicyAnnotationsResponse.cs` |
| `UpdateAutomatedReasoningPolicyAnnotationsError` | `src/AmazonBedrock/Errors/UpdateAutomatedReasoningPolicyAnnotationsError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateMemory

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMemory(UpdateMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Returns**: `UpdateMemoryOutput`
- **Error**: `ApiException<UpdateMemoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetBedrockAgentcoreControlThrottledException([NotNullWhen(true)] out BedrockAgentcoreControlThrottledException? value)` [429] · `TryGetBedrockAgentcoreControlServiceException([NotNullWhen(true)] out BedrockAgentcoreControlServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMemoryRequest` | `src/AmazonBedrock/Requests/Operations/UpdateMemoryRequest.cs` |
| `MemoriesUpdateRequest` | `src/AmazonBedrock/Models/MemoriesUpdateRequest.cs` |
| `UpdateMemoryOutput` | `src/AmazonBedrock/Models/UpdateMemoryOutput.cs` |
| `UpdateMemoryError` | `src/AmazonBedrock/Errors/UpdateMemoryError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `BedrockAgentcoreControlThrottledException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlThrottledException.cs` |
| `BedrockAgentcoreControlServiceException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlServiceException.cs` |

### UpdateRegistryRecordStatus

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRegistryRecordStatus(UpdateRegistryRecordStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RegistryId`, `RecordId`
- **Returns**: `UpdateRegistryRecordStatusResponse`
- **Error**: `ApiException<UpdateRegistryRecordStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRegistryRecordStatusRequest` | `src/AmazonBedrock/Requests/Operations/UpdateRegistryRecordStatusRequest.cs` |
| `RegistriesRecordsStatusRequest` | `src/AmazonBedrock/Models/RegistriesRecordsStatusRequest.cs` |
| `UpdateRegistryRecordStatusResponse` | `src/AmazonBedrock/Models/UpdateRegistryRecordStatusResponse.cs` |
| `UpdateRegistryRecordStatusError` | `src/AmazonBedrock/Errors/UpdateRegistryRecordStatusError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

