<!-- Generated file — do not edit; regenerated with the SDK. -->

# TestCases — operations

Accessor: `client.TestCases` · Source: `src/AmazonBedrock/Api/TestCases.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAutomatedReasoningPolicyTestCase

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateAutomatedReasoningPolicyTestCase(CreateAutomatedReasoningPolicyTestCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`
- **Returns**: `CreateAutomatedReasoningPolicyTestCaseResponse`
- **Error**: `ApiException<CreateAutomatedReasoningPolicyTestCaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAutomatedReasoningPolicyTestCaseRequest` | `src/AmazonBedrock/Requests/TestCases/CreateAutomatedReasoningPolicyTestCaseRequest.cs` |
| `AutomatedReasoningPoliciesTestCasesRequest` | `src/AmazonBedrock/Models/AutomatedReasoningPoliciesTestCasesRequest.cs` |
| `CreateAutomatedReasoningPolicyTestCaseResponse` | `src/AmazonBedrock/Models/CreateAutomatedReasoningPolicyTestCaseResponse.cs` |
| `CreateAutomatedReasoningPolicyTestCaseError` | `src/AmazonBedrock/Errors/CreateAutomatedReasoningPolicyTestCaseError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteAutomatedReasoningPolicyTestCase

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAutomatedReasoningPolicyTestCase(DeleteAutomatedReasoningPolicyTestCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `TestCaseId`, `UpdatedAt`
- **Query params (wire ← C#)**: `updatedAt` ← `UpdatedAt`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAutomatedReasoningPolicyTestCaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAutomatedReasoningPolicyTestCaseRequest` | `src/AmazonBedrock/Requests/TestCases/DeleteAutomatedReasoningPolicyTestCaseRequest.cs` |
| `DeleteAutomatedReasoningPolicyTestCaseError` | `src/AmazonBedrock/Errors/DeleteAutomatedReasoningPolicyTestCaseError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAutomatedReasoningPolicyTestCase

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAutomatedReasoningPolicyTestCase(GetAutomatedReasoningPolicyTestCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `TestCaseId`
- **Returns**: `GetAutomatedReasoningPolicyTestCaseResponse`
- **Error**: `ApiException<GetAutomatedReasoningPolicyTestCaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAutomatedReasoningPolicyTestCaseRequest` | `src/AmazonBedrock/Requests/TestCases/GetAutomatedReasoningPolicyTestCaseRequest.cs` |
| `GetAutomatedReasoningPolicyTestCaseResponse` | `src/AmazonBedrock/Models/GetAutomatedReasoningPolicyTestCaseResponse.cs` |
| `GetAutomatedReasoningPolicyTestCaseError` | `src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyTestCaseError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListAutomatedReasoningPolicyTestCases

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAutomatedReasoningPolicyTestCases(ListAutomatedReasoningPolicyTestCasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAutomatedReasoningPolicyTestCasesResponse`
- **Error**: `ApiException<ListAutomatedReasoningPolicyTestCasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAutomatedReasoningPolicyTestCasesRequest` | `src/AmazonBedrock/Requests/TestCases/ListAutomatedReasoningPolicyTestCasesRequest.cs` |
| `ListAutomatedReasoningPolicyTestCasesResponse` | `src/AmazonBedrock/Models/ListAutomatedReasoningPolicyTestCasesResponse.cs` |
| `ListAutomatedReasoningPolicyTestCasesError` | `src/AmazonBedrock/Errors/ListAutomatedReasoningPolicyTestCasesError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateAutomatedReasoningPolicyTestCase

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAutomatedReasoningPolicyTestCase(UpdateAutomatedReasoningPolicyTestCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PolicyArn`, `TestCaseId`
- **Returns**: `UpdateAutomatedReasoningPolicyTestCaseResponse`
- **Error**: `ApiException<UpdateAutomatedReasoningPolicyTestCaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAutomatedReasoningPolicyTestCaseRequest` | `src/AmazonBedrock/Requests/TestCases/UpdateAutomatedReasoningPolicyTestCaseRequest.cs` |
| `AutomatedReasoningPoliciesTestCasesRequestUpdateAutomatedReasoningPolicyTestCase` | `src/AmazonBedrock/Models/AutomatedReasoningPoliciesTestCasesRequestUpdateAutomatedReasoningPolicyTestCase.cs` |
| `UpdateAutomatedReasoningPolicyTestCaseResponse` | `src/AmazonBedrock/Models/UpdateAutomatedReasoningPolicyTestCaseResponse.cs` |
| `UpdateAutomatedReasoningPolicyTestCaseError` | `src/AmazonBedrock/Errors/UpdateAutomatedReasoningPolicyTestCaseError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

