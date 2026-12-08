<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataAutomationLibraries — operations

Accessor: `client.DataAutomationLibraries` · Source: `src/AmazonBedrock/Api/DataAutomationLibraries.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataAutomationLibrary

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataAutomationLibrary(CreateDataAutomationLibraryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDataAutomationLibraryResponse`
- **Error**: `ApiException<CreateDataAutomationLibraryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataAutomationLibraryRequest` | `src/AmazonBedrock/Requests/DataAutomationLibraries/CreateDataAutomationLibraryRequest.cs` |
| `DataAutomationLibrariesRequest` | `src/AmazonBedrock/Models/DataAutomationLibrariesRequest.cs` |
| `CreateDataAutomationLibraryResponse` | `src/AmazonBedrock/Models/CreateDataAutomationLibraryResponse.cs` |
| `CreateDataAutomationLibraryError` | `src/AmazonBedrock/Errors/CreateDataAutomationLibraryError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteDataAutomationLibrary

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataAutomationLibrary(DeleteDataAutomationLibraryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LibraryArn`
- **Returns**: `DeleteDataAutomationLibraryResponse`
- **Error**: `ApiException<DeleteDataAutomationLibraryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataAutomationLibraryRequest` | `src/AmazonBedrock/Requests/DataAutomationLibraries/DeleteDataAutomationLibraryRequest.cs` |
| `DeleteDataAutomationLibraryResponse` | `src/AmazonBedrock/Models/DeleteDataAutomationLibraryResponse.cs` |
| `DeleteDataAutomationLibraryError` | `src/AmazonBedrock/Errors/DeleteDataAutomationLibraryError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetDataAutomationLibrary

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDataAutomationLibrary(GetDataAutomationLibraryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LibraryArn`
- **Returns**: `GetDataAutomationLibraryResponse`
- **Error**: `ApiException<GetDataAutomationLibraryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataAutomationLibraryRequest` | `src/AmazonBedrock/Requests/DataAutomationLibraries/GetDataAutomationLibraryRequest.cs` |
| `GetDataAutomationLibraryResponse` | `src/AmazonBedrock/Models/GetDataAutomationLibraryResponse.cs` |
| `GetDataAutomationLibraryError` | `src/AmazonBedrock/Errors/GetDataAutomationLibraryError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListDataAutomationLibraries

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDataAutomationLibraries(ListDataAutomationLibrariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListDataAutomationLibrariesResponse`
- **Error**: `ApiException<ListDataAutomationLibrariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataAutomationLibrariesRequest` | `src/AmazonBedrock/Requests/DataAutomationLibraries/ListDataAutomationLibrariesRequest.cs` |
| `DataAutomationLibrariesRequestListDataAutomationLibraries` | `src/AmazonBedrock/Models/DataAutomationLibrariesRequestListDataAutomationLibraries.cs` |
| `ListDataAutomationLibrariesResponse` | `src/AmazonBedrock/Models/ListDataAutomationLibrariesResponse.cs` |
| `ListDataAutomationLibrariesError` | `src/AmazonBedrock/Errors/ListDataAutomationLibrariesError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateDataAutomationLibrary

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataAutomationLibrary(UpdateDataAutomationLibraryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LibraryArn`
- **Returns**: `UpdateDataAutomationLibraryResponse`
- **Error**: `ApiException<UpdateDataAutomationLibraryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataAutomationLibraryRequest` | `src/AmazonBedrock/Requests/DataAutomationLibraries/UpdateDataAutomationLibraryRequest.cs` |
| `DataAutomationLibrariesRequestUpdateDataAutomationLibrary` | `src/AmazonBedrock/Models/DataAutomationLibrariesRequestUpdateDataAutomationLibrary.cs` |
| `UpdateDataAutomationLibraryResponse` | `src/AmazonBedrock/Models/UpdateDataAutomationLibraryResponse.cs` |
| `UpdateDataAutomationLibraryError` | `src/AmazonBedrock/Errors/UpdateDataAutomationLibraryError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

