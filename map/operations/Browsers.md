<!-- Generated file — do not edit; regenerated with the SDK. -->

# Browsers — operations

Accessor: `client.Browsers` · Source: `src/AmazonBedrock/Api/Browsers.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBrowser

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateBrowser(CreateBrowserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateBrowserResponse`
- **Error**: `ApiException<CreateBrowserError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBrowserRequest` | `src/AmazonBedrock/Requests/Browsers/CreateBrowserRequest.cs` |
| `BrowsersRequest` | `src/AmazonBedrock/Models/BrowsersRequest.cs` |
| `CreateBrowserResponse` | `src/AmazonBedrock/Models/CreateBrowserResponse.cs` |
| `CreateBrowserError` | `src/AmazonBedrock/Errors/CreateBrowserError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteBrowser

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBrowser(DeleteBrowserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrowserId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeleteBrowserResponse`
- **Error**: `ApiException<DeleteBrowserError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBrowserRequest` | `src/AmazonBedrock/Requests/Browsers/DeleteBrowserRequest.cs` |
| `DeleteBrowserResponse` | `src/AmazonBedrock/Models/DeleteBrowserResponse.cs` |
| `DeleteBrowserError` | `src/AmazonBedrock/Errors/DeleteBrowserError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetBrowser

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetBrowser(GetBrowserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BrowserId`
- **Returns**: `GetBrowserResponse`
- **Error**: `ApiException<GetBrowserError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBrowserRequest` | `src/AmazonBedrock/Requests/Browsers/GetBrowserRequest.cs` |
| `GetBrowserResponse` | `src/AmazonBedrock/Models/GetBrowserResponse.cs` |
| `GetBrowserError` | `src/AmazonBedrock/Errors/GetBrowserError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListBrowsers

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListBrowsers(ListBrowsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `type` ← `Type`
- **Returns**: `ListBrowsersResponse`
- **Error**: `ApiException<ListBrowsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBrowsersRequest` | `src/AmazonBedrock/Requests/Browsers/ListBrowsersRequest.cs` |
| `TypeListBrowsers` | `src/AmazonBedrock/Models/Enums/TypeListBrowsers.cs` |
| `ListBrowsersResponse` | `src/AmazonBedrock/Models/ListBrowsersResponse.cs` |
| `ListBrowsersError` | `src/AmazonBedrock/Errors/ListBrowsersError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

