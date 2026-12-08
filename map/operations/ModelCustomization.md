<!-- Generated file — do not edit; regenerated with the SDK. -->

# ModelCustomization — operations

Accessor: `client.ModelCustomization` · Source: `src/AmazonBedrock/Api/ModelCustomization.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomModelDeployment

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateCustomModelDeployment(CreateCustomModelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateCustomModelDeploymentResponse`
- **Error**: `ApiException<CreateCustomModelDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomModelDeploymentRequest` | `src/AmazonBedrock/Requests/ModelCustomization/CreateCustomModelDeploymentRequest.cs` |
| `ModelCustomizationCustomModelDeploymentsRequest` | `src/AmazonBedrock/Models/ModelCustomizationCustomModelDeploymentsRequest.cs` |
| `CreateCustomModelDeploymentResponse` | `src/AmazonBedrock/Models/CreateCustomModelDeploymentResponse.cs` |
| `CreateCustomModelDeploymentError` | `src/AmazonBedrock/Errors/CreateCustomModelDeploymentError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonBedrock/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### CreateModelCustomizationJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateModelCustomizationJob(CreateModelCustomizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateModelCustomizationJobResponse`
- **Error**: `ApiException<CreateModelCustomizationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateModelCustomizationJobRequest` | `src/AmazonBedrock/Requests/ModelCustomization/CreateModelCustomizationJobRequest.cs` |
| `ModelCustomizationJobsRequest` | `src/AmazonBedrock/Models/ModelCustomizationJobsRequest.cs` |
| `CreateModelCustomizationJobResponse` | `src/AmazonBedrock/Models/CreateModelCustomizationJobResponse.cs` |
| `CreateModelCustomizationJobError` | `src/AmazonBedrock/Errors/CreateModelCustomizationJobError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### DeleteCustomModelDeployment

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCustomModelDeployment(DeleteCustomModelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomModelDeploymentIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteCustomModelDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomModelDeploymentRequest` | `src/AmazonBedrock/Requests/ModelCustomization/DeleteCustomModelDeploymentRequest.cs` |
| `DeleteCustomModelDeploymentError` | `src/AmazonBedrock/Errors/DeleteCustomModelDeploymentError.cs` |
| `ConflictException` | `src/AmazonBedrock/Models/ConflictException.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetCustomModelDeployment

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCustomModelDeployment(GetCustomModelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomModelDeploymentIdentifier`
- **Returns**: `GetCustomModelDeploymentResponse`
- **Error**: `ApiException<GetCustomModelDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCustomModelDeploymentRequest` | `src/AmazonBedrock/Requests/ModelCustomization/GetCustomModelDeploymentRequest.cs` |
| `GetCustomModelDeploymentResponse` | `src/AmazonBedrock/Models/GetCustomModelDeploymentResponse.cs` |
| `GetCustomModelDeploymentError` | `src/AmazonBedrock/Errors/GetCustomModelDeploymentError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### GetModelCustomizationJob

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetModelCustomizationJob(GetModelCustomizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobIdentifier`
- **Returns**: `GetModelCustomizationJobResponse`
- **Error**: `ApiException<GetModelCustomizationJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetModelCustomizationJobRequest` | `src/AmazonBedrock/Requests/ModelCustomization/GetModelCustomizationJobRequest.cs` |
| `GetModelCustomizationJobResponse` | `src/AmazonBedrock/Models/GetModelCustomizationJobResponse.cs` |
| `GetModelCustomizationJobError` | `src/AmazonBedrock/Errors/GetModelCustomizationJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListCustomModelDeployments

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomModelDeployments(ListCustomModelDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `createdBefore` ← `CreatedBefore`, `createdAfter` ← `CreatedAfter`, `nameContains` ← `NameContains`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`, `statusEquals` ← `StatusEquals`, `modelArnEquals` ← `ModelArnEquals`
- **Returns**: `ListCustomModelDeploymentsResponse`
- **Error**: `ApiException<ListCustomModelDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomModelDeploymentsRequest` | `src/AmazonBedrock/Requests/ModelCustomization/ListCustomModelDeploymentsRequest.cs` |
| `SortBy` | `src/AmazonBedrock/Models/Enums/SortBy.cs` |
| `SortOrder` | `src/AmazonBedrock/Models/Enums/SortOrder.cs` |
| `StatusEqualsAmazonBedrockModelCustomizationApi` | `src/AmazonBedrock/Models/Enums/StatusEqualsAmazonBedrockModelCustomizationApi.cs` |
| `ListCustomModelDeploymentsResponse` | `src/AmazonBedrock/Models/ListCustomModelDeploymentsResponse.cs` |
| `ListCustomModelDeploymentsError` | `src/AmazonBedrock/Errors/ListCustomModelDeploymentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### ListModelCustomizationJobs

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListModelCustomizationJobs(ListModelCustomizationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `creationTimeAfter` ← `CreationTimeAfter`, `creationTimeBefore` ← `CreationTimeBefore`, `statusEquals` ← `StatusEquals`, `nameContains` ← `NameContains`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `sortBy` ← `SortBy`, `sortOrder` ← `SortOrder`
- **Returns**: `ListModelCustomizationJobsResponse`
- **Error**: `ApiException<ListModelCustomizationJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListModelCustomizationJobsRequest` | `src/AmazonBedrock/Requests/ModelCustomization/ListModelCustomizationJobsRequest.cs` |
| `StatusEqualsListModelCustomizationJobs` | `src/AmazonBedrock/Models/Enums/StatusEqualsListModelCustomizationJobs.cs` |
| `SortBy` | `src/AmazonBedrock/Models/Enums/SortBy.cs` |
| `SortOrder` | `src/AmazonBedrock/Models/Enums/SortOrder.cs` |
| `ListModelCustomizationJobsResponse` | `src/AmazonBedrock/Models/ListModelCustomizationJobsResponse.cs` |
| `ListModelCustomizationJobsError` | `src/AmazonBedrock/Errors/ListModelCustomizationJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

### UpdateCustomModelDeployment

- **Server group**: `DefaultAmazonBedrockAdvancedPromptOptimizationJobsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCustomModelDeployment(UpdateCustomModelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomModelDeploymentIdentifier`
- **Returns**: `UpdateCustomModelDeploymentResponse`
- **Error**: `ApiException<UpdateCustomModelDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCustomModelDeploymentRequest` | `src/AmazonBedrock/Requests/ModelCustomization/UpdateCustomModelDeploymentRequest.cs` |
| `ModelCustomizationCustomModelDeploymentsRequestUpdateCustomModelDeployment` | `src/AmazonBedrock/Models/ModelCustomizationCustomModelDeploymentsRequestUpdateCustomModelDeployment.cs` |
| `UpdateCustomModelDeploymentResponse` | `src/AmazonBedrock/Models/UpdateCustomModelDeploymentResponse.cs` |
| `UpdateCustomModelDeploymentError` | `src/AmazonBedrock/Errors/UpdateCustomModelDeploymentError.cs` |
| `ValidationExceptionModel` | `src/AmazonBedrock/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonBedrock/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonBedrock/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonBedrock/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonBedrock/Models/InternalServerException.cs` |

