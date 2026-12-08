<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResourcePolicy — operations

Accessor: `client.ResourcePolicy` · Source: `src/AmazonBedrock/Api/ResourcePolicy.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteResourcePolicy

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourcePolicy(DeleteResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourcePolicyRequest` | `src/AmazonBedrock/Requests/ResourcePolicy/DeleteResourcePolicyRequest.cs` |
| `DeleteResourcePolicyError` | `src/AmazonBedrock/Errors/DeleteResourcePolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteResourcePolicyAmazonBedrockResourcePolicyApi

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourcePolicyAmazonBedrockResourcePolicyApi(DeleteResourcePolicyAmazonBedrockResourcePolicyApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Query params (wire ← C#)**: `expectedRevisionId` ← `ExpectedRevisionId`
- **Returns**: `BedrockAgentDeleteResourcePolicyResponse`
- **Error**: `ApiException<DeleteResourcePolicyAmazonBedrockResourcePolicyApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourcePolicyAmazonBedrockResourcePolicyApiRequest` | `src/AmazonBedrock/Requests/ResourcePolicy/DeleteResourcePolicyAmazonBedrockResourcePolicyApiRequest.cs` |
| `BedrockAgentDeleteResourcePolicyResponse` | `src/AmazonBedrock/Models/BedrockAgentDeleteResourcePolicyResponse.cs` |
| `DeleteResourcePolicyAmazonBedrockResourcePolicyApiError` | `src/AmazonBedrock/Errors/DeleteResourcePolicyAmazonBedrockResourcePolicyApiError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetResourcePolicy

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetResourcePolicy(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `GetResourcePolicyResponse`
- **Error**: `ApiException<GetResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourcePolicyRequest` | `src/AmazonBedrock/Requests/ResourcePolicy/GetResourcePolicyRequest.cs` |
| `GetResourcePolicyResponse` | `src/AmazonBedrock/Models/GetResourcePolicyResponse.cs` |
| `GetResourcePolicyError` | `src/AmazonBedrock/Errors/GetResourcePolicyError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetResourcePolicy1

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetResourcePolicy1(GetResourcePolicy1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `BedrockAgentGetResourcePolicyResponse`
- **Error**: `ApiException<GetResourcePolicy1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourcePolicy1Request` | `src/AmazonBedrock/Requests/ResourcePolicy/GetResourcePolicy1Request.cs` |
| `BedrockAgentGetResourcePolicyResponse` | `src/AmazonBedrock/Models/BedrockAgentGetResourcePolicyResponse.cs` |
| `GetResourcePolicy1Error` | `src/AmazonBedrock/Errors/GetResourcePolicy1Error.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### PutResourcePolicy

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutResourcePolicy(PutResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutResourcePolicyResponse`
- **Error**: `ApiException<PutResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourcePolicyRequest` | `src/AmazonBedrock/Requests/ResourcePolicy/PutResourcePolicyRequest.cs` |
| `ResourcePolicyRequest` | `src/AmazonBedrock/Models/ResourcePolicyRequest.cs` |
| `PutResourcePolicyResponse` | `src/AmazonBedrock/Models/PutResourcePolicyResponse.cs` |
| `PutResourcePolicyError` | `src/AmazonBedrock/Errors/PutResourcePolicyError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### PutResourcePolicyAmazonBedrockResourcePolicyApi

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutResourcePolicyAmazonBedrockResourcePolicyApi(PutResourcePolicyAmazonBedrockResourcePolicyApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `BedrockAgentPutResourcePolicyResponse`
- **Error**: `ApiException<PutResourcePolicyAmazonBedrockResourcePolicyApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourcePolicyAmazonBedrockResourcePolicyApiRequest` | `src/AmazonBedrock/Requests/ResourcePolicy/PutResourcePolicyAmazonBedrockResourcePolicyApiRequest.cs` |
| `ResourcepolicyRequestPutResourcePolicy` | `src/AmazonBedrock/Models/ResourcepolicyRequestPutResourcePolicy.cs` |
| `BedrockAgentPutResourcePolicyResponse` | `src/AmazonBedrock/Models/BedrockAgentPutResourcePolicyResponse.cs` |
| `PutResourcePolicyAmazonBedrockResourcePolicyApiError` | `src/AmazonBedrock/Errors/PutResourcePolicyAmazonBedrockResourcePolicyApiError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

