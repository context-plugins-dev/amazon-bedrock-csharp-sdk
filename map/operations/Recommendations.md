<!-- Generated file — do not edit; regenerated with the SDK. -->

# Recommendations — operations

Accessor: `client.Recommendations` · Source: `src/AmazonBedrock/Api/Recommendations.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRecommendation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRecommendation(DeleteRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecommendationId`
- **Returns**: `DeleteRecommendationResponse`
- **Error**: `ApiException<DeleteRecommendationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRecommendationRequest` | `src/AmazonBedrock/Requests/Recommendations/DeleteRecommendationRequest.cs` |
| `DeleteRecommendationResponse` | `src/AmazonBedrock/Models/DeleteRecommendationResponse.cs` |
| `DeleteRecommendationError` | `src/AmazonBedrock/Errors/DeleteRecommendationError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetRecommendation

- **Auth**: `options.Sigv4`
- **Signature**: `GetRecommendation(GetRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecommendationId`
- **Returns**: `GetRecommendationResponse`
- **Error**: `ApiException<GetRecommendationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecommendationRequest` | `src/AmazonBedrock/Requests/Recommendations/GetRecommendationRequest.cs` |
| `GetRecommendationResponse` | `src/AmazonBedrock/Models/GetRecommendationResponse.cs` |
| `GetRecommendationError` | `src/AmazonBedrock/Errors/GetRecommendationError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListRecommendations

- **Auth**: `options.Sigv4`
- **Signature**: `ListRecommendations(ListRecommendationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `status` ← `Status`
- **Returns**: `ListRecommendationsResponse`
- **Error**: `ApiException<ListRecommendationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecommendationsRequest` | `src/AmazonBedrock/Requests/Recommendations/ListRecommendationsRequest.cs` |
| `StatusListRecommendations` | `src/AmazonBedrock/Models/Enums/StatusListRecommendations.cs` |
| `ListRecommendationsResponse` | `src/AmazonBedrock/Models/ListRecommendationsResponse.cs` |
| `ListRecommendationsError` | `src/AmazonBedrock/Errors/ListRecommendationsError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### StartRecommendation

- **Auth**: `options.Sigv4`
- **Signature**: `StartRecommendation(StartRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartRecommendationResponse`
- **Error**: `ApiException<StartRecommendationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBedrockAgentcoreValidationException([NotNullWhen(true)] out BedrockAgentcoreValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartRecommendationRequest` | `src/AmazonBedrock/Requests/Recommendations/StartRecommendationRequest.cs` |
| `RecommendationsRequest` | `src/AmazonBedrock/Models/RecommendationsRequest.cs` |
| `StartRecommendationResponse` | `src/AmazonBedrock/Models/StartRecommendationResponse.cs` |
| `StartRecommendationError` | `src/AmazonBedrock/Errors/StartRecommendationError.cs` |
| `BedrockAgentcoreValidationException` | `src/AmazonBedrock/Models/BedrockAgentcoreValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

