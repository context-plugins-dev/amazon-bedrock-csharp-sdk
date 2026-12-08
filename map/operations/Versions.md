<!-- Generated file — do not edit; regenerated with the SDK. -->

# Versions — operations

Accessor: `client.Versions` · Source: `src/AmazonBedrock/Api/Versions.cs` · 15 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAutomatedReasoningPolicyVersion2

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateAutomatedReasoningPolicyVersion2(CreateAutomatedReasoningPolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`
- **Returns**: `CreateAutomatedReasoningPolicyVersionResponse`
- **Error**: `ApiException<CreateAutomatedReasoningPolicyVersion2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAutomatedReasoningPolicyVersion2Request` | `src/AmazonBedrock/Requests/Versions/CreateAutomatedReasoningPolicyVersion2Request.cs` |
| `AutomatedReasoningPoliciesVersionsRequest` | `src/AmazonBedrock/Models/AutomatedReasoningPoliciesVersionsRequest.cs` |
| `CreateAutomatedReasoningPolicyVersionResponse` | `src/AmazonBedrock/Models/CreateAutomatedReasoningPolicyVersionResponse.cs` |
| `CreateAutomatedReasoningPolicyVersion2Error` | `src/AmazonBedrock/Errors/CreateAutomatedReasoningPolicyVersion2Error.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateBlueprintVersion

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateBlueprintVersion(CreateBlueprintVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlueprintArn`
- **Returns**: `CreateBlueprintVersionResponse`
- **Error**: `ApiException<CreateBlueprintVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBlueprintVersionRequest` | `src/AmazonBedrock/Requests/Versions/CreateBlueprintVersionRequest.cs` |
| `BlueprintsVersionsRequest` | `src/AmazonBedrock/Models/BlueprintsVersionsRequest.cs` |
| `CreateBlueprintVersionResponse` | `src/AmazonBedrock/Models/CreateBlueprintVersionResponse.cs` |
| `CreateBlueprintVersionError` | `src/AmazonBedrock/Errors/CreateBlueprintVersionError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateDatasetVersion

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateDatasetVersion(CreateDatasetVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatasetId`
- **Returns**: `CreateDatasetVersionResponse`
- **Error**: `ApiException<CreateDatasetVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDatasetVersionRequest` | `src/AmazonBedrock/Requests/Versions/CreateDatasetVersionRequest.cs` |
| `DatasetsVersionsRequest` | `src/AmazonBedrock/Models/DatasetsVersionsRequest.cs` |
| `CreateDatasetVersionResponse` | `src/AmazonBedrock/Models/CreateDatasetVersionResponse.cs` |
| `CreateDatasetVersionError` | `src/AmazonBedrock/Errors/CreateDatasetVersionError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateFlowVersion

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateFlowVersion(CreateFlowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`
- **Returns**: `CreateFlowVersionResponse`
- **Error**: `ApiException<CreateFlowVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFlowVersionRequest` | `src/AmazonBedrock/Requests/Versions/CreateFlowVersionRequest.cs` |
| `FlowsVersionsRequest` | `src/AmazonBedrock/Models/FlowsVersionsRequest.cs` |
| `CreateFlowVersionResponse` | `src/AmazonBedrock/Models/CreateFlowVersionResponse.cs` |
| `CreateFlowVersionError` | `src/AmazonBedrock/Errors/CreateFlowVersionError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreatePromptVersion

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreatePromptVersion(CreatePromptVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PromptIdentifier`
- **Returns**: `CreatePromptVersionResponse`
- **Error**: `ApiException<CreatePromptVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePromptVersionRequest` | `src/AmazonBedrock/Requests/Versions/CreatePromptVersionRequest.cs` |
| `PromptsVersionsRequest` | `src/AmazonBedrock/Models/PromptsVersionsRequest.cs` |
| `CreatePromptVersionResponse` | `src/AmazonBedrock/Models/CreatePromptVersionResponse.cs` |
| `CreatePromptVersionError` | `src/AmazonBedrock/Errors/CreatePromptVersionError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateRetrievalInstructionVersion

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateRetrievalInstructionVersion(CreateRetrievalInstructionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RetrievalInstructionId`
- **Returns**: `CreateRetrievalInstructionVersionResponse`
- **Error**: `ApiException<CreateRetrievalInstructionVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRetrievalInstructionVersionRequest` | `src/AmazonBedrock/Requests/Versions/CreateRetrievalInstructionVersionRequest.cs` |
| `RetrievalinstructionsVersionsRequest` | `src/AmazonBedrock/Models/RetrievalinstructionsVersionsRequest.cs` |
| `CreateRetrievalInstructionVersionResponse` | `src/AmazonBedrock/Models/CreateRetrievalInstructionVersionResponse.cs` |
| `CreateRetrievalInstructionVersionError` | `src/AmazonBedrock/Errors/CreateRetrievalInstructionVersionError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteFlowVersion

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFlowVersion(DeleteFlowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`, `FlowVersion`
- **Query params (wire ← C#)**: `skipResourceInUseCheck` ← `SkipResourceInUseCheck`
- **Returns**: `DeleteFlowVersionResponse`
- **Error**: `ApiException<DeleteFlowVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFlowVersionRequest` | `src/AmazonBedrock/Requests/Versions/DeleteFlowVersionRequest.cs` |
| `DeleteFlowVersionResponse` | `src/AmazonBedrock/Models/DeleteFlowVersionResponse.cs` |
| `DeleteFlowVersionError` | `src/AmazonBedrock/Errors/DeleteFlowVersionError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetConfigurationBundleVersion

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetConfigurationBundleVersion(GetConfigurationBundleVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleId`, `VersionId`
- **Returns**: `GetConfigurationBundleVersionResponse`
- **Error**: `ApiException<GetConfigurationBundleVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConfigurationBundleVersionRequest` | `src/AmazonBedrock/Requests/Versions/GetConfigurationBundleVersionRequest.cs` |
| `GetConfigurationBundleVersionResponse` | `src/AmazonBedrock/Models/GetConfigurationBundleVersionResponse.cs` |
| `GetConfigurationBundleVersionError` | `src/AmazonBedrock/Errors/GetConfigurationBundleVersionError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetFlowVersion

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetFlowVersion(GetFlowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`, `FlowVersion`
- **Query params (wire ← C#)**: `includedData` ← `IncludedData`
- **Returns**: `GetFlowVersionResponse`
- **Error**: `ApiException<GetFlowVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFlowVersionRequest` | `src/AmazonBedrock/Requests/Versions/GetFlowVersionRequest.cs` |
| `IncludedData` | `src/AmazonBedrock/Models/Enums/IncludedData.cs` |
| `GetFlowVersionResponse` | `src/AmazonBedrock/Models/GetFlowVersionResponse.cs` |
| `GetFlowVersionError` | `src/AmazonBedrock/Errors/GetFlowVersionError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListAgentRuntimeVersions

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAgentRuntimeVersions(ListAgentRuntimeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentRuntimeId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAgentRuntimeVersionsResponse`
- **Error**: `ApiException<ListAgentRuntimeVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAgentRuntimeVersionsRequest` | `src/AmazonBedrock/Requests/Versions/ListAgentRuntimeVersionsRequest.cs` |
| `ListAgentRuntimeVersionsResponse` | `src/AmazonBedrock/Models/ListAgentRuntimeVersionsResponse.cs` |
| `ListAgentRuntimeVersionsError` | `src/AmazonBedrock/Errors/ListAgentRuntimeVersionsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListConfigurationBundleVersions

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListConfigurationBundleVersions(ListConfigurationBundleVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BundleId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListConfigurationBundleVersionsResponse`
- **Error**: `ApiException<ListConfigurationBundleVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConfigurationBundleVersionsRequest` | `src/AmazonBedrock/Requests/Versions/ListConfigurationBundleVersionsRequest.cs` |
| `ConfigurationBundlesVersionsRequest` | `src/AmazonBedrock/Models/ConfigurationBundlesVersionsRequest.cs` |
| `ListConfigurationBundleVersionsResponse` | `src/AmazonBedrock/Models/ListConfigurationBundleVersionsResponse.cs` |
| `ListConfigurationBundleVersionsError` | `src/AmazonBedrock/Errors/ListConfigurationBundleVersionsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListDatasetVersions

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDatasetVersions(ListDatasetVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatasetId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDatasetVersionsResponse`
- **Error**: `ApiException<ListDatasetVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatasetVersionsRequest` | `src/AmazonBedrock/Requests/Versions/ListDatasetVersionsRequest.cs` |
| `ListDatasetVersionsResponse` | `src/AmazonBedrock/Models/ListDatasetVersionsResponse.cs` |
| `ListDatasetVersionsError` | `src/AmazonBedrock/Errors/ListDatasetVersionsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListFlowVersions

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFlowVersions(ListFlowVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListFlowVersionsResponse`
- **Error**: `ApiException<ListFlowVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFlowVersionsRequest` | `src/AmazonBedrock/Requests/Versions/ListFlowVersionsRequest.cs` |
| `ListFlowVersionsResponse` | `src/AmazonBedrock/Models/ListFlowVersionsResponse.cs` |
| `ListFlowVersionsError` | `src/AmazonBedrock/Errors/ListFlowVersionsError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListHarnessVersions

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListHarnessVersions(ListHarnessVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `HarnessId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListHarnessVersionsResponse`
- **Error**: `ApiException<ListHarnessVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHarnessVersionsRequest` | `src/AmazonBedrock/Requests/Versions/ListHarnessVersionsRequest.cs` |
| `ListHarnessVersionsResponse` | `src/AmazonBedrock/Models/ListHarnessVersionsResponse.cs` |
| `ListHarnessVersionsError` | `src/AmazonBedrock/Errors/ListHarnessVersionsError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListRetrievalInstructionVersions

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRetrievalInstructionVersions(ListRetrievalInstructionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RetrievalInstructionId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRetrievalInstructionVersionsResponse`
- **Error**: `ApiException<ListRetrievalInstructionVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRetrievalInstructionVersionsRequest` | `src/AmazonBedrock/Requests/Versions/ListRetrievalInstructionVersionsRequest.cs` |
| `ListRetrievalInstructionVersionsResponse` | `src/AmazonBedrock/Models/ListRetrievalInstructionVersionsResponse.cs` |
| `ListRetrievalInstructionVersionsError` | `src/AmazonBedrock/Errors/ListRetrievalInstructionVersionsError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

