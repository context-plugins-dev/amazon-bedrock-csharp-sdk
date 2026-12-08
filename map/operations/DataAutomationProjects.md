<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataAutomationProjects — operations

Accessor: `client.DataAutomationProjects` · Source: `src/AmazonBedrock/Api/DataAutomationProjects.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataAutomationProject

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataAutomationProject(CreateDataAutomationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDataAutomationProjectResponse`
- **Error**: `ApiException<CreateDataAutomationProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataAutomationProjectRequest` | `src/AmazonBedrock/Requests/DataAutomationProjects/CreateDataAutomationProjectRequest.cs` |
| `DataAutomationProjectsRequest` | `src/AmazonBedrock/Models/DataAutomationProjectsRequest.cs` |
| `CreateDataAutomationProjectResponse` | `src/AmazonBedrock/Models/CreateDataAutomationProjectResponse.cs` |
| `CreateDataAutomationProjectError` | `src/AmazonBedrock/Errors/CreateDataAutomationProjectError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteDataAutomationProject

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataAutomationProject(DeleteDataAutomationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectArn`
- **Returns**: `DeleteDataAutomationProjectResponse`
- **Error**: `ApiException<DeleteDataAutomationProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataAutomationProjectRequest` | `src/AmazonBedrock/Requests/DataAutomationProjects/DeleteDataAutomationProjectRequest.cs` |
| `DeleteDataAutomationProjectResponse` | `src/AmazonBedrock/Models/DeleteDataAutomationProjectResponse.cs` |
| `DeleteDataAutomationProjectError` | `src/AmazonBedrock/Errors/DeleteDataAutomationProjectError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetDataAutomationProject

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDataAutomationProject(GetDataAutomationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectArn`
- **Returns**: `GetDataAutomationProjectResponse`
- **Error**: `ApiException<GetDataAutomationProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataAutomationProjectRequest` | `src/AmazonBedrock/Requests/DataAutomationProjects/GetDataAutomationProjectRequest.cs` |
| `DataAutomationProjectsRequestGetDataAutomationProject` | `src/AmazonBedrock/Models/DataAutomationProjectsRequestGetDataAutomationProject.cs` |
| `GetDataAutomationProjectResponse` | `src/AmazonBedrock/Models/GetDataAutomationProjectResponse.cs` |
| `GetDataAutomationProjectError` | `src/AmazonBedrock/Errors/GetDataAutomationProjectError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListDataAutomationProjects

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDataAutomationProjects(ListDataAutomationProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListDataAutomationProjectsResponse`
- **Error**: `ApiException<ListDataAutomationProjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataAutomationProjectsRequest` | `src/AmazonBedrock/Requests/DataAutomationProjects/ListDataAutomationProjectsRequest.cs` |
| `DataAutomationProjectsRequestListDataAutomationProjects` | `src/AmazonBedrock/Models/DataAutomationProjectsRequestListDataAutomationProjects.cs` |
| `ListDataAutomationProjectsResponse` | `src/AmazonBedrock/Models/ListDataAutomationProjectsResponse.cs` |
| `ListDataAutomationProjectsError` | `src/AmazonBedrock/Errors/ListDataAutomationProjectsError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateDataAutomationProject

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataAutomationProject(UpdateDataAutomationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectArn`
- **Returns**: `UpdateDataAutomationProjectResponse`
- **Error**: `ApiException<UpdateDataAutomationProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataAutomationProjectRequest` | `src/AmazonBedrock/Requests/DataAutomationProjects/UpdateDataAutomationProjectRequest.cs` |
| `DataAutomationProjectsRequestUpdateDataAutomationProject` | `src/AmazonBedrock/Models/DataAutomationProjectsRequestUpdateDataAutomationProject.cs` |
| `UpdateDataAutomationProjectResponse` | `src/AmazonBedrock/Models/UpdateDataAutomationProjectResponse.cs` |
| `UpdateDataAutomationProjectError` | `src/AmazonBedrock/Errors/UpdateDataAutomationProjectError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

