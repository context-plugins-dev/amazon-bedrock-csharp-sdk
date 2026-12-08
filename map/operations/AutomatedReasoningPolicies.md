<!-- Generated file — do not edit; regenerated with the SDK. -->

# AutomatedReasoningPolicies — operations

Accessor: `client.AutomatedReasoningPolicies` · Source: `src/AmazonBedrock/Api/AutomatedReasoningPolicies.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAutomatedReasoningPolicy

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateAutomatedReasoningPolicy(CreateAutomatedReasoningPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAutomatedReasoningPolicyResponse`
- **Error**: `ApiException<CreateAutomatedReasoningPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAutomatedReasoningPolicyRequest` | `src/AmazonBedrock/Requests/AutomatedReasoningPolicies/CreateAutomatedReasoningPolicyRequest.cs` |
| `AutomatedReasoningPoliciesRequest` | `src/AmazonBedrock/Models/AutomatedReasoningPoliciesRequest.cs` |
| `CreateAutomatedReasoningPolicyResponse` | `src/AmazonBedrock/Models/CreateAutomatedReasoningPolicyResponse.cs` |
| `CreateAutomatedReasoningPolicyError` | `src/AmazonBedrock/Errors/CreateAutomatedReasoningPolicyError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteAutomatedReasoningPolicy

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAutomatedReasoningPolicy(DeleteAutomatedReasoningPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`
- **Query params (wire ← C#)**: `force` ← `Force`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAutomatedReasoningPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAutomatedReasoningPolicyRequest` | `src/AmazonBedrock/Requests/AutomatedReasoningPolicies/DeleteAutomatedReasoningPolicyRequest.cs` |
| `DeleteAutomatedReasoningPolicyError` | `src/AmazonBedrock/Errors/DeleteAutomatedReasoningPolicyError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAutomatedReasoningPolicy

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAutomatedReasoningPolicy(GetAutomatedReasoningPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`
- **Returns**: `GetAutomatedReasoningPolicyResponse`
- **Error**: `ApiException<GetAutomatedReasoningPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutomatedReasoningPolicyRequest` | `src/AmazonBedrock/Requests/AutomatedReasoningPolicies/GetAutomatedReasoningPolicyRequest.cs` |
| `GetAutomatedReasoningPolicyResponse` | `src/AmazonBedrock/Models/GetAutomatedReasoningPolicyResponse.cs` |
| `GetAutomatedReasoningPolicyError` | `src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListAutomatedReasoningPolicies

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAutomatedReasoningPolicies(ListAutomatedReasoningPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `policyArn` ← `PolicyArn`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAutomatedReasoningPoliciesResponse`
- **Error**: `ApiException<ListAutomatedReasoningPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAutomatedReasoningPoliciesRequest` | `src/AmazonBedrock/Requests/AutomatedReasoningPolicies/ListAutomatedReasoningPoliciesRequest.cs` |
| `ListAutomatedReasoningPoliciesResponse` | `src/AmazonBedrock/Models/ListAutomatedReasoningPoliciesResponse.cs` |
| `ListAutomatedReasoningPoliciesError` | `src/AmazonBedrock/Errors/ListAutomatedReasoningPoliciesError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateAutomatedReasoningPolicy

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAutomatedReasoningPolicy(UpdateAutomatedReasoningPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`
- **Returns**: `UpdateAutomatedReasoningPolicyResponse`
- **Error**: `ApiException<UpdateAutomatedReasoningPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAutomatedReasoningPolicyRequest` | `src/AmazonBedrock/Requests/AutomatedReasoningPolicies/UpdateAutomatedReasoningPolicyRequest.cs` |
| `AutomatedReasoningPoliciesRequestUpdateAutomatedReasoningPolicy` | `src/AmazonBedrock/Models/AutomatedReasoningPoliciesRequestUpdateAutomatedReasoningPolicy.cs` |
| `UpdateAutomatedReasoningPolicyResponse` | `src/AmazonBedrock/Models/UpdateAutomatedReasoningPolicyResponse.cs` |
| `UpdateAutomatedReasoningPolicyError` | `src/AmazonBedrock/Errors/UpdateAutomatedReasoningPolicyError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

