<!-- Generated file — do not edit; regenerated with the SDK. -->

# LibraryIngestionJobs — operations

Accessor: `client.LibraryIngestionJobs` · Source: `src/AmazonBedrock/Api/LibraryIngestionJobs.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetDataAutomationLibraryIngestionJob

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDataAutomationLibraryIngestionJob(GetDataAutomationLibraryIngestionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LibraryArn`, `JobArn`
- **Returns**: `GetDataAutomationLibraryIngestionJobResponse`
- **Error**: `ApiException<GetDataAutomationLibraryIngestionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataAutomationLibraryIngestionJobRequest` | `src/AmazonBedrock/Requests/LibraryIngestionJobs/GetDataAutomationLibraryIngestionJobRequest.cs` |
| `GetDataAutomationLibraryIngestionJobResponse` | `src/AmazonBedrock/Models/GetDataAutomationLibraryIngestionJobResponse.cs` |
| `GetDataAutomationLibraryIngestionJobError` | `src/AmazonBedrock/Errors/GetDataAutomationLibraryIngestionJobError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### InvokeDataAutomationLibraryIngestionJob

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `InvokeDataAutomationLibraryIngestionJob(InvokeDataAutomationLibraryIngestionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LibraryArn`
- **Returns**: `InvokeDataAutomationLibraryIngestionJobResponse`
- **Error**: `ApiException<InvokeDataAutomationLibraryIngestionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InvokeDataAutomationLibraryIngestionJobRequest` | `src/AmazonBedrock/Requests/LibraryIngestionJobs/InvokeDataAutomationLibraryIngestionJobRequest.cs` |
| `DataAutomationLibrariesLibraryIngestionJobsRequest` | `src/AmazonBedrock/Models/DataAutomationLibrariesLibraryIngestionJobsRequest.cs` |
| `InvokeDataAutomationLibraryIngestionJobResponse` | `src/AmazonBedrock/Models/InvokeDataAutomationLibraryIngestionJobResponse.cs` |
| `InvokeDataAutomationLibraryIngestionJobError` | `src/AmazonBedrock/Errors/InvokeDataAutomationLibraryIngestionJobError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListDataAutomationLibraryIngestionJobs

- **Server group**: `DefaultAmazonBedrockBlueprintsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDataAutomationLibraryIngestionJobs(ListDataAutomationLibraryIngestionJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LibraryArn`
- **Returns**: `ListDataAutomationLibraryIngestionJobsResponse`
- **Error**: `ApiException<ListDataAutomationLibraryIngestionJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockDataAutomationValidationException([NotNullWhen(true)] out BedrockDataAutomationValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataAutomationLibraryIngestionJobsRequest` | `src/AmazonBedrock/Requests/LibraryIngestionJobs/ListDataAutomationLibraryIngestionJobsRequest.cs` |
| `DataAutomationLibrariesLibraryIngestionJobsRequestListDataAutomationLibraryIngestionJobs` | `src/AmazonBedrock/Models/DataAutomationLibrariesLibraryIngestionJobsRequestListDataAutomationLibraryIngestionJobs.cs` |
| `ListDataAutomationLibraryIngestionJobsResponse` | `src/AmazonBedrock/Models/ListDataAutomationLibraryIngestionJobsResponse.cs` |
| `ListDataAutomationLibraryIngestionJobsError` | `src/AmazonBedrock/Errors/ListDataAutomationLibraryIngestionJobsError.cs` |
| `BedrockDataAutomationValidationException` | `src/AmazonBedrock/Models/BedrockDataAutomationValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

