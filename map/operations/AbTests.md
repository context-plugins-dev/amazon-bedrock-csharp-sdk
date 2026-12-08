<!-- Generated file — do not edit; regenerated with the SDK. -->

# AbTests — operations

Accessor: `client.AbTests` · Source: `src/AmazonBedrock/Api/AbTests.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAbTest

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAbTest(CreateAbTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAbTestResponse`
- **Error**: `ApiException<CreateAbTestError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAbTestRequest` | `src/AmazonBedrock/Requests/AbTests/CreateAbTestRequest.cs` |
| `AbTestsRequest` | `src/AmazonBedrock/Models/AbTestsRequest.cs` |
| `CreateAbTestResponse` | `src/AmazonBedrock/Models/CreateAbTestResponse.cs` |
| `CreateAbTestError` | `src/AmazonBedrock/Errors/CreateAbTestError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteAbTest

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAbTest(DeleteAbTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AbTestId`
- **Returns**: `DeleteAbTestResponse`
- **Error**: `ApiException<DeleteAbTestError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAbTestRequest` | `src/AmazonBedrock/Requests/AbTests/DeleteAbTestRequest.cs` |
| `DeleteAbTestResponse` | `src/AmazonBedrock/Models/DeleteAbTestResponse.cs` |
| `DeleteAbTestError` | `src/AmazonBedrock/Errors/DeleteAbTestError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetAbTest

- **Auth**: `options.Sigv4`
- **Signature**: `GetAbTest(GetAbTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AbTestId`
- **Returns**: `GetAbTestResponse`
- **Error**: `ApiException<GetAbTestError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAbTestRequest` | `src/AmazonBedrock/Requests/AbTests/GetAbTestRequest.cs` |
| `GetAbTestResponse` | `src/AmazonBedrock/Models/GetAbTestResponse.cs` |
| `GetAbTestError` | `src/AmazonBedrock/Errors/GetAbTestError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListAbTests

- **Auth**: `options.Sigv4`
- **Signature**: `ListAbTests(ListAbTestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAbTestsResponse`
- **Error**: `ApiException<ListAbTestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAbTestsRequest` | `src/AmazonBedrock/Requests/AbTests/ListAbTestsRequest.cs` |
| `ListAbTestsResponse` | `src/AmazonBedrock/Models/ListAbTestsResponse.cs` |
| `ListAbTestsError` | `src/AmazonBedrock/Errors/ListAbTestsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateAbTest

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAbTest(UpdateAbTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AbTestId`
- **Returns**: `UpdateAbTestResponse`
- **Error**: `ApiException<UpdateAbTestError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAbTestRequest` | `src/AmazonBedrock/Requests/AbTests/UpdateAbTestRequest.cs` |
| `AbTestsRequestUpdateAbTest` | `src/AmazonBedrock/Models/AbTestsRequestUpdateAbTest.cs` |
| `UpdateAbTestResponse` | `src/AmazonBedrock/Models/UpdateAbTestResponse.cs` |
| `UpdateAbTestError` | `src/AmazonBedrock/Errors/UpdateAbTestError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `UnauthorizedException` | `src/AmazonBedrock/Models/UnauthorizedException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

