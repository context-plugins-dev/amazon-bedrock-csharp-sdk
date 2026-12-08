<!-- Generated file — do not edit; regenerated with the SDK. -->

# Events — operations

Accessor: `client.Events` · Source: `src/AmazonBedrock/Api/Events.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEvent

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEvent(CreateEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`
- **Returns**: `CreateEventOutput`
- **Error**: `ApiException<CreateEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRetryableConflictException([NotNullWhen(true)] out RetryableConflictException? value)` [409] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEventRequest` | `src/AmazonBedrock/Requests/Events/CreateEventRequest.cs` |
| `MemoriesEventsRequest` | `src/AmazonBedrock/Models/MemoriesEventsRequest.cs` |
| `CreateEventOutput` | `src/AmazonBedrock/Models/CreateEventOutput.cs` |
| `CreateEventError` | `src/AmazonBedrock/Errors/CreateEventError.cs` |
| `InvalidInputException` | `src/AmazonBedrock/Models/InvalidInputException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `RetryableConflictException` | `src/AmazonBedrock/Models/RetryableConflictException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### DeleteEvent

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEvent(DeleteEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`, `SessionId`, `EventId`, `ActorId`
- **Returns**: `DeleteEventOutput`
- **Error**: `ApiException<DeleteEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventRequest` | `src/AmazonBedrock/Requests/Events/DeleteEventRequest.cs` |
| `DeleteEventOutput` | `src/AmazonBedrock/Models/DeleteEventOutput.cs` |
| `DeleteEventError` | `src/AmazonBedrock/Errors/DeleteEventError.cs` |
| `InvalidInputException` | `src/AmazonBedrock/Models/InvalidInputException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### GetEvent

- **Auth**: `options.Sigv4`
- **Signature**: `GetEvent(GetEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MemoryId`, `SessionId`, `ActorId`, `EventId`
- **Returns**: `GetEventOutput`
- **Error**: `ApiException<GetEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidInputException([NotNullWhen(true)] out InvalidInputException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottledException([NotNullWhen(true)] out ThrottledException? value)` [429] · `TryGetServiceException([NotNullWhen(true)] out ServiceException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventRequest` | `src/AmazonBedrock/Requests/Events/GetEventRequest.cs` |
| `GetEventOutput` | `src/AmazonBedrock/Models/GetEventOutput.cs` |
| `GetEventError` | `src/AmazonBedrock/Errors/GetEventError.cs` |
| `InvalidInputException` | `src/AmazonBedrock/Models/InvalidInputException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottledException` | `src/AmazonBedrock/Models/ThrottledException.cs` |
| `ServiceException` | `src/AmazonBedrock/Models/ServiceException.cs` |

### ListFlowExecutionEvents

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFlowExecutionEvents(ListFlowExecutionEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FlowIdentifier`, `FlowAliasIdentifier`, `ExecutionIdentifier`, `EventType`
- **Query params (wire ← C#)**: `eventType` ← `EventType`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListFlowExecutionEventsResponse`
- **Error**: `ApiException<ListFlowExecutionEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetBedrockAgentRuntimeInternalServerException([NotNullWhen(true)] out BedrockAgentRuntimeInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFlowExecutionEventsRequest` | `src/AmazonBedrock/Requests/Events/ListFlowExecutionEventsRequest.cs` |
| `EventType` | `src/AmazonBedrock/Models/Enums/EventType.cs` |
| `ListFlowExecutionEventsResponse` | `src/AmazonBedrock/Models/ListFlowExecutionEventsResponse.cs` |
| `ListFlowExecutionEventsError` | `src/AmazonBedrock/Errors/ListFlowExecutionEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `BedrockAgentRuntimeInternalServerException` | `src/AmazonBedrock/Models/BedrockAgentRuntimeInternalServerException.cs` |

