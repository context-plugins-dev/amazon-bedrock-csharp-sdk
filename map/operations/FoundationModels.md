<!-- Generated file — do not edit; regenerated with the SDK. -->

# FoundationModels — operations

Accessor: `client.FoundationModels` · Source: `src/AmazonBedrock/Api/FoundationModels.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetFoundationModel

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetFoundationModel(GetFoundationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ModelIdentifier`
- **Returns**: `GetFoundationModelResponse`
- **Error**: `ApiException<GetFoundationModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFoundationModelRequest` | `src/AmazonBedrock/Requests/FoundationModels/GetFoundationModelRequest.cs` |
| `GetFoundationModelResponse` | `src/AmazonBedrock/Models/GetFoundationModelResponse.cs` |
| `GetFoundationModelError` | `src/AmazonBedrock/Errors/GetFoundationModelError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListFoundationModels

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFoundationModels(ListFoundationModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `byProvider` ← `ByProvider`, `byCustomizationType` ← `ByCustomizationType`, `byOutputModality` ← `ByOutputModality`, `byInferenceType` ← `ByInferenceType`
- **Returns**: `ListFoundationModelsResponse`
- **Error**: `ApiException<ListFoundationModelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFoundationModelsRequest` | `src/AmazonBedrock/Requests/FoundationModels/ListFoundationModelsRequest.cs` |
| `ByCustomizationType` | `src/AmazonBedrock/Models/Enums/ByCustomizationType.cs` |
| `ByOutputModality` | `src/AmazonBedrock/Models/Enums/ByOutputModality.cs` |
| `ByInferenceType` | `src/AmazonBedrock/Models/Enums/ByInferenceType.cs` |
| `ListFoundationModelsResponse` | `src/AmazonBedrock/Models/ListFoundationModelsResponse.cs` |
| `ListFoundationModelsError` | `src/AmazonBedrock/Errors/ListFoundationModelsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

