<!-- Generated file — do not edit; regenerated with the SDK. -->

# Guardrails — operations

Accessor: `client.Guardrails` · Source: `src/AmazonBedrock/Api/Guardrails.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGuardrail

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateGuardrail(CreateGuardrailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateGuardrailResponse`
- **Error**: `ApiException<CreateGuardrailError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGuardrailRequest` | `src/AmazonBedrock/Requests/Guardrails/CreateGuardrailRequest.cs` |
| `GuardrailsRequestCreateGuardrail` | `src/AmazonBedrock/Models/GuardrailsRequestCreateGuardrail.cs` |
| `CreateGuardrailResponse` | `src/AmazonBedrock/Models/CreateGuardrailResponse.cs` |
| `CreateGuardrailError` | `src/AmazonBedrock/Errors/CreateGuardrailError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateGuardrailVersion

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateGuardrailVersion(CreateGuardrailVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GuardrailIdentifier`
- **Returns**: `CreateGuardrailVersionResponse`
- **Error**: `ApiException<CreateGuardrailVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGuardrailVersionRequest` | `src/AmazonBedrock/Requests/Guardrails/CreateGuardrailVersionRequest.cs` |
| `GuardrailsRequest` | `src/AmazonBedrock/Models/GuardrailsRequest.cs` |
| `CreateGuardrailVersionResponse` | `src/AmazonBedrock/Models/CreateGuardrailVersionResponse.cs` |
| `CreateGuardrailVersionError` | `src/AmazonBedrock/Errors/CreateGuardrailVersionError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteGuardrail

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGuardrail(DeleteGuardrailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GuardrailIdentifier`
- **Query params (wire ← C#)**: `guardrailVersion` ← `GuardrailVersion`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteGuardrailError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGuardrailRequest` | `src/AmazonBedrock/Requests/Guardrails/DeleteGuardrailRequest.cs` |
| `DeleteGuardrailError` | `src/AmazonBedrock/Errors/DeleteGuardrailError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetGuardrail

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetGuardrail(GetGuardrailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GuardrailIdentifier`
- **Query params (wire ← C#)**: `guardrailVersion` ← `GuardrailVersion`
- **Returns**: `GetGuardrailResponse`
- **Error**: `ApiException<GetGuardrailError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGuardrailRequest` | `src/AmazonBedrock/Requests/Guardrails/GetGuardrailRequest.cs` |
| `GetGuardrailResponse` | `src/AmazonBedrock/Models/GetGuardrailResponse.cs` |
| `GetGuardrailError` | `src/AmazonBedrock/Errors/GetGuardrailError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListGuardrails

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGuardrails(ListGuardrailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `guardrailIdentifier` ← `GuardrailIdentifier`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListGuardrailsResponse`
- **Error**: `ApiException<ListGuardrailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGuardrailsRequest` | `src/AmazonBedrock/Requests/Guardrails/ListGuardrailsRequest.cs` |
| `ListGuardrailsResponse` | `src/AmazonBedrock/Models/ListGuardrailsResponse.cs` |
| `ListGuardrailsError` | `src/AmazonBedrock/Errors/ListGuardrailsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateGuardrail

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGuardrail(UpdateGuardrailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GuardrailIdentifier`
- **Returns**: `UpdateGuardrailResponse`
- **Error**: `ApiException<UpdateGuardrailError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGuardrailRequest` | `src/AmazonBedrock/Requests/Guardrails/UpdateGuardrailRequest.cs` |
| `GuardrailsRequestUpdateGuardrail` | `src/AmazonBedrock/Models/GuardrailsRequestUpdateGuardrail.cs` |
| `UpdateGuardrailResponse` | `src/AmazonBedrock/Models/UpdateGuardrailResponse.cs` |
| `UpdateGuardrailError` | `src/AmazonBedrock/Errors/UpdateGuardrailError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

