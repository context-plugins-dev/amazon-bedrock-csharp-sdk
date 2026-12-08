<!-- Generated file — do not edit; regenerated with the SDK. -->

# Memoryrecords — operations

Accessor: `client.Memoryrecords` · Source: `src/AmazonBedrock/Api/Memoryrecords.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchCreateMemoryRecords

- **Auth**: `options.Sigv4`
- **Signature**: `BatchCreateMemoryRecords(BatchCreateMemoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Returns**: `BatchCreateMemoryRecordsOutput`
- **Error**: `ApiException<BatchCreateMemoryRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchCreateMemoryRecordsRequest` | `src/AmazonBedrock/Requests/Memoryrecords/BatchCreateMemoryRecordsRequest.cs` |
| `MemoriesMemoryRecordsBatchCreateRequest` | `src/AmazonBedrock/Models/MemoriesMemoryRecordsBatchCreateRequest.cs` |
| `BatchCreateMemoryRecordsOutput` | `src/AmazonBedrock/Models/BatchCreateMemoryRecordsOutput.cs` |
| `BatchCreateMemoryRecordsError` | `src/AmazonBedrock/Errors/BatchCreateMemoryRecordsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### BatchDeleteMemoryRecords

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteMemoryRecords(BatchDeleteMemoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Returns**: `BatchDeleteMemoryRecordsOutput`
- **Error**: `ApiException<BatchDeleteMemoryRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteMemoryRecordsRequest` | `src/AmazonBedrock/Requests/Memoryrecords/BatchDeleteMemoryRecordsRequest.cs` |
| `MemoriesMemoryRecordsBatchDeleteRequest` | `src/AmazonBedrock/Models/MemoriesMemoryRecordsBatchDeleteRequest.cs` |
| `BatchDeleteMemoryRecordsOutput` | `src/AmazonBedrock/Models/BatchDeleteMemoryRecordsOutput.cs` |
| `BatchDeleteMemoryRecordsError` | `src/AmazonBedrock/Errors/BatchDeleteMemoryRecordsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### BatchUpdateMemoryRecords

- **Auth**: `options.Sigv4`
- **Signature**: `BatchUpdateMemoryRecords(BatchUpdateMemoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Returns**: `BatchUpdateMemoryRecordsOutput`
- **Error**: `ApiException<BatchUpdateMemoryRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchUpdateMemoryRecordsRequest` | `src/AmazonBedrock/Requests/Memoryrecords/BatchUpdateMemoryRecordsRequest.cs` |
| `MemoriesMemoryRecordsBatchUpdateRequest` | `src/AmazonBedrock/Models/MemoriesMemoryRecordsBatchUpdateRequest.cs` |
| `BatchUpdateMemoryRecordsOutput` | `src/AmazonBedrock/Models/BatchUpdateMemoryRecordsOutput.cs` |
| `BatchUpdateMemoryRecordsError` | `src/AmazonBedrock/Errors/BatchUpdateMemoryRecordsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### DeleteMemoryRecord

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMemoryRecord(DeleteMemoryRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`, `MemoryRecordId`
- **Query params (wire ← C#)**: `namespace` ← `Namespace`
- **Returns**: `DeleteMemoryRecordOutput`
- **Error**: `ApiException<DeleteMemoryRecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMemoryRecordRequest` | `src/AmazonBedrock/Requests/Memoryrecords/DeleteMemoryRecordRequest.cs` |
| `DeleteMemoryRecordOutput` | `src/AmazonBedrock/Models/DeleteMemoryRecordOutput.cs` |
| `DeleteMemoryRecordError` | `src/AmazonBedrock/Errors/DeleteMemoryRecordError.cs` |
| `InvalidInputException` | `src/AmazonBedrock/Models/InvalidInputException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### GetMemoryRecord

- **Auth**: `options.Sigv4`
- **Signature**: `GetMemoryRecord(GetMemoryRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`, `MemoryRecordId`
- **Query params (wire ← C#)**: `namespace` ← `Namespace`
- **Returns**: `GetMemoryRecordOutput`
- **Error**: `ApiException<GetMemoryRecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMemoryRecordRequest` | `src/AmazonBedrock/Requests/Memoryrecords/GetMemoryRecordRequest.cs` |
| `GetMemoryRecordOutput` | `src/AmazonBedrock/Models/GetMemoryRecordOutput.cs` |
| `GetMemoryRecordError` | `src/AmazonBedrock/Errors/GetMemoryRecordError.cs` |
| `InvalidInputException` | `src/AmazonBedrock/Models/InvalidInputException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### ListMemoryRecords

- **Auth**: `options.Sigv4`
- **Signature**: `ListMemoryRecords(ListMemoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Returns**: `ListMemoryRecordsOutput`
- **Error**: `ApiException<ListMemoryRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMemoryRecordsRequest` | `src/AmazonBedrock/Requests/Memoryrecords/ListMemoryRecordsRequest.cs` |
| `MemoriesMemoryRecordsRequest` | `src/AmazonBedrock/Models/MemoriesMemoryRecordsRequest.cs` |
| `ListMemoryRecordsOutput` | `src/AmazonBedrock/Models/ListMemoryRecordsOutput.cs` |
| `ListMemoryRecordsError` | `src/AmazonBedrock/Errors/ListMemoryRecordsError.cs` |
| `InvalidInputException` | `src/AmazonBedrock/Models/InvalidInputException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

