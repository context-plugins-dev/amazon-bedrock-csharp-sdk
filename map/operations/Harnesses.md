<!-- Generated file — do not edit; regenerated with the SDK. -->

# Harnesses — operations

Accessor: `client.Harnesses` · Source: `src/AmazonBedrock/Api/Harnesses.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateHarness

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateHarness(CreateHarnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateHarnessResponse`
- **Error**: `ApiException<CreateHarnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateHarnessRequest` | `src/AmazonBedrock/Requests/Harnesses/CreateHarnessRequest.cs` |
| `HarnessesRequest` | `src/AmazonBedrock/Models/HarnessesRequest.cs` |
| `CreateHarnessResponse` | `src/AmazonBedrock/Models/CreateHarnessResponse.cs` |
| `CreateHarnessError` | `src/AmazonBedrock/Errors/CreateHarnessError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteHarness

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteHarness(DeleteHarnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `HarnessId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`, `deleteManagedMemory` ← `DeleteManagedMemory`
- **Returns**: `DeleteHarnessResponse`
- **Error**: `ApiException<DeleteHarnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteHarnessRequest` | `src/AmazonBedrock/Requests/Harnesses/DeleteHarnessRequest.cs` |
| `DeleteHarnessResponse` | `src/AmazonBedrock/Models/DeleteHarnessResponse.cs` |
| `DeleteHarnessError` | `src/AmazonBedrock/Errors/DeleteHarnessError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetHarness

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetHarness(GetHarnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `HarnessId`
- **Query params (wire ← C#)**: `harnessVersion` ← `HarnessVersion`
- **Returns**: `GetHarnessResponse`
- **Error**: `ApiException<GetHarnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHarnessRequest` | `src/AmazonBedrock/Requests/Harnesses/GetHarnessRequest.cs` |
| `GetHarnessResponse` | `src/AmazonBedrock/Models/GetHarnessResponse.cs` |
| `GetHarnessError` | `src/AmazonBedrock/Errors/GetHarnessError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### InvokeHarness

- **Auth**: `options.Sigv4`
- **Signature**: `InvokeHarness(InvokeHarnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `HarnessArn`, `XAmznBedrockAgentCoreRuntimeSessionId`
- **Query params (wire ← C#)**: `harnessArn` ← `HarnessArn`, `qualifier` ← `Qualifier`
- **Returns**: `InvokeHarnessResponse`
- **Error**: `ApiException<InvokeHarnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRuntimeClientError([NotNullWhen(true)] out RuntimeClientError? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeHarnessRequest` | `src/AmazonBedrock/Requests/Harnesses/InvokeHarnessRequest.cs` |
| `HarnessesInvokeRequest` | `src/AmazonBedrock/Models/HarnessesInvokeRequest.cs` |
| `InvokeHarnessResponse` | `src/AmazonBedrock/Models/InvokeHarnessResponse.cs` |
| `InvokeHarnessError` | `src/AmazonBedrock/Errors/InvokeHarnessError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `RuntimeClientError` | `src/AmazonBedrock/Models/RuntimeClientError.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListHarnesses

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListHarnesses(ListHarnessesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListHarnessesResponse`
- **Error**: `ApiException<ListHarnessesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHarnessesRequest` | `src/AmazonBedrock/Requests/Harnesses/ListHarnessesRequest.cs` |
| `ListHarnessesResponse` | `src/AmazonBedrock/Models/ListHarnessesResponse.cs` |
| `ListHarnessesError` | `src/AmazonBedrock/Errors/ListHarnessesError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateHarness

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateHarness(UpdateHarnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `HarnessId`
- **Returns**: `UpdateHarnessResponse`
- **Error**: `ApiException<UpdateHarnessError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateHarnessRequest` | `src/AmazonBedrock/Requests/Harnesses/UpdateHarnessRequest.cs` |
| `HarnessesRequestUpdateHarness` | `src/AmazonBedrock/Models/HarnessesRequestUpdateHarness.cs` |
| `UpdateHarnessResponse` | `src/AmazonBedrock/Models/UpdateHarnessResponse.cs` |
| `UpdateHarnessError` | `src/AmazonBedrock/Errors/UpdateHarnessError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

