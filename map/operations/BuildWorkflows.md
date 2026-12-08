<!-- Generated file — do not edit; regenerated with the SDK. -->

# BuildWorkflows — operations

Accessor: `client.BuildWorkflows` · Source: `src/AmazonBedrock/Api/BuildWorkflows.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAutomatedReasoningPolicyBuildWorkflow

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAutomatedReasoningPolicyBuildWorkflow(DeleteAutomatedReasoningPolicyBuildWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `BuildWorkflowId`, `UpdatedAt`
- **Query params (wire ← C#)**: `updatedAt` ← `UpdatedAt`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAutomatedReasoningPolicyBuildWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAutomatedReasoningPolicyBuildWorkflowRequest` | `src/AmazonBedrock/Requests/BuildWorkflows/DeleteAutomatedReasoningPolicyBuildWorkflowRequest.cs` |
| `DeleteAutomatedReasoningPolicyBuildWorkflowError` | `src/AmazonBedrock/Errors/DeleteAutomatedReasoningPolicyBuildWorkflowError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAutomatedReasoningPolicyBuildWorkflow

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAutomatedReasoningPolicyBuildWorkflow(GetAutomatedReasoningPolicyBuildWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `BuildWorkflowId`
- **Returns**: `GetAutomatedReasoningPolicyBuildWorkflowResponse`
- **Error**: `ApiException<GetAutomatedReasoningPolicyBuildWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutomatedReasoningPolicyBuildWorkflowRequest` | `src/AmazonBedrock/Requests/BuildWorkflows/GetAutomatedReasoningPolicyBuildWorkflowRequest.cs` |
| `GetAutomatedReasoningPolicyBuildWorkflowResponse` | `src/AmazonBedrock/Models/GetAutomatedReasoningPolicyBuildWorkflowResponse.cs` |
| `GetAutomatedReasoningPolicyBuildWorkflowError` | `src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyBuildWorkflowError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListAutomatedReasoningPolicyBuildWorkflows

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAutomatedReasoningPolicyBuildWorkflows(ListAutomatedReasoningPolicyBuildWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAutomatedReasoningPolicyBuildWorkflowsResponse`
- **Error**: `ApiException<ListAutomatedReasoningPolicyBuildWorkflowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAutomatedReasoningPolicyBuildWorkflowsRequest` | `src/AmazonBedrock/Requests/BuildWorkflows/ListAutomatedReasoningPolicyBuildWorkflowsRequest.cs` |
| `ListAutomatedReasoningPolicyBuildWorkflowsResponse` | `src/AmazonBedrock/Models/ListAutomatedReasoningPolicyBuildWorkflowsResponse.cs` |
| `ListAutomatedReasoningPolicyBuildWorkflowsError` | `src/AmazonBedrock/Errors/ListAutomatedReasoningPolicyBuildWorkflowsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

