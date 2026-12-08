<!-- Generated file — do not edit; regenerated with the SDK. -->

# Payments — operations

Accessor: `client.Payments` · Source: `src/AmazonBedrock/Api/Payments.cs` · 15 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePaymentInstrument

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePaymentInstrument(CreatePaymentInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePaymentInstrumentResponse`
- **Error**: `ApiException<CreatePaymentInstrumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePaymentInstrumentRequest` | `src/AmazonBedrock/Requests/Payments/CreatePaymentInstrumentRequest.cs` |
| `PaymentsCreatePaymentInstrumentRequest` | `src/AmazonBedrock/Models/PaymentsCreatePaymentInstrumentRequest.cs` |
| `CreatePaymentInstrumentResponse` | `src/AmazonBedrock/Models/CreatePaymentInstrumentResponse.cs` |
| `CreatePaymentInstrumentError` | `src/AmazonBedrock/Errors/CreatePaymentInstrumentError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreatePaymentManager

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreatePaymentManager(CreatePaymentManagerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePaymentManagerResponse`
- **Error**: `ApiException<CreatePaymentManagerError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePaymentManagerRequest` | `src/AmazonBedrock/Requests/Payments/CreatePaymentManagerRequest.cs` |
| `PaymentsManagersRequest` | `src/AmazonBedrock/Models/PaymentsManagersRequest.cs` |
| `CreatePaymentManagerResponse` | `src/AmazonBedrock/Models/CreatePaymentManagerResponse.cs` |
| `CreatePaymentManagerError` | `src/AmazonBedrock/Errors/CreatePaymentManagerError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreatePaymentSession

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePaymentSession(CreatePaymentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePaymentSessionResponse`
- **Error**: `ApiException<CreatePaymentSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePaymentSessionRequest` | `src/AmazonBedrock/Requests/Payments/CreatePaymentSessionRequest.cs` |
| `PaymentsCreatePaymentSessionRequest` | `src/AmazonBedrock/Models/PaymentsCreatePaymentSessionRequest.cs` |
| `CreatePaymentSessionResponse` | `src/AmazonBedrock/Models/CreatePaymentSessionResponse.cs` |
| `CreatePaymentSessionError` | `src/AmazonBedrock/Errors/CreatePaymentSessionError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeletePaymentInstrument

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePaymentInstrument(DeletePaymentInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeletePaymentInstrumentResponse`
- **Error**: `ApiException<DeletePaymentInstrumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePaymentInstrumentRequest` | `src/AmazonBedrock/Requests/Payments/DeletePaymentInstrumentRequest.cs` |
| `PaymentsDeletePaymentInstrumentRequest` | `src/AmazonBedrock/Models/PaymentsDeletePaymentInstrumentRequest.cs` |
| `DeletePaymentInstrumentResponse` | `src/AmazonBedrock/Models/DeletePaymentInstrumentResponse.cs` |
| `DeletePaymentInstrumentError` | `src/AmazonBedrock/Errors/DeletePaymentInstrumentError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeletePaymentManager

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeletePaymentManager(DeletePaymentManagerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentManagerId`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `DeletePaymentManagerResponse`
- **Error**: `ApiException<DeletePaymentManagerError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePaymentManagerRequest` | `src/AmazonBedrock/Requests/Payments/DeletePaymentManagerRequest.cs` |
| `DeletePaymentManagerResponse` | `src/AmazonBedrock/Models/DeletePaymentManagerResponse.cs` |
| `DeletePaymentManagerError` | `src/AmazonBedrock/Errors/DeletePaymentManagerError.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeletePaymentSession

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePaymentSession(DeletePaymentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeletePaymentSessionResponse`
- **Error**: `ApiException<DeletePaymentSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePaymentSessionRequest` | `src/AmazonBedrock/Requests/Payments/DeletePaymentSessionRequest.cs` |
| `PaymentsDeletePaymentSessionRequest` | `src/AmazonBedrock/Models/PaymentsDeletePaymentSessionRequest.cs` |
| `DeletePaymentSessionResponse` | `src/AmazonBedrock/Models/DeletePaymentSessionResponse.cs` |
| `DeletePaymentSessionError` | `src/AmazonBedrock/Errors/DeletePaymentSessionError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetPaymentInstrument

- **Auth**: `options.Sigv4`
- **Signature**: `GetPaymentInstrument(GetPaymentInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPaymentInstrumentResponse`
- **Error**: `ApiException<GetPaymentInstrumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentInstrumentRequest` | `src/AmazonBedrock/Requests/Payments/GetPaymentInstrumentRequest.cs` |
| `PaymentsGetPaymentInstrumentRequest` | `src/AmazonBedrock/Models/PaymentsGetPaymentInstrumentRequest.cs` |
| `GetPaymentInstrumentResponse` | `src/AmazonBedrock/Models/GetPaymentInstrumentResponse.cs` |
| `GetPaymentInstrumentError` | `src/AmazonBedrock/Errors/GetPaymentInstrumentError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetPaymentInstrumentBalance

- **Auth**: `options.Sigv4`
- **Signature**: `GetPaymentInstrumentBalance(GetPaymentInstrumentBalanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPaymentInstrumentBalanceResponse`
- **Error**: `ApiException<GetPaymentInstrumentBalanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentInstrumentBalanceRequest` | `src/AmazonBedrock/Requests/Payments/GetPaymentInstrumentBalanceRequest.cs` |
| `PaymentsGetPaymentInstrumentBalanceRequest` | `src/AmazonBedrock/Models/PaymentsGetPaymentInstrumentBalanceRequest.cs` |
| `GetPaymentInstrumentBalanceResponse` | `src/AmazonBedrock/Models/GetPaymentInstrumentBalanceResponse.cs` |
| `GetPaymentInstrumentBalanceError` | `src/AmazonBedrock/Errors/GetPaymentInstrumentBalanceError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetPaymentManager

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPaymentManager(GetPaymentManagerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentManagerId`
- **Returns**: `GetPaymentManagerResponse`
- **Error**: `ApiException<GetPaymentManagerError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentManagerRequest` | `src/AmazonBedrock/Requests/Payments/GetPaymentManagerRequest.cs` |
| `GetPaymentManagerResponse` | `src/AmazonBedrock/Models/GetPaymentManagerResponse.cs` |
| `GetPaymentManagerError` | `src/AmazonBedrock/Errors/GetPaymentManagerError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetPaymentSession

- **Auth**: `options.Sigv4`
- **Signature**: `GetPaymentSession(GetPaymentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetPaymentSessionResponse`
- **Error**: `ApiException<GetPaymentSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentSessionRequest` | `src/AmazonBedrock/Requests/Payments/GetPaymentSessionRequest.cs` |
| `PaymentsGetPaymentSessionRequest` | `src/AmazonBedrock/Models/PaymentsGetPaymentSessionRequest.cs` |
| `GetPaymentSessionResponse` | `src/AmazonBedrock/Models/GetPaymentSessionResponse.cs` |
| `GetPaymentSessionError` | `src/AmazonBedrock/Errors/GetPaymentSessionError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListPaymentInstruments

- **Auth**: `options.Sigv4`
- **Signature**: `ListPaymentInstruments(ListPaymentInstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListPaymentInstrumentsResponse`
- **Error**: `ApiException<ListPaymentInstrumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPaymentInstrumentsRequest` | `src/AmazonBedrock/Requests/Payments/ListPaymentInstrumentsRequest.cs` |
| `PaymentsListPaymentInstrumentsRequest` | `src/AmazonBedrock/Models/PaymentsListPaymentInstrumentsRequest.cs` |
| `ListPaymentInstrumentsResponse` | `src/AmazonBedrock/Models/ListPaymentInstrumentsResponse.cs` |
| `ListPaymentInstrumentsError` | `src/AmazonBedrock/Errors/ListPaymentInstrumentsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListPaymentManagers

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPaymentManagers(ListPaymentManagersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPaymentManagersResponse`
- **Error**: `ApiException<ListPaymentManagersError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPaymentManagersRequest` | `src/AmazonBedrock/Requests/Payments/ListPaymentManagersRequest.cs` |
| `ListPaymentManagersResponse` | `src/AmazonBedrock/Models/ListPaymentManagersResponse.cs` |
| `ListPaymentManagersError` | `src/AmazonBedrock/Errors/ListPaymentManagersError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListPaymentSessions

- **Auth**: `options.Sigv4`
- **Signature**: `ListPaymentSessions(ListPaymentSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListPaymentSessionsResponse`
- **Error**: `ApiException<ListPaymentSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPaymentSessionsRequest` | `src/AmazonBedrock/Requests/Payments/ListPaymentSessionsRequest.cs` |
| `PaymentsListPaymentSessionsRequest` | `src/AmazonBedrock/Models/PaymentsListPaymentSessionsRequest.cs` |
| `ListPaymentSessionsResponse` | `src/AmazonBedrock/Models/ListPaymentSessionsResponse.cs` |
| `ListPaymentSessionsError` | `src/AmazonBedrock/Errors/ListPaymentSessionsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ProcessPayment

- **Auth**: `options.Sigv4`
- **Signature**: `ProcessPayment(ProcessPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ProcessPaymentResponse`
- **Error**: `ApiException<ProcessPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProcessPaymentRequest` | `src/AmazonBedrock/Requests/Payments/ProcessPaymentRequest.cs` |
| `PaymentsProcessPaymentRequest` | `src/AmazonBedrock/Models/PaymentsProcessPaymentRequest.cs` |
| `ProcessPaymentResponse` | `src/AmazonBedrock/Models/ProcessPaymentResponse.cs` |
| `ProcessPaymentError` | `src/AmazonBedrock/Errors/ProcessPaymentError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdatePaymentManager

- **Server group**: `DefaultAmazonBedrockBrowserProfilesApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePaymentManager(UpdatePaymentManagerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentManagerId`
- **Returns**: `UpdatePaymentManagerResponse`
- **Error**: `ApiException<UpdatePaymentManagerError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreControlValidationException([NotNullWhen(true)] out BedrockAgentcoreControlValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePaymentManagerRequest` | `src/AmazonBedrock/Requests/Payments/UpdatePaymentManagerRequest.cs` |
| `PaymentsManagersRequestUpdatePaymentManager` | `src/AmazonBedrock/Models/PaymentsManagersRequestUpdatePaymentManager.cs` |
| `UpdatePaymentManagerResponse` | `src/AmazonBedrock/Models/UpdatePaymentManagerResponse.cs` |
| `UpdatePaymentManagerError` | `src/AmazonBedrock/Errors/UpdatePaymentManagerError.cs` |
| `BedrockAgentcoreControlValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreControlValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

