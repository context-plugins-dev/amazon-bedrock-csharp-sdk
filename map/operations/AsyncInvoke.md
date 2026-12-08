<!-- Generated file — do not edit; regenerated with the SDK. -->

# AsyncInvoke — operations

Accessor: `client.AsyncInvoke` · Source: `src/AmazonBedrock/Api/AsyncInvoke.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAsyncInvoke

- **Server group**: `DefaultAmazonBedrockAsyncInvokeApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAsyncInvoke(GetAsyncInvokeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InvocationArn`
- **Returns**: `GetAsyncInvokeResponse`
- **Error**: `ApiException<GetAsyncInvokeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAsyncInvokeRequest` | `src/AmazonBedrock/Requests/AsyncInvoke/GetAsyncInvokeRequest.cs` |
| `GetAsyncInvokeResponse` | `src/AmazonBedrock/Models/GetAsyncInvokeResponse.cs` |
| `GetAsyncInvokeError` | `src/AmazonBedrock/Errors/GetAsyncInvokeError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListAsyncInvokes

- **Server group**: `DefaultAmazonBedrockAsyncInvokeApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAsyncInvokes(ListAsyncInvokesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `submitTimeAfter` ← `SubmitTimeAfter`, `submitTimeBefore` ← `SubmitTimeBefore`, `statusEquals` ← `StatusEquals`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`
- **Returns**: `ListAsyncInvokesResponse`
- **Error**: `ApiException<ListAsyncInvokesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAsyncInvokesRequest` | `src/AmazonBedrock/Requests/AsyncInvoke/ListAsyncInvokesRequest.cs` |
| `StatusEquals` | `src/AmazonBedrock/Models/Enums/StatusEquals.cs` |
| `SortByAmazonBedrockAsyncInvokeApi` | `src/AmazonBedrock/Models/Enums/SortByAmazonBedrockAsyncInvokeApi.cs` |
| `SortOrder` | `src/AmazonBedrock/Models/Enums/SortOrder.cs` |
| `ListAsyncInvokesResponse` | `src/AmazonBedrock/Models/ListAsyncInvokesResponse.cs` |
| `ListAsyncInvokesError` | `src/AmazonBedrock/Errors/ListAsyncInvokesError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### StartAsyncInvoke

- **Server group**: `DefaultAmazonBedrockAsyncInvokeApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartAsyncInvoke(StartAsyncInvokeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartAsyncInvokeResponse`
- **Error**: `ApiException<StartAsyncInvokeError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAsyncInvokeRequest` | `src/AmazonBedrock/Requests/AsyncInvoke/StartAsyncInvokeRequest.cs` |
| `AsyncInvokeRequest` | `src/AmazonBedrock/Models/AsyncInvokeRequest.cs` |
| `StartAsyncInvokeResponse` | `src/AmazonBedrock/Models/StartAsyncInvokeResponse.cs` |
| `StartAsyncInvokeError` | `src/AmazonBedrock/Errors/StartAsyncInvokeError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonBedrock/Models/ServiceUnavailableException.cs` |

