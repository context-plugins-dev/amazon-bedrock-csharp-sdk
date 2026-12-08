<!-- Generated file — do not edit; regenerated with the SDK. -->

# Documents — operations

Accessor: `client.Documents` · Source: `src/AmazonBedrock/Api/Documents.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteKnowledgeBaseDocuments

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteKnowledgeBaseDocuments(DeleteKnowledgeBaseDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`, `DataSourceId`
- **Returns**: `DeleteKnowledgeBaseDocumentsResponse`
- **Error**: `ApiException<DeleteKnowledgeBaseDocumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteKnowledgeBaseDocumentsRequest` | `src/AmazonBedrock/Requests/Documents/DeleteKnowledgeBaseDocumentsRequest.cs` |
| `KnowledgebasesDatasourcesDocumentsDeleteDocumentsRequest` | `src/AmazonBedrock/Models/KnowledgebasesDatasourcesDocumentsDeleteDocumentsRequest.cs` |
| `DeleteKnowledgeBaseDocumentsResponse` | `src/AmazonBedrock/Models/DeleteKnowledgeBaseDocumentsResponse.cs` |
| `DeleteKnowledgeBaseDocumentsError` | `src/AmazonBedrock/Errors/DeleteKnowledgeBaseDocumentsError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetKnowledgeBaseDocuments

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetKnowledgeBaseDocuments(GetKnowledgeBaseDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`, `DataSourceId`
- **Returns**: `GetKnowledgeBaseDocumentsResponse`
- **Error**: `ApiException<GetKnowledgeBaseDocumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetKnowledgeBaseDocumentsRequest` | `src/AmazonBedrock/Requests/Documents/GetKnowledgeBaseDocumentsRequest.cs` |
| `KnowledgebasesDatasourcesDocumentsGetDocumentsRequest` | `src/AmazonBedrock/Models/KnowledgebasesDatasourcesDocumentsGetDocumentsRequest.cs` |
| `GetKnowledgeBaseDocumentsResponse` | `src/AmazonBedrock/Models/GetKnowledgeBaseDocumentsResponse.cs` |
| `GetKnowledgeBaseDocumentsError` | `src/AmazonBedrock/Errors/GetKnowledgeBaseDocumentsError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### IngestKnowledgeBaseDocuments

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `IngestKnowledgeBaseDocuments(IngestKnowledgeBaseDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`, `DataSourceId`
- **Returns**: `IngestKnowledgeBaseDocumentsResponse`
- **Error**: `ApiException<IngestKnowledgeBaseDocumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IngestKnowledgeBaseDocumentsRequest` | `src/AmazonBedrock/Requests/Documents/IngestKnowledgeBaseDocumentsRequest.cs` |
| `KnowledgebasesDatasourcesDocumentsRequest` | `src/AmazonBedrock/Models/KnowledgebasesDatasourcesDocumentsRequest.cs` |
| `IngestKnowledgeBaseDocumentsResponse` | `src/AmazonBedrock/Models/IngestKnowledgeBaseDocumentsResponse.cs` |
| `IngestKnowledgeBaseDocumentsError` | `src/AmazonBedrock/Errors/IngestKnowledgeBaseDocumentsError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListKnowledgeBaseDocuments

- **Server group**: `DefaultAmazonBedrockActiongroupsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListKnowledgeBaseDocuments(ListKnowledgeBaseDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KnowledgeBaseId`, `DataSourceId`
- **Returns**: `ListKnowledgeBaseDocumentsResponse`
- **Error**: `ApiException<ListKnowledgeBaseDocumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentValidationException([NotNullWhen(true)] out BedrockAgentValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListKnowledgeBaseDocumentsRequest` | `src/AmazonBedrock/Requests/Documents/ListKnowledgeBaseDocumentsRequest.cs` |
| `KnowledgebasesDatasourcesDocumentsRequestListKnowledgeBaseDocuments` | `src/AmazonBedrock/Models/KnowledgebasesDatasourcesDocumentsRequestListKnowledgeBaseDocuments.cs` |
| `ListKnowledgeBaseDocumentsResponse` | `src/AmazonBedrock/Models/ListKnowledgeBaseDocumentsResponse.cs` |
| `ListKnowledgeBaseDocumentsError` | `src/AmazonBedrock/Errors/ListKnowledgeBaseDocumentsError.cs` |
| `BedrockAgentValidationException` | `src/AmazonBedrock/Models/BedrockAgentValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

