# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonBedrockClient](src/AmazonBedrock/AmazonBedrockClient.cs)

## AbTests

> Source: [AbTests](src/AmazonBedrock/Api/AbTests.cs)

<details>
<summary><code>Task&lt;CreateAbTestResponse&gt; CreateAbTest(CreateAbTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an A/B test for comparing agent configurations. A/B tests split traffic between a control variant and a treatment variant through a gateway, then evaluate performance using online evaluation configurations to determine which variant performs better.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AbTests.CreateAbTest(new CreateAbTestRequest());
    // TODO: Handle 'response' of type CreateAbTestResponse
}
catch (ApiException<CreateAbTestError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAbTestRequest](src/AmazonBedrock/Requests/AbTests/CreateAbTestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAbTestResponse](src/AmazonBedrock/Models/CreateAbTestResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateAbTestError](src/AmazonBedrock/Errors/CreateAbTestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAbTestResponse&gt; DeleteAbTest(DeleteAbTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an A/B test and its associated gateway rules.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AbTests.DeleteAbTest(new DeleteAbTestRequest { AbTestId = "some example string" });
    // TODO: Handle 'response' of type DeleteAbTestResponse
}
catch (ApiException<DeleteAbTestError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAbTestRequest](src/AmazonBedrock/Requests/AbTests/DeleteAbTestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAbTestResponse](src/AmazonBedrock/Models/DeleteAbTestResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteAbTestError](src/AmazonBedrock/Errors/DeleteAbTestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAbTestResponse&gt; GetAbTest(GetAbTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about an A/B test, including its configuration, status, and statistical results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AbTests.GetAbTest(new GetAbTestRequest { AbTestId = "some example string" });
    // TODO: Handle 'response' of type GetAbTestResponse
}
catch (ApiException<GetAbTestError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAbTestRequest](src/AmazonBedrock/Requests/AbTests/GetAbTestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAbTestResponse](src/AmazonBedrock/Models/GetAbTestResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAbTestError](src/AmazonBedrock/Errors/GetAbTestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAbTestsResponse&gt; ListAbTests(ListAbTestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all A/B tests in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AbTests.ListAbTests(new ListAbTestsRequest());
    // TODO: Handle 'response' of type ListAbTestsResponse
}
catch (ApiException<ListAbTestsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAbTestsRequest](src/AmazonBedrock/Requests/AbTests/ListAbTestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAbTestsResponse](src/AmazonBedrock/Models/ListAbTestsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAbTestsError](src/AmazonBedrock/Errors/ListAbTestsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAbTestResponse&gt; UpdateAbTest(UpdateAbTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an A/B test's configuration, including variants, traffic allocation, evaluation settings, or execution status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AbTests.UpdateAbTest(new UpdateAbTestRequest { AbTestId = "some example string" });
    // TODO: Handle 'response' of type UpdateAbTestResponse
}
catch (ApiException<UpdateAbTestError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAbTestRequest](src/AmazonBedrock/Requests/AbTests/UpdateAbTestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAbTestResponse](src/AmazonBedrock/Models/UpdateAbTestResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateAbTestError](src/AmazonBedrock/Errors/UpdateAbTestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Actiongroups

> Source: [Actiongroups](src/AmazonBedrock/Api/Actiongroups.cs)

<details>
<summary><code>Task&lt;CreateAgentActionGroupResponse&gt; CreateAgentActionGroup(CreateAgentActionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an action group for an agent. An action group represents the actions that an agent can carry out for the customer by defining the APIs that an agent can call and the logic for calling them. To allow your agent to request the user for additional information when trying to complete a task, add an action group with the parentActionGroupSignature field set to AMAZON.UserInput. To allow your agent to generate, run, and troubleshoot code when trying to complete a task, add an action group with the parentActionGroupSignature field set to AMAZON.CodeInterpreter. You must leave the description, apiSchema, and actionGroupExecutor fields blank for this action group. During orchestration, if your agent determines that it needs to invoke an API in an action group, but doesn't have enough information to complete the API request, it will invoke this action group instead and return an Observation reprompting the user for more information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actiongroups.CreateAgentActionGroup(new CreateAgentActionGroupRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
    });
    // TODO: Handle 'response' of type CreateAgentActionGroupResponse
}
catch (ApiException<CreateAgentActionGroupError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAgentActionGroupRequest](src/AmazonBedrock/Requests/Actiongroups/CreateAgentActionGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAgentActionGroupResponse](src/AmazonBedrock/Models/CreateAgentActionGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateAgentActionGroupError](src/AmazonBedrock/Errors/CreateAgentActionGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAgentActionGroup(DeleteAgentActionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an action group in an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actiongroups.DeleteAgentActionGroup(new DeleteAgentActionGroupRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
        ActionGroupId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAgentActionGroupError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAgentActionGroupRequest](src/AmazonBedrock/Requests/Actiongroups/DeleteAgentActionGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteAgentActionGroupError](src/AmazonBedrock/Errors/DeleteAgentActionGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAgentActionGroupResponse&gt; GetAgentActionGroup(GetAgentActionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an action group for an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actiongroups.GetAgentActionGroup(new GetAgentActionGroupRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
        ActionGroupId = "some example string",
    });
    // TODO: Handle 'response' of type GetAgentActionGroupResponse
}
catch (ApiException<GetAgentActionGroupError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentActionGroupRequest](src/AmazonBedrock/Requests/Actiongroups/GetAgentActionGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentActionGroupResponse](src/AmazonBedrock/Models/GetAgentActionGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAgentActionGroupError](src/AmazonBedrock/Errors/GetAgentActionGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAgentActionGroupsResponse&gt; ListAgentActionGroups(ListAgentActionGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the action groups for an agent and information about each one.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actiongroups.ListAgentActionGroups(new ListAgentActionGroupsRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
    });
    // TODO: Handle 'response' of type ListAgentActionGroupsResponse
}
catch (ApiException<ListAgentActionGroupsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAgentActionGroupsRequest](src/AmazonBedrock/Requests/Actiongroups/ListAgentActionGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAgentActionGroupsResponse](src/AmazonBedrock/Models/ListAgentActionGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAgentActionGroupsError](src/AmazonBedrock/Errors/ListAgentActionGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAgentActionGroupResponse&gt; UpdateAgentActionGroup(UpdateAgentActionGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration for an action group for an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Actiongroups.UpdateAgentActionGroup(new UpdateAgentActionGroupRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
        ActionGroupId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAgentActionGroupResponse
}
catch (ApiException<UpdateAgentActionGroupError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAgentActionGroupRequest](src/AmazonBedrock/Requests/Actiongroups/UpdateAgentActionGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAgentActionGroupResponse](src/AmazonBedrock/Models/UpdateAgentActionGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateAgentActionGroupError](src/AmazonBedrock/Errors/UpdateAgentActionGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AdvancedPromptOptimizationJobs

> Source: [AdvancedPromptOptimizationJobs](src/AmazonBedrock/Api/AdvancedPromptOptimizationJobs.cs)

<details>
<summary><code>Task&lt;BatchDeleteAdvancedPromptOptimizationJobResponse&gt; BatchDeleteAdvancedPromptOptimizationJob(BatchDeleteAdvancedPromptOptimizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes one or more advanced prompt optimization jobs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AdvancedPromptOptimizationJobs.BatchDeleteAdvancedPromptOptimizationJob(
        new BatchDeleteAdvancedPromptOptimizationJobRequest());
    // TODO: Handle 'response' of type BatchDeleteAdvancedPromptOptimizationJobResponse
}
catch (ApiException<BatchDeleteAdvancedPromptOptimizationJobApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteAdvancedPromptOptimizationJobRequest](src/AmazonBedrock/Requests/AdvancedPromptOptimizationJobs/BatchDeleteAdvancedPromptOptimizationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDeleteAdvancedPromptOptimizationJobResponse](src/AmazonBedrock/Models/BatchDeleteAdvancedPromptOptimizationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteAdvancedPromptOptimizationJobApiError](src/AmazonBedrock/Errors/BatchDeleteAdvancedPromptOptimizationJobApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateAdvancedPromptOptimizationJobResponse&gt; CreateAdvancedPromptOptimizationJob(CreateAdvancedPromptOptimizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an advanced prompt optimization job. The job optimizes your prompt templates for specific models using your evaluation dataset and criteria.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AdvancedPromptOptimizationJobs.CreateAdvancedPromptOptimizationJob(
        new CreateAdvancedPromptOptimizationJobRequest());
    // TODO: Handle 'response' of type CreateAdvancedPromptOptimizationJobResponse
}
catch (ApiException<CreateAdvancedPromptOptimizationJobError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAdvancedPromptOptimizationJobRequest](src/AmazonBedrock/Requests/AdvancedPromptOptimizationJobs/CreateAdvancedPromptOptimizationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAdvancedPromptOptimizationJobResponse](src/AmazonBedrock/Models/CreateAdvancedPromptOptimizationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateAdvancedPromptOptimizationJobError](src/AmazonBedrock/Errors/CreateAdvancedPromptOptimizationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAdvancedPromptOptimizationJobResponse&gt; GetAdvancedPromptOptimizationJob(GetAdvancedPromptOptimizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an advanced prompt optimization job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AdvancedPromptOptimizationJobs.GetAdvancedPromptOptimizationJob(
        new GetAdvancedPromptOptimizationJobRequest { JobIdentifier = "some example string" });
    // TODO: Handle 'response' of type GetAdvancedPromptOptimizationJobResponse
}
catch (ApiException<GetAdvancedPromptOptimizationJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAdvancedPromptOptimizationJobRequest](src/AmazonBedrock/Requests/AdvancedPromptOptimizationJobs/GetAdvancedPromptOptimizationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAdvancedPromptOptimizationJobResponse](src/AmazonBedrock/Models/GetAdvancedPromptOptimizationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAdvancedPromptOptimizationJobError](src/AmazonBedrock/Errors/GetAdvancedPromptOptimizationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAdvancedPromptOptimizationJobsResponse&gt; ListAdvancedPromptOptimizationJobs(ListAdvancedPromptOptimizationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the advanced prompt optimization jobs in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AdvancedPromptOptimizationJobs.ListAdvancedPromptOptimizationJobs(
        new ListAdvancedPromptOptimizationJobsRequest());
    // TODO: Handle 'response' of type ListAdvancedPromptOptimizationJobsResponse
}
catch (ApiException<ListAdvancedPromptOptimizationJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAdvancedPromptOptimizationJobsRequest](src/AmazonBedrock/Requests/AdvancedPromptOptimizationJobs/ListAdvancedPromptOptimizationJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAdvancedPromptOptimizationJobsResponse](src/AmazonBedrock/Models/ListAdvancedPromptOptimizationJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAdvancedPromptOptimizationJobsError](src/AmazonBedrock/Errors/ListAdvancedPromptOptimizationJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Agentaliases

> Source: [Agentaliases](src/AmazonBedrock/Api/Agentaliases.cs)

<details>
<summary><code>Task&lt;CreateAgentAliasResponse&gt; CreateAgentAlias(CreateAgentAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an alias of an agent that can be used to deploy the agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentaliases.CreateAgentAlias(new CreateAgentAliasRequest
    {
        AgentId = "some example string",
    });
    // TODO: Handle 'response' of type CreateAgentAliasResponse
}
catch (ApiException<CreateAgentAliasError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAgentAliasRequest](src/AmazonBedrock/Requests/Agentaliases/CreateAgentAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAgentAliasResponse](src/AmazonBedrock/Models/CreateAgentAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateAgentAliasError](src/AmazonBedrock/Errors/CreateAgentAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAgentAliasResponse&gt; DeleteAgentAlias(DeleteAgentAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an alias of an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentaliases.DeleteAgentAlias(new DeleteAgentAliasRequest
    {
        AgentId = "some example string",
        AgentAliasId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAgentAliasResponse
}
catch (ApiException<DeleteAgentAliasError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAgentAliasRequest](src/AmazonBedrock/Requests/Agentaliases/DeleteAgentAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAgentAliasResponse](src/AmazonBedrock/Models/DeleteAgentAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteAgentAliasError](src/AmazonBedrock/Errors/DeleteAgentAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAgentAliasResponse&gt; GetAgentAlias(GetAgentAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an alias of an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentaliases.GetAgentAlias(new GetAgentAliasRequest
    {
        AgentId = "some example string",
        AgentAliasId = "some example string",
    });
    // TODO: Handle 'response' of type GetAgentAliasResponse
}
catch (ApiException<GetAgentAliasError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentAliasRequest](src/AmazonBedrock/Requests/Agentaliases/GetAgentAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentAliasResponse](src/AmazonBedrock/Models/GetAgentAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAgentAliasError](src/AmazonBedrock/Errors/GetAgentAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAgentAliasesResponse&gt; ListAgentAliases(ListAgentAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the aliases of an agent and information about each one.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentaliases.ListAgentAliases(new ListAgentAliasesRequest
    {
        AgentId = "some example string",
    });
    // TODO: Handle 'response' of type ListAgentAliasesResponse
}
catch (ApiException<ListAgentAliasesError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAgentAliasesRequest](src/AmazonBedrock/Requests/Agentaliases/ListAgentAliasesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAgentAliasesResponse](src/AmazonBedrock/Models/ListAgentAliasesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAgentAliasesError](src/AmazonBedrock/Errors/ListAgentAliasesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAgentAliasResponse&gt; UpdateAgentAlias(UpdateAgentAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates configurations for an alias of an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentaliases.UpdateAgentAlias(new UpdateAgentAliasRequest
    {
        AgentId = "some example string",
        AgentAliasId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAgentAliasResponse
}
catch (ApiException<UpdateAgentAliasError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAgentAliasRequest](src/AmazonBedrock/Requests/Agentaliases/UpdateAgentAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAgentAliasResponse](src/AmazonBedrock/Models/UpdateAgentAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateAgentAliasError](src/AmazonBedrock/Errors/UpdateAgentAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Agentcollaborators

> Source: [Agentcollaborators](src/AmazonBedrock/Api/Agentcollaborators.cs)

<details>
<summary><code>Task&lt;AssociateAgentCollaboratorResponse&gt; AssociateAgentCollaborator(AssociateAgentCollaboratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Makes an agent a collaborator for another agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentcollaborators.AssociateAgentCollaborator(new AssociateAgentCollaboratorRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
    });
    // TODO: Handle 'response' of type AssociateAgentCollaboratorResponse
}
catch (ApiException<AssociateAgentCollaboratorError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateAgentCollaboratorRequest](src/AmazonBedrock/Requests/Agentcollaborators/AssociateAgentCollaboratorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateAgentCollaboratorResponse](src/AmazonBedrock/Models/AssociateAgentCollaboratorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[AssociateAgentCollaboratorError](src/AmazonBedrock/Errors/AssociateAgentCollaboratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateAgentCollaborator(DisassociateAgentCollaboratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates an agent collaborator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentcollaborators.DisassociateAgentCollaborator(
        new DisassociateAgentCollaboratorRequest
        {
            AgentId = "some example string",
            AgentVersion = "some example string",
            CollaboratorId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateAgentCollaboratorError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateAgentCollaboratorRequest](src/AmazonBedrock/Requests/Agentcollaborators/DisassociateAgentCollaboratorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DisassociateAgentCollaboratorError](src/AmazonBedrock/Errors/DisassociateAgentCollaboratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAgentCollaboratorResponse&gt; GetAgentCollaborator(GetAgentCollaboratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an agent's collaborator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentcollaborators.GetAgentCollaborator(new GetAgentCollaboratorRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
        CollaboratorId = "some example string",
    });
    // TODO: Handle 'response' of type GetAgentCollaboratorResponse
}
catch (ApiException<GetAgentCollaboratorError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentCollaboratorRequest](src/AmazonBedrock/Requests/Agentcollaborators/GetAgentCollaboratorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentCollaboratorResponse](src/AmazonBedrock/Models/GetAgentCollaboratorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAgentCollaboratorError](src/AmazonBedrock/Errors/GetAgentCollaboratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAgentCollaboratorsResponse&gt; ListAgentCollaborators(ListAgentCollaboratorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a list of an agent's collaborators.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentcollaborators.ListAgentCollaborators(new ListAgentCollaboratorsRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
    });
    // TODO: Handle 'response' of type ListAgentCollaboratorsResponse
}
catch (ApiException<ListAgentCollaboratorsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAgentCollaboratorsRequest](src/AmazonBedrock/Requests/Agentcollaborators/ListAgentCollaboratorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAgentCollaboratorsResponse](src/AmazonBedrock/Models/ListAgentCollaboratorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAgentCollaboratorsError](src/AmazonBedrock/Errors/ListAgentCollaboratorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAgentCollaboratorResponse&gt; UpdateAgentCollaborator(UpdateAgentCollaboratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an agent's collaborator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentcollaborators.UpdateAgentCollaborator(new UpdateAgentCollaboratorRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
        CollaboratorId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAgentCollaboratorResponse
}
catch (ApiException<UpdateAgentCollaboratorError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAgentCollaboratorRequest](src/AmazonBedrock/Requests/Agentcollaborators/UpdateAgentCollaboratorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAgentCollaboratorResponse](src/AmazonBedrock/Models/UpdateAgentCollaboratorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateAgentCollaboratorError](src/AmazonBedrock/Errors/UpdateAgentCollaboratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Agents

> Source: [Agents](src/AmazonBedrock/Api/Agents.cs)

<details>
<summary><code>Task&lt;CreateAgentResponse&gt; CreateAgent(CreateAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Bedrock Agents (now Amazon Bedrock Agents Classic) is no longer open to new customers. For capabilities similar to Bedrock Agents Classic, explore Amazon Bedrock AgentCore. Existing customers can continue to use the service as normal. For more information, see Amazon Bedrock Agents Classic availability change. Creates an agent that orchestrates interactions between foundation models, data sources, software applications, user conversations, and APIs to carry out tasks to help customers. Specify the following fields for security purposes. agentResourceRoleArn – The Amazon Resource Name (ARN) of the role with permissions to invoke API operations on an agent. (Optional) customerEncryptionKeyArn – The Amazon Resource Name (ARN) of a KMS key to encrypt the creation of the agent. (Optional) idleSessionTTLinSeconds – Specify the number of seconds for which the agent should maintain session information. After this time expires, the subsequent InvokeAgent request begins a new session. To enable your agent to retain conversational context across multiple sessions, include a memoryConfiguration object. For more information, see Configure memory. To override the default prompt behavior f

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agents.CreateAgent(new CreateAgentRequest());
    // TODO: Handle 'response' of type CreateAgentResponse
}
catch (ApiException<CreateAgentError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAgentRequest](src/AmazonBedrock/Requests/Agents/CreateAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAgentResponse](src/AmazonBedrock/Models/CreateAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateAgentError](src/AmazonBedrock/Errors/CreateAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAgentResponse&gt; DeleteAgent(DeleteAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agents.DeleteAgent(new DeleteAgentRequest { AgentId = "some example string" });
    // TODO: Handle 'response' of type DeleteAgentResponse
}
catch (ApiException<DeleteAgentError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAgentRequest](src/AmazonBedrock/Requests/Agents/DeleteAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAgentResponse](src/AmazonBedrock/Models/DeleteAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteAgentError](src/AmazonBedrock/Errors/DeleteAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAgentResponse&gt; GetAgent(GetAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agents.GetAgent(new GetAgentRequest { AgentId = "some example string" });
    // TODO: Handle 'response' of type GetAgentResponse
}
catch (ApiException<GetAgentError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentRequest](src/AmazonBedrock/Requests/Agents/GetAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentResponse](src/AmazonBedrock/Models/GetAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAgentError](src/AmazonBedrock/Errors/GetAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeInlineAgentResponse&gt; InvokeInlineAgent(InvokeInlineAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invokes an inline Amazon Bedrock agent using the configurations you provide with the request. Specify the following fields for security purposes. (Optional) customerEncryptionKeyArn – The Amazon Resource Name (ARN) of a KMS key to encrypt the creation of the agent. (Optional) idleSessionTTLinSeconds – Specify the number of seconds for which the agent should maintain session information. After this time expires, the subsequent InvokeInlineAgent request begins a new session. To override the default prompt behavior for agent orchestration and to use advanced prompts, include a promptOverrideConfiguration object. For more information, see Advanced prompts. The agent instructions will not be honored if your agent has only one knowledge base, uses default prompts, has no action group, and user input is disabled.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agents.InvokeInlineAgent(new InvokeInlineAgentRequest
    {
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type InvokeInlineAgentResponse
}
catch (ApiException<InvokeInlineAgentError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeInlineAgentRequest](src/AmazonBedrock/Requests/Agents/InvokeInlineAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeInlineAgentResponse](src/AmazonBedrock/Models/InvokeInlineAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeInlineAgentError](src/AmazonBedrock/Errors/InvokeInlineAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAgentsResponse&gt; ListAgents(ListAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the agents belonging to an account and information about each agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agents.ListAgents(new ListAgentsRequest());
    // TODO: Handle 'response' of type ListAgentsResponse
}
catch (ApiException<ListAgentsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAgentsRequest](src/AmazonBedrock/Requests/Agents/ListAgentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAgentsResponse](src/AmazonBedrock/Models/ListAgentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAgentsError](src/AmazonBedrock/Errors/ListAgentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PrepareAgentResponse&gt; PrepareAgent(PrepareAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a DRAFT version of the agent that can be used for internal testing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agents.PrepareAgent(new PrepareAgentRequest { AgentId = "some example string" });
    // TODO: Handle 'response' of type PrepareAgentResponse
}
catch (ApiException<PrepareAgentError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PrepareAgentRequest](src/AmazonBedrock/Requests/Agents/PrepareAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PrepareAgentResponse](src/AmazonBedrock/Models/PrepareAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[PrepareAgentError](src/AmazonBedrock/Errors/PrepareAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAgentResponse&gt; UpdateAgent(UpdateAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agents.UpdateAgent(new UpdateAgentRequest { AgentId = "some example string" });
    // TODO: Handle 'response' of type UpdateAgentResponse
}
catch (ApiException<UpdateAgentError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAgentRequest](src/AmazonBedrock/Requests/Agents/UpdateAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAgentResponse](src/AmazonBedrock/Models/UpdateAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateAgentError](src/AmazonBedrock/Errors/UpdateAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Agentversions

> Source: [Agentversions](src/AmazonBedrock/Api/Agentversions.cs)

<details>
<summary><code>Task&lt;DeleteAgentVersionResponse&gt; DeleteAgentVersion(DeleteAgentVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a version of an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentversions.DeleteAgentVersion(new DeleteAgentVersionRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAgentVersionResponse
}
catch (ApiException<DeleteAgentVersionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAgentVersionRequest](src/AmazonBedrock/Requests/Agentversions/DeleteAgentVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAgentVersionResponse](src/AmazonBedrock/Models/DeleteAgentVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteAgentVersionError](src/AmazonBedrock/Errors/DeleteAgentVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAgentVersionResponse&gt; GetAgentVersion(GetAgentVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets details about a version of an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentversions.GetAgentVersion(new GetAgentVersionRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
    });
    // TODO: Handle 'response' of type GetAgentVersionResponse
}
catch (ApiException<GetAgentVersionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentVersionRequest](src/AmazonBedrock/Requests/Agentversions/GetAgentVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentVersionResponse](src/AmazonBedrock/Models/GetAgentVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAgentVersionError](src/AmazonBedrock/Errors/GetAgentVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAgentVersionsResponse&gt; ListAgentVersions(ListAgentVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of an agent and information about each version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Agentversions.ListAgentVersions(new ListAgentVersionsRequest
    {
        AgentId = "some example string",
    });
    // TODO: Handle 'response' of type ListAgentVersionsResponse
}
catch (ApiException<ListAgentVersionsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAgentVersionsRequest](src/AmazonBedrock/Requests/Agentversions/ListAgentVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAgentVersionsResponse](src/AmazonBedrock/Models/ListAgentVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAgentVersionsError](src/AmazonBedrock/Errors/ListAgentVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Aliases

> Source: [Aliases](src/AmazonBedrock/Api/Aliases.cs)

<details>
<summary><code>Task&lt;CreateFlowAliasResponse&gt; CreateFlowAlias(CreateFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an alias of a flow for deployment. For more information, see Deploy a flow in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Aliases.CreateFlowAlias(new CreateFlowAliasRequest
    {
        FlowIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateFlowAliasResponse
}
catch (ApiException<CreateFlowAliasError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFlowAliasRequest](src/AmazonBedrock/Requests/Aliases/CreateFlowAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFlowAliasResponse](src/AmazonBedrock/Models/CreateFlowAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateFlowAliasError](src/AmazonBedrock/Errors/CreateFlowAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteFlowAliasResponse&gt; DeleteFlowAlias(DeleteFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an alias of a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Aliases.DeleteFlowAlias(new DeleteFlowAliasRequest
    {
        FlowIdentifier = "some example string",
        AliasIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type DeleteFlowAliasResponse
}
catch (ApiException<DeleteFlowAliasError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFlowAliasRequest](src/AmazonBedrock/Requests/Aliases/DeleteFlowAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteFlowAliasResponse](src/AmazonBedrock/Models/DeleteFlowAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteFlowAliasError](src/AmazonBedrock/Errors/DeleteFlowAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFlowAliasResponse&gt; GetFlowAlias(GetFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a flow. For more information, see Deploy a flow in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Aliases.GetFlowAlias(new GetFlowAliasRequest
    {
        FlowIdentifier = "some example string",
        AliasIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetFlowAliasResponse
}
catch (ApiException<GetFlowAliasError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFlowAliasRequest](src/AmazonBedrock/Requests/Aliases/GetFlowAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFlowAliasResponse](src/AmazonBedrock/Models/GetFlowAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetFlowAliasError](src/AmazonBedrock/Errors/GetFlowAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeFlowResponse&gt; InvokeFlow(InvokeFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invokes an alias of a flow to run the inputs that you specify and return the output of each node as a stream. If there's an error, the error is returned. For more information, see Test a flow in Amazon Bedrock in the Amazon Bedrock User Guide. The CLI doesn't support streaming operations in Amazon Bedrock, including InvokeFlow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Aliases.InvokeFlow(new InvokeFlowRequest
    {
        FlowIdentifier = "some example string",
        FlowAliasIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type InvokeFlowResponse
}
catch (ApiException<InvokeFlowError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeFlowRequest](src/AmazonBedrock/Requests/Aliases/InvokeFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeFlowResponse](src/AmazonBedrock/Models/InvokeFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeFlowError](src/AmazonBedrock/Errors/InvokeFlowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFlowAliasesResponse&gt; ListFlowAliases(ListFlowAliasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of aliases for a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Aliases.ListFlowAliases(new ListFlowAliasesRequest
    {
        FlowIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListFlowAliasesResponse
}
catch (ApiException<ListFlowAliasesError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFlowAliasesRequest](src/AmazonBedrock/Requests/Aliases/ListFlowAliasesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFlowAliasesResponse](src/AmazonBedrock/Models/ListFlowAliasesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListFlowAliasesError](src/AmazonBedrock/Errors/ListFlowAliasesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowAliasResponse&gt; UpdateFlowAlias(UpdateFlowAliasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the alias of a flow. Include both fields that you want to keep and ones that you want to change. For more information, see Deploy a flow in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Aliases.UpdateFlowAlias(new UpdateFlowAliasRequest
    {
        FlowIdentifier = "some example string",
        AliasIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateFlowAliasResponse
}
catch (ApiException<UpdateFlowAliasError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFlowAliasRequest](src/AmazonBedrock/Requests/Aliases/UpdateFlowAliasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowAliasResponse](src/AmazonBedrock/Models/UpdateFlowAliasResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowAliasError](src/AmazonBedrock/Errors/UpdateFlowAliasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AsyncInvoke

> Source: [AsyncInvoke](src/AmazonBedrock/Api/AsyncInvoke.cs)

<details>
<summary><code>Task&lt;GetAsyncInvokeResponse&gt; GetAsyncInvoke(GetAsyncInvokeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve information about an asynchronous invocation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AsyncInvoke.GetAsyncInvoke(new GetAsyncInvokeRequest
    {
        InvocationArn = "some example string",
    });
    // TODO: Handle 'response' of type GetAsyncInvokeResponse
}
catch (ApiException<GetAsyncInvokeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAsyncInvokeRequest](src/AmazonBedrock/Requests/AsyncInvoke/GetAsyncInvokeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAsyncInvokeResponse](src/AmazonBedrock/Models/GetAsyncInvokeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAsyncInvokeError](src/AmazonBedrock/Errors/GetAsyncInvokeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAsyncInvokesResponse&gt; ListAsyncInvokes(ListAsyncInvokesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists asynchronous invocations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AsyncInvoke.ListAsyncInvokes(new ListAsyncInvokesRequest());
    // TODO: Handle 'response' of type ListAsyncInvokesResponse
}
catch (ApiException<ListAsyncInvokesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAsyncInvokesRequest](src/AmazonBedrock/Requests/AsyncInvoke/ListAsyncInvokesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAsyncInvokesResponse](src/AmazonBedrock/Models/ListAsyncInvokesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAsyncInvokesError](src/AmazonBedrock/Errors/ListAsyncInvokesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartAsyncInvokeResponse&gt; StartAsyncInvoke(StartAsyncInvokeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an asynchronous invocation. This operation requires permission for the bedrock:InvokeModel action. To deny all inference access to resources that you specify in the modelId field, you need to deny access to the bedrock:InvokeModel and bedrock:InvokeModelWithResponseStream actions. Doing this also denies access to the resource through the Converse API actions (Converse and ConverseStream). For more information see Deny access for inference on specific models.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AsyncInvoke.StartAsyncInvoke(new StartAsyncInvokeRequest());
    // TODO: Handle 'response' of type StartAsyncInvokeResponse
}
catch (ApiException<StartAsyncInvokeError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartAsyncInvokeRequest](src/AmazonBedrock/Requests/AsyncInvoke/StartAsyncInvokeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartAsyncInvokeResponse](src/AmazonBedrock/Models/StartAsyncInvokeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StartAsyncInvokeError](src/AmazonBedrock/Errors/StartAsyncInvokeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AutomatedReasoningPolicies

> Source: [AutomatedReasoningPolicies](src/AmazonBedrock/Api/AutomatedReasoningPolicies.cs)

<details>
<summary><code>Task&lt;CreateAutomatedReasoningPolicyResponse&gt; CreateAutomatedReasoningPolicy(CreateAutomatedReasoningPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Automated Reasoning policy for Amazon Bedrock Guardrails. Automated Reasoning policies use mathematical techniques to detect hallucinations, suggest corrections, and highlight unstated assumptions in the responses of your GenAI application. To create a policy, you upload a source document that describes the rules that you're encoding. Automated Reasoning extracts important concepts from the source document that will become variables in the policy and infers policy rules.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AutomatedReasoningPolicies.CreateAutomatedReasoningPolicy(
        new CreateAutomatedReasoningPolicyRequest());
    // TODO: Handle 'response' of type CreateAutomatedReasoningPolicyResponse
}
catch (ApiException<CreateAutomatedReasoningPolicyError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAutomatedReasoningPolicyRequest](src/AmazonBedrock/Requests/AutomatedReasoningPolicies/CreateAutomatedReasoningPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAutomatedReasoningPolicyResponse](src/AmazonBedrock/Models/CreateAutomatedReasoningPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateAutomatedReasoningPolicyError](src/AmazonBedrock/Errors/CreateAutomatedReasoningPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAutomatedReasoningPolicy(DeleteAutomatedReasoningPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Automated Reasoning policy or policy version. This operation is idempotent. If you delete a policy more than once, each call succeeds. Deleting a policy removes it permanently and cannot be undone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AutomatedReasoningPolicies.DeleteAutomatedReasoningPolicy(
        new DeleteAutomatedReasoningPolicyRequest { PolicyArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAutomatedReasoningPolicyError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAutomatedReasoningPolicyRequest](src/AmazonBedrock/Requests/AutomatedReasoningPolicies/DeleteAutomatedReasoningPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteAutomatedReasoningPolicyError](src/AmazonBedrock/Errors/DeleteAutomatedReasoningPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAutomatedReasoningPolicyResponse&gt; GetAutomatedReasoningPolicy(GetAutomatedReasoningPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about an Automated Reasoning policy or policy version. Returns information including the policy definition, metadata, and timestamps.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AutomatedReasoningPolicies.GetAutomatedReasoningPolicy(
        new GetAutomatedReasoningPolicyRequest { PolicyArn = "some example string" });
    // TODO: Handle 'response' of type GetAutomatedReasoningPolicyResponse
}
catch (ApiException<GetAutomatedReasoningPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutomatedReasoningPolicyRequest](src/AmazonBedrock/Requests/AutomatedReasoningPolicies/GetAutomatedReasoningPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAutomatedReasoningPolicyResponse](src/AmazonBedrock/Models/GetAutomatedReasoningPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAutomatedReasoningPolicyError](src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAutomatedReasoningPoliciesResponse&gt; ListAutomatedReasoningPolicies(ListAutomatedReasoningPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all Automated Reasoning policies in your account, with optional filtering by policy ARN. This helps you manage and discover existing policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AutomatedReasoningPolicies.ListAutomatedReasoningPolicies(
        new ListAutomatedReasoningPoliciesRequest());
    // TODO: Handle 'response' of type ListAutomatedReasoningPoliciesResponse
}
catch (ApiException<ListAutomatedReasoningPoliciesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAutomatedReasoningPoliciesRequest](src/AmazonBedrock/Requests/AutomatedReasoningPolicies/ListAutomatedReasoningPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAutomatedReasoningPoliciesResponse](src/AmazonBedrock/Models/ListAutomatedReasoningPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAutomatedReasoningPoliciesError](src/AmazonBedrock/Errors/ListAutomatedReasoningPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAutomatedReasoningPolicyResponse&gt; UpdateAutomatedReasoningPolicy(UpdateAutomatedReasoningPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Automated Reasoning policy with new rules, variables, or configuration. This creates a new version of the policy while preserving the previous version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AutomatedReasoningPolicies.UpdateAutomatedReasoningPolicy(
        new UpdateAutomatedReasoningPolicyRequest { PolicyArn = "some example string" });
    // TODO: Handle 'response' of type UpdateAutomatedReasoningPolicyResponse
}
catch (ApiException<UpdateAutomatedReasoningPolicyError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAutomatedReasoningPolicyRequest](src/AmazonBedrock/Requests/AutomatedReasoningPolicies/UpdateAutomatedReasoningPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAutomatedReasoningPolicyResponse](src/AmazonBedrock/Models/UpdateAutomatedReasoningPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateAutomatedReasoningPolicyError](src/AmazonBedrock/Errors/UpdateAutomatedReasoningPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Blueprints

> Source: [Blueprints](src/AmazonBedrock/Api/Blueprints.cs)

<details>
<summary><code>Task&lt;CreateBlueprintResponse&gt; CreateBlueprint(CreateBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon Bedrock Data Automation Blueprint

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Blueprints.CreateBlueprint(new CreateBlueprintRequest());
    // TODO: Handle 'response' of type CreateBlueprintResponse
}
catch (ApiException<CreateBlueprintError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBlueprintRequest](src/AmazonBedrock/Requests/Blueprints/CreateBlueprintRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBlueprintResponse](src/AmazonBedrock/Models/CreateBlueprintResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateBlueprintError](src/AmazonBedrock/Errors/CreateBlueprintError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteBlueprint(DeleteBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing Amazon Bedrock Data Automation Blueprint

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Blueprints.DeleteBlueprint(new DeleteBlueprintRequest
    {
        BlueprintArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteBlueprintError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBlueprintRequest](src/AmazonBedrock/Requests/Blueprints/DeleteBlueprintRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteBlueprintError](src/AmazonBedrock/Errors/DeleteBlueprintError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBlueprintResponse&gt; GetBlueprint(GetBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an existing Amazon Bedrock Data Automation Blueprint

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Blueprints.GetBlueprint(new GetBlueprintRequest
    {
        BlueprintArn = "some example string",
    });
    // TODO: Handle 'response' of type GetBlueprintResponse
}
catch (ApiException<GetBlueprintError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBlueprintRequest](src/AmazonBedrock/Requests/Blueprints/GetBlueprintRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBlueprintResponse](src/AmazonBedrock/Models/GetBlueprintResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetBlueprintError](src/AmazonBedrock/Errors/GetBlueprintError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBlueprintsResponse&gt; ListBlueprints(ListBlueprintsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all existing Amazon Bedrock Data Automation Blueprints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Blueprints.ListBlueprints(new ListBlueprintsRequest());
    // TODO: Handle 'response' of type ListBlueprintsResponse
}
catch (ApiException<ListBlueprintsError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBlueprintsRequest](src/AmazonBedrock/Requests/Blueprints/ListBlueprintsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBlueprintsResponse](src/AmazonBedrock/Models/ListBlueprintsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListBlueprintsError](src/AmazonBedrock/Errors/ListBlueprintsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBlueprintResponse&gt; UpdateBlueprint(UpdateBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Amazon Bedrock Data Automation Blueprint

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Blueprints.UpdateBlueprint(new UpdateBlueprintRequest
    {
        BlueprintArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBlueprintResponse
}
catch (ApiException<UpdateBlueprintError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBlueprintRequest](src/AmazonBedrock/Requests/Blueprints/UpdateBlueprintRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBlueprintResponse](src/AmazonBedrock/Models/UpdateBlueprintResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateBlueprintError](src/AmazonBedrock/Errors/UpdateBlueprintError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## BrowserProfiles

> Source: [BrowserProfiles](src/AmazonBedrock/Api/BrowserProfiles.cs)

<details>
<summary><code>Task&lt;CreateBrowserProfileResponse&gt; CreateBrowserProfile(CreateBrowserProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a browser profile in Amazon Bedrock AgentCore. A browser profile stores persistent browser data such as cookies, local storage, session storage, and browsing history that can be saved from browser sessions and reused in subsequent sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BrowserProfiles.CreateBrowserProfile(new CreateBrowserProfileRequest());
    // TODO: Handle 'response' of type CreateBrowserProfileResponse
}
catch (ApiException<CreateBrowserProfileError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBrowserProfileRequest](src/AmazonBedrock/Requests/BrowserProfiles/CreateBrowserProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBrowserProfileResponse](src/AmazonBedrock/Models/CreateBrowserProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateBrowserProfileError](src/AmazonBedrock/Errors/CreateBrowserProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteBrowserProfileResponse&gt; DeleteBrowserProfile(DeleteBrowserProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a browser profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BrowserProfiles.DeleteBrowserProfile(new DeleteBrowserProfileRequest
    {
        ProfileId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteBrowserProfileResponse
}
catch (ApiException<DeleteBrowserProfileError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBrowserProfileRequest](src/AmazonBedrock/Requests/BrowserProfiles/DeleteBrowserProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteBrowserProfileResponse](src/AmazonBedrock/Models/DeleteBrowserProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteBrowserProfileError](src/AmazonBedrock/Errors/DeleteBrowserProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBrowserProfileResponse&gt; GetBrowserProfile(GetBrowserProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a browser profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BrowserProfiles.GetBrowserProfile(new GetBrowserProfileRequest
    {
        ProfileId = "some example string",
    });
    // TODO: Handle 'response' of type GetBrowserProfileResponse
}
catch (ApiException<GetBrowserProfileError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBrowserProfileRequest](src/AmazonBedrock/Requests/BrowserProfiles/GetBrowserProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBrowserProfileResponse](src/AmazonBedrock/Models/GetBrowserProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetBrowserProfileError](src/AmazonBedrock/Errors/GetBrowserProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBrowserProfilesResponse&gt; ListBrowserProfiles(ListBrowserProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all browser profiles in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BrowserProfiles.ListBrowserProfiles(new ListBrowserProfilesRequest());
    // TODO: Handle 'response' of type ListBrowserProfilesResponse
}
catch (ApiException<ListBrowserProfilesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBrowserProfilesRequest](src/AmazonBedrock/Requests/BrowserProfiles/ListBrowserProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBrowserProfilesResponse](src/AmazonBedrock/Models/ListBrowserProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListBrowserProfilesError](src/AmazonBedrock/Errors/ListBrowserProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Browsers

> Source: [Browsers](src/AmazonBedrock/Api/Browsers.cs)

<details>
<summary><code>Task&lt;CreateBrowserResponse&gt; CreateBrowser(CreateBrowserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a custom browser.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Browsers.CreateBrowser(new CreateBrowserRequest());
    // TODO: Handle 'response' of type CreateBrowserResponse
}
catch (ApiException<CreateBrowserError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBrowserRequest](src/AmazonBedrock/Requests/Browsers/CreateBrowserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBrowserResponse](src/AmazonBedrock/Models/CreateBrowserResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateBrowserError](src/AmazonBedrock/Errors/CreateBrowserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteBrowserResponse&gt; DeleteBrowser(DeleteBrowserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a custom browser.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Browsers.DeleteBrowser(new DeleteBrowserRequest { BrowserId = "some example string" });
    // TODO: Handle 'response' of type DeleteBrowserResponse
}
catch (ApiException<DeleteBrowserError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBrowserRequest](src/AmazonBedrock/Requests/Browsers/DeleteBrowserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteBrowserResponse](src/AmazonBedrock/Models/DeleteBrowserResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteBrowserError](src/AmazonBedrock/Errors/DeleteBrowserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBrowserResponse&gt; GetBrowser(GetBrowserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a custom browser.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Browsers.GetBrowser(new GetBrowserRequest { BrowserId = "some example string" });
    // TODO: Handle 'response' of type GetBrowserResponse
}
catch (ApiException<GetBrowserError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBrowserRequest](src/AmazonBedrock/Requests/Browsers/GetBrowserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBrowserResponse](src/AmazonBedrock/Models/GetBrowserResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetBrowserError](src/AmazonBedrock/Errors/GetBrowserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBrowsersResponse&gt; ListBrowsers(ListBrowsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all custom browsers in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Browsers.ListBrowsers(new ListBrowsersRequest());
    // TODO: Handle 'response' of type ListBrowsersResponse
}
catch (ApiException<ListBrowsersError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBrowsersRequest](src/AmazonBedrock/Requests/Browsers/ListBrowsersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBrowsersResponse](src/AmazonBedrock/Models/ListBrowsersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListBrowsersError](src/AmazonBedrock/Errors/ListBrowsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## BuildWorkflows

> Source: [BuildWorkflows](src/AmazonBedrock/Api/BuildWorkflows.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAutomatedReasoningPolicyBuildWorkflow(DeleteAutomatedReasoningPolicyBuildWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Automated Reasoning policy build workflow and its associated artifacts. This permanently removes the workflow history and any generated assets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BuildWorkflows.DeleteAutomatedReasoningPolicyBuildWorkflow(
        new DeleteAutomatedReasoningPolicyBuildWorkflowRequest
        {
            PolicyArn = "some example string",
            BuildWorkflowId = "some example string",
            UpdatedAt = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAutomatedReasoningPolicyBuildWorkflowError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAutomatedReasoningPolicyBuildWorkflowRequest](src/AmazonBedrock/Requests/BuildWorkflows/DeleteAutomatedReasoningPolicyBuildWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteAutomatedReasoningPolicyBuildWorkflowError](src/AmazonBedrock/Errors/DeleteAutomatedReasoningPolicyBuildWorkflowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAutomatedReasoningPolicyBuildWorkflowResponse&gt; GetAutomatedReasoningPolicyBuildWorkflow(GetAutomatedReasoningPolicyBuildWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about an Automated Reasoning policy build workflow, including its status, configuration, and metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BuildWorkflows.GetAutomatedReasoningPolicyBuildWorkflow(
        new GetAutomatedReasoningPolicyBuildWorkflowRequest
        {
            PolicyArn = "some example string",
            BuildWorkflowId = "some example string",
        });
    // TODO: Handle 'response' of type GetAutomatedReasoningPolicyBuildWorkflowResponse
}
catch (ApiException<GetAutomatedReasoningPolicyBuildWorkflowError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutomatedReasoningPolicyBuildWorkflowRequest](src/AmazonBedrock/Requests/BuildWorkflows/GetAutomatedReasoningPolicyBuildWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAutomatedReasoningPolicyBuildWorkflowResponse](src/AmazonBedrock/Models/GetAutomatedReasoningPolicyBuildWorkflowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAutomatedReasoningPolicyBuildWorkflowError](src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyBuildWorkflowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAutomatedReasoningPolicyBuildWorkflowsResponse&gt; ListAutomatedReasoningPolicyBuildWorkflows(ListAutomatedReasoningPolicyBuildWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all build workflows for an Automated Reasoning policy, showing the history of policy creation and modification attempts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BuildWorkflows.ListAutomatedReasoningPolicyBuildWorkflows(
        new ListAutomatedReasoningPolicyBuildWorkflowsRequest { PolicyArn = "some example string" });
    // TODO: Handle 'response' of type ListAutomatedReasoningPolicyBuildWorkflowsResponse
}
catch (ApiException<ListAutomatedReasoningPolicyBuildWorkflowsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAutomatedReasoningPolicyBuildWorkflowsRequest](src/AmazonBedrock/Requests/BuildWorkflows/ListAutomatedReasoningPolicyBuildWorkflowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAutomatedReasoningPolicyBuildWorkflowsResponse](src/AmazonBedrock/Models/ListAutomatedReasoningPolicyBuildWorkflowsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAutomatedReasoningPolicyBuildWorkflowsError](src/AmazonBedrock/Errors/ListAutomatedReasoningPolicyBuildWorkflowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CapacityProviders

> Source: [CapacityProviders](src/AmazonBedrock/Api/CapacityProviders.cs)

<details>
<summary><code>Task&lt;CreateCapacityProviderOutput&gt; CreateCapacityProvider(CreateCapacityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a capacity provider. A capacity provider defines the Amazon EC2 infrastructure for AgentCore Runtime, including the operating system, allowed instance types, networking, and storage. It also specifies the IAM permissions that AgentCore uses to manage those instances. The capacity provider name must be unique within your account. After you create the capacity provider, it enters a CREATING state and transitions to READY when it is available for use.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CapacityProviders.CreateCapacityProvider(new CreateCapacityProviderRequest());
    // TODO: Handle 'response' of type CreateCapacityProviderOutput
}
catch (ApiException<CreateCapacityProviderError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCapacityProviderRequest](src/AmazonBedrock/Requests/CapacityProviders/CreateCapacityProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCapacityProviderOutput](src/AmazonBedrock/Models/CreateCapacityProviderOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateCapacityProviderError](src/AmazonBedrock/Errors/CreateCapacityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCapacityProviderOutput&gt; DeleteCapacityProvider(DeleteCapacityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a capacity provider. Before you delete a capacity provider, disassociate all agent runtimes and runtime versions that reference it. If any references remain, the operation fails.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CapacityProviders.DeleteCapacityProvider(new DeleteCapacityProviderRequest
    {
        CapacityProviderId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteCapacityProviderOutput
}
catch (ApiException<DeleteCapacityProviderError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCapacityProviderRequest](src/AmazonBedrock/Requests/CapacityProviders/DeleteCapacityProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCapacityProviderOutput](src/AmazonBedrock/Models/DeleteCapacityProviderOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteCapacityProviderError](src/AmazonBedrock/Errors/DeleteCapacityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCapacityProviderOutput&gt; GetCapacityProvider(GetCapacityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a capacity provider, including its status, permissions configuration, and compute configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CapacityProviders.GetCapacityProvider(new GetCapacityProviderRequest
    {
        CapacityProviderId = "some example string",
    });
    // TODO: Handle 'response' of type GetCapacityProviderOutput
}
catch (ApiException<GetCapacityProviderError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCapacityProviderRequest](src/AmazonBedrock/Requests/CapacityProviders/GetCapacityProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCapacityProviderOutput](src/AmazonBedrock/Models/GetCapacityProviderOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetCapacityProviderError](src/AmazonBedrock/Errors/GetCapacityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCapacityProvidersOutput&gt; ListCapacityProviders(ListCapacityProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the capacity providers in your account and returns summary information for each one. To retrieve the full configuration for a specific capacity provider, use GetCapacityProvider. Results are paginated; use the nextToken parameter to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CapacityProviders.ListCapacityProviders(new ListCapacityProvidersRequest());
    // TODO: Handle 'response' of type ListCapacityProvidersOutput
}
catch (ApiException<ListCapacityProvidersError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCapacityProvidersRequest](src/AmazonBedrock/Requests/CapacityProviders/ListCapacityProvidersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCapacityProvidersOutput](src/AmazonBedrock/Models/ListCapacityProvidersOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListCapacityProvidersError](src/AmazonBedrock/Errors/ListCapacityProvidersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCapacityProviderOutput&gt; UpdateCapacityProvider(UpdateCapacityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a capacity provider. Only the description can be changed. To change other configuration, such as instance types, networking, or storage, create a new capacity provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CapacityProviders.UpdateCapacityProvider(new UpdateCapacityProviderRequest
    {
        CapacityProviderId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateCapacityProviderOutput
}
catch (ApiException<UpdateCapacityProviderError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCapacityProviderRequest](src/AmazonBedrock/Requests/CapacityProviders/UpdateCapacityProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCapacityProviderOutput](src/AmazonBedrock/Models/UpdateCapacityProviderOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateCapacityProviderError](src/AmazonBedrock/Errors/UpdateCapacityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CodeInterpreters

> Source: [CodeInterpreters](src/AmazonBedrock/Api/CodeInterpreters.cs)

<details>
<summary><code>Task&lt;CreateCodeInterpreterResponse&gt; CreateCodeInterpreter(CreateCodeInterpreterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a custom code interpreter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CodeInterpreters.CreateCodeInterpreter(new CreateCodeInterpreterRequest());
    // TODO: Handle 'response' of type CreateCodeInterpreterResponse
}
catch (ApiException<CreateCodeInterpreterError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCodeInterpreterRequest](src/AmazonBedrock/Requests/CodeInterpreters/CreateCodeInterpreterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCodeInterpreterResponse](src/AmazonBedrock/Models/CreateCodeInterpreterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateCodeInterpreterError](src/AmazonBedrock/Errors/CreateCodeInterpreterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCodeInterpreterResponse&gt; DeleteCodeInterpreter(DeleteCodeInterpreterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a custom code interpreter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CodeInterpreters.DeleteCodeInterpreter(new DeleteCodeInterpreterRequest
    {
        CodeInterpreterId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteCodeInterpreterResponse
}
catch (ApiException<DeleteCodeInterpreterError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCodeInterpreterRequest](src/AmazonBedrock/Requests/CodeInterpreters/DeleteCodeInterpreterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCodeInterpreterResponse](src/AmazonBedrock/Models/DeleteCodeInterpreterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteCodeInterpreterError](src/AmazonBedrock/Errors/DeleteCodeInterpreterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCodeInterpreterResponse&gt; GetCodeInterpreter(GetCodeInterpreterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a custom code interpreter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CodeInterpreters.GetCodeInterpreter(new GetCodeInterpreterRequest
    {
        CodeInterpreterId = "some example string",
    });
    // TODO: Handle 'response' of type GetCodeInterpreterResponse
}
catch (ApiException<GetCodeInterpreterError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCodeInterpreterRequest](src/AmazonBedrock/Requests/CodeInterpreters/GetCodeInterpreterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCodeInterpreterResponse](src/AmazonBedrock/Models/GetCodeInterpreterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetCodeInterpreterError](src/AmazonBedrock/Errors/GetCodeInterpreterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCodeInterpretersResponse&gt; ListCodeInterpreters(ListCodeInterpretersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all custom code interpreters in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CodeInterpreters.ListCodeInterpreters(new ListCodeInterpretersRequest());
    // TODO: Handle 'response' of type ListCodeInterpretersResponse
}
catch (ApiException<ListCodeInterpretersError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCodeInterpretersRequest](src/AmazonBedrock/Requests/CodeInterpreters/ListCodeInterpretersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCodeInterpretersResponse](src/AmazonBedrock/Models/ListCodeInterpretersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListCodeInterpretersError](src/AmazonBedrock/Errors/ListCodeInterpretersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ConfigurationBundles

> Source: [ConfigurationBundles](src/AmazonBedrock/Api/ConfigurationBundles.cs)

<details>
<summary><code>Task&lt;CreateConfigurationBundleResponse&gt; CreateConfigurationBundle(CreateConfigurationBundleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new configuration bundle resource. A configuration bundle stores versioned component configurations for agent evaluation workflows.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationBundles.CreateConfigurationBundle(new CreateConfigurationBundleRequest());
    // TODO: Handle 'response' of type CreateConfigurationBundleResponse
}
catch (ApiException<CreateConfigurationBundleError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConfigurationBundleRequest](src/AmazonBedrock/Requests/ConfigurationBundles/CreateConfigurationBundleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConfigurationBundleResponse](src/AmazonBedrock/Models/CreateConfigurationBundleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateConfigurationBundleError](src/AmazonBedrock/Errors/CreateConfigurationBundleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteConfigurationBundleResponse&gt; DeleteConfigurationBundle(DeleteConfigurationBundleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a configuration bundle and all of its versions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationBundles.DeleteConfigurationBundle(new DeleteConfigurationBundleRequest
    {
        BundleId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteConfigurationBundleResponse
}
catch (ApiException<DeleteConfigurationBundleError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConfigurationBundleRequest](src/AmazonBedrock/Requests/ConfigurationBundles/DeleteConfigurationBundleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteConfigurationBundleResponse](src/AmazonBedrock/Models/DeleteConfigurationBundleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteConfigurationBundleError](src/AmazonBedrock/Errors/DeleteConfigurationBundleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConfigurationBundleResponse&gt; GetConfigurationBundle(GetConfigurationBundleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the latest version of a configuration bundle. By default, returns the latest version on the mainline branch. Use GetConfigurationBundleVersion to retrieve a specific historical version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationBundles.GetConfigurationBundle(new GetConfigurationBundleRequest
    {
        BundleId = "some example string",
    });
    // TODO: Handle 'response' of type GetConfigurationBundleResponse
}
catch (ApiException<GetConfigurationBundleError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConfigurationBundleRequest](src/AmazonBedrock/Requests/ConfigurationBundles/GetConfigurationBundleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConfigurationBundleResponse](src/AmazonBedrock/Models/GetConfigurationBundleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetConfigurationBundleError](src/AmazonBedrock/Errors/GetConfigurationBundleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConfigurationBundlesResponse&gt; ListConfigurationBundles(ListConfigurationBundlesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all configuration bundles in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationBundles.ListConfigurationBundles(new ListConfigurationBundlesRequest());
    // TODO: Handle 'response' of type ListConfigurationBundlesResponse
}
catch (ApiException<ListConfigurationBundlesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConfigurationBundlesRequest](src/AmazonBedrock/Requests/ConfigurationBundles/ListConfigurationBundlesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConfigurationBundlesResponse](src/AmazonBedrock/Models/ListConfigurationBundlesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListConfigurationBundlesError](src/AmazonBedrock/Errors/ListConfigurationBundlesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConfigurationBundleResponse&gt; UpdateConfigurationBundle(UpdateConfigurationBundleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a configuration bundle by creating a new version with the specified changes. Each update creates a new version in the version history.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ConfigurationBundles.UpdateConfigurationBundle(new UpdateConfigurationBundleRequest
    {
        BundleId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateConfigurationBundleResponse
}
catch (ApiException<UpdateConfigurationBundleError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConfigurationBundleRequest](src/AmazonBedrock/Requests/ConfigurationBundles/UpdateConfigurationBundleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConfigurationBundleResponse](src/AmazonBedrock/Models/UpdateConfigurationBundleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateConfigurationBundleError](src/AmazonBedrock/Errors/UpdateConfigurationBundleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Connectors

> Source: [Connectors](src/AmazonBedrock/Api/Connectors.cs)

<details>
<summary><code>Task&lt;CreatePaymentConnectorResponse&gt; CreatePaymentConnector(CreatePaymentConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new payment connector for a payment manager. A payment connector integrates with a supported payment provider to enable payment processing capabilities.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.CreatePaymentConnector(new CreatePaymentConnectorRequest
    {
        PaymentManagerId = "some example string",
    });
    // TODO: Handle 'response' of type CreatePaymentConnectorResponse
}
catch (ApiException<CreatePaymentConnectorError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePaymentConnectorRequest](src/AmazonBedrock/Requests/Connectors/CreatePaymentConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePaymentConnectorResponse](src/AmazonBedrock/Models/CreatePaymentConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreatePaymentConnectorError](src/AmazonBedrock/Errors/CreatePaymentConnectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePaymentConnectorResponse&gt; DeletePaymentConnector(DeletePaymentConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a payment connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.DeletePaymentConnector(new DeletePaymentConnectorRequest
    {
        PaymentManagerId = "some example string",
        PaymentConnectorId = "some example string",
    });
    // TODO: Handle 'response' of type DeletePaymentConnectorResponse
}
catch (ApiException<DeletePaymentConnectorError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePaymentConnectorRequest](src/AmazonBedrock/Requests/Connectors/DeletePaymentConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePaymentConnectorResponse](src/AmazonBedrock/Models/DeletePaymentConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeletePaymentConnectorError](src/AmazonBedrock/Errors/DeletePaymentConnectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPaymentConnectorResponse&gt; GetPaymentConnector(GetPaymentConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific payment connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.GetPaymentConnector(new GetPaymentConnectorRequest
    {
        PaymentManagerId = "some example string",
        PaymentConnectorId = "some example string",
    });
    // TODO: Handle 'response' of type GetPaymentConnectorResponse
}
catch (ApiException<GetPaymentConnectorError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentConnectorRequest](src/AmazonBedrock/Requests/Connectors/GetPaymentConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPaymentConnectorResponse](src/AmazonBedrock/Models/GetPaymentConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPaymentConnectorError](src/AmazonBedrock/Errors/GetPaymentConnectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePaymentConnectorResponse&gt; UpdatePaymentConnector(UpdatePaymentConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing payment connector. This operation uses PATCH semantics, so you only need to specify the fields you want to change.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.UpdatePaymentConnector(new UpdatePaymentConnectorRequest
    {
        PaymentManagerId = "some example string",
        PaymentConnectorId = "some example string",
    });
    // TODO: Handle 'response' of type UpdatePaymentConnectorResponse
}
catch (ApiException<UpdatePaymentConnectorError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePaymentConnectorRequest](src/AmazonBedrock/Requests/Connectors/UpdatePaymentConnectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePaymentConnectorResponse](src/AmazonBedrock/Models/UpdatePaymentConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdatePaymentConnectorError](src/AmazonBedrock/Errors/UpdatePaymentConnectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Converse

> Source: [Converse](src/AmazonBedrock/Api/Converse.cs)

<details>
<summary><code>Task&lt;ConverseResponse&gt; ConverseInvoke(ConverseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends messages to the specified Amazon Bedrock model. Converse provides a consistent interface that works with all models that support messages. This allows you to write code once and use it with different models. If a model has unique inference parameters, you can also pass those unique parameters to the model. Amazon Bedrock doesn't store any text, images, or documents that you provide as content. The data is only used to generate the response. You can submit a prompt by including it in the messages field, specifying the modelId of a foundation model or inference profile to run inference on it, and including any other fields that are relevant to your use case. You can also submit a prompt from Prompt management by specifying the ARN of the prompt version and including a map of variables to values in the promptVariables field. You can append more messages to the prompt by using the messages field. If you use a prompt from Prompt management, you can't include the following fields in the request: additionalModelRequestFields, inferenceConfig, system, or toolConfig. Instead, these fields must be defined through Prompt management. For more information, see Use a prompt from Prompt man

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Converse.ConverseInvoke(new ConverseRequest { ModelId = "some example string" });
    // TODO: Handle 'response' of type ConverseResponse
}
catch (ApiException<ConverseError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConverseRequest](src/AmazonBedrock/Requests/Converse/ConverseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConverseResponse](src/AmazonBedrock/Models/ConverseResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ConverseError](src/AmazonBedrock/Errors/ConverseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ConverseStreamResponse&gt; ConverseStream(ConverseStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends messages to the specified Amazon Bedrock model and returns the response in a stream. ConverseStream provides a consistent API that works with all Amazon Bedrock models that support messages. This allows you to write code once and use it with different models. Should a model have unique inference parameters, you can also pass those unique parameters to the model. To find out if a model supports streaming, call GetFoundationModel and check the responseStreamingSupported field in the response. The CLI doesn't support streaming operations in Amazon Bedrock, including ConverseStream. Amazon Bedrock doesn't store any text, images, or documents that you provide as content. The data is only used to generate the response. You can submit a prompt by including it in the messages field, specifying the modelId of a foundation model or inference profile to run inference on it, and including any other fields that are relevant to your use case. You can also submit a prompt from Prompt management by specifying the ARN of the prompt version and including a map of variables to values in the promptVariables field. You can append more messages to the prompt by using the messages field. If you use

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Converse.ConverseStream(new ConverseStreamRequest { ModelId = "some example string" });
    // TODO: Handle 'response' of type ConverseStreamResponse
}
catch (ApiException<ConverseStreamError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConverseStreamRequest](src/AmazonBedrock/Requests/Converse/ConverseStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ConverseStreamResponse](src/AmazonBedrock/Models/ConverseStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ConverseStreamError](src/AmazonBedrock/Errors/ConverseStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomModels

> Source: [CustomModels](src/AmazonBedrock/Api/CustomModels.cs)

<details>
<summary><code>Task&lt;CreateCustomModelResponse&gt; CreateCustomModel(CreateCustomModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new custom model in Amazon Bedrock. After the model is active, you can use it for inference. You can provide the model data source in one of the following ways: customModelDataSource — Specify a SageMaker AI model package ARN. Amazon Bedrock resolves the model package to retrieve the model artifacts. This is the preferred method for new SageMaker AI training outputs. modelSourceConfig — Specify an Amazon S3 URI pointing to the Amazon-managed Amazon S3 bucket containing your model artifacts. To use the model for inference, you must purchase Provisioned Throughput for it. You can't use On-demand inference with these custom models. For more information about Provisioned Throughput, see Provisioned Throughput. The model appears in ListCustomModels with a customizationType of imported. To track the status of the new model, you use the GetCustomModel API operation. The model can be in the following states: Creating - Initial state during validation and registration Active - Model is ready for use in inference Failed - Creation process encountered an error Related APIs GetCustomModel ListCustomModels DeleteCustomModel

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomModels.CreateCustomModel(new CreateCustomModelRequest
    {
        Body = new CustomModelsCreateCustomModelRequest
        {
            ModelName = "SampleModel",
            ModelSourceConfig = new ModelDataSource
            {
                S3DataSource = new S3DataSource { S3Uri = "s3://my-bucket/folder" },
            },
            ModelKmsKeyArn = "arn:aws:kms:us-east-1:123456789012:key/1234abcd-12ab-34cd-56ef-1234567890ab",
            RoleArn = "arn:aws:iam::123456789012:role/SampleRole",
            ModelTags = [new Tag { Key = "foo", Value = "foo" }, new Tag { Key = "foo", Value = "foo" }],
            ClientRequestToken = "foo",
        },
    });
    // TODO: Handle 'response' of type CreateCustomModelResponse
}
catch (ApiException<CreateCustomModelError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomModelRequest](src/AmazonBedrock/Requests/CustomModels/CreateCustomModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCustomModelResponse](src/AmazonBedrock/Models/CreateCustomModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateCustomModelError](src/AmazonBedrock/Errors/CreateCustomModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCustomModel(DeleteCustomModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a custom model that you created earlier. For more information, see Custom models in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomModels.DeleteCustomModel(new DeleteCustomModelRequest
    {
        ModelIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCustomModelError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomModelRequest](src/AmazonBedrock/Requests/CustomModels/DeleteCustomModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomModelError](src/AmazonBedrock/Errors/DeleteCustomModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCustomModelResponse&gt; GetCustomModel(GetCustomModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the properties associated with a Amazon Bedrock custom model that you have created. For more information, see Custom models in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomModels.GetCustomModel(new GetCustomModelRequest
    {
        ModelIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetCustomModelResponse
}
catch (ApiException<GetCustomModelError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCustomModelRequest](src/AmazonBedrock/Requests/CustomModels/GetCustomModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCustomModelResponse](src/AmazonBedrock/Models/GetCustomModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetCustomModelError](src/AmazonBedrock/Errors/GetCustomModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCustomModelsResponse&gt; ListCustomModels(ListCustomModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the custom models that you have created with the CreateModelCustomizationJob operation. For more information, see Custom models in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomModels.ListCustomModels(new ListCustomModelsRequest());
    // TODO: Handle 'response' of type ListCustomModelsResponse
}
catch (ApiException<ListCustomModelsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomModelsRequest](src/AmazonBedrock/Requests/CustomModels/ListCustomModelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCustomModelsResponse](src/AmazonBedrock/Models/ListCustomModelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListCustomModelsError](src/AmazonBedrock/Errors/ListCustomModelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataAutomationLibraries

> Source: [DataAutomationLibraries](src/AmazonBedrock/Api/DataAutomationLibraries.cs)

<details>
<summary><code>Task&lt;CreateDataAutomationLibraryResponse&gt; CreateDataAutomationLibrary(CreateDataAutomationLibraryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon Bedrock Data Automation Library

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataAutomationLibraries.CreateDataAutomationLibrary(
        new CreateDataAutomationLibraryRequest());
    // TODO: Handle 'response' of type CreateDataAutomationLibraryResponse
}
catch (ApiException<CreateDataAutomationLibraryError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataAutomationLibraryRequest](src/AmazonBedrock/Requests/DataAutomationLibraries/CreateDataAutomationLibraryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDataAutomationLibraryResponse](src/AmazonBedrock/Models/CreateDataAutomationLibraryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateDataAutomationLibraryError](src/AmazonBedrock/Errors/CreateDataAutomationLibraryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDataAutomationLibraryResponse&gt; DeleteDataAutomationLibrary(DeleteDataAutomationLibraryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing Amazon Bedrock Data Automation Library

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataAutomationLibraries.DeleteDataAutomationLibrary(
        new DeleteDataAutomationLibraryRequest { LibraryArn = "some example string" });
    // TODO: Handle 'response' of type DeleteDataAutomationLibraryResponse
}
catch (ApiException<DeleteDataAutomationLibraryError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataAutomationLibraryRequest](src/AmazonBedrock/Requests/DataAutomationLibraries/DeleteDataAutomationLibraryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDataAutomationLibraryResponse](src/AmazonBedrock/Models/DeleteDataAutomationLibraryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteDataAutomationLibraryError](src/AmazonBedrock/Errors/DeleteDataAutomationLibraryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataAutomationLibraryResponse&gt; GetDataAutomationLibrary(GetDataAutomationLibraryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an existing Amazon Bedrock Data Automation Library

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataAutomationLibraries.GetDataAutomationLibrary(new GetDataAutomationLibraryRequest
    {
        LibraryArn = "some example string",
    });
    // TODO: Handle 'response' of type GetDataAutomationLibraryResponse
}
catch (ApiException<GetDataAutomationLibraryError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataAutomationLibraryRequest](src/AmazonBedrock/Requests/DataAutomationLibraries/GetDataAutomationLibraryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataAutomationLibraryResponse](src/AmazonBedrock/Models/GetDataAutomationLibraryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetDataAutomationLibraryError](src/AmazonBedrock/Errors/GetDataAutomationLibraryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataAutomationLibrariesResponse&gt; ListDataAutomationLibraries(ListDataAutomationLibrariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all existing Amazon Bedrock Data Automation Libraries

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataAutomationLibraries.ListDataAutomationLibraries(
        new ListDataAutomationLibrariesRequest());
    // TODO: Handle 'response' of type ListDataAutomationLibrariesResponse
}
catch (ApiException<ListDataAutomationLibrariesError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataAutomationLibrariesRequest](src/AmazonBedrock/Requests/DataAutomationLibraries/ListDataAutomationLibrariesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataAutomationLibrariesResponse](src/AmazonBedrock/Models/ListDataAutomationLibrariesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListDataAutomationLibrariesError](src/AmazonBedrock/Errors/ListDataAutomationLibrariesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDataAutomationLibraryResponse&gt; UpdateDataAutomationLibrary(UpdateDataAutomationLibraryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Amazon Bedrock Data Automation Library

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataAutomationLibraries.UpdateDataAutomationLibrary(
        new UpdateDataAutomationLibraryRequest { LibraryArn = "some example string" });
    // TODO: Handle 'response' of type UpdateDataAutomationLibraryResponse
}
catch (ApiException<UpdateDataAutomationLibraryError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDataAutomationLibraryRequest](src/AmazonBedrock/Requests/DataAutomationLibraries/UpdateDataAutomationLibraryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDataAutomationLibraryResponse](src/AmazonBedrock/Models/UpdateDataAutomationLibraryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateDataAutomationLibraryError](src/AmazonBedrock/Errors/UpdateDataAutomationLibraryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataAutomationProjects

> Source: [DataAutomationProjects](src/AmazonBedrock/Api/DataAutomationProjects.cs)

<details>
<summary><code>Task&lt;CreateDataAutomationProjectResponse&gt; CreateDataAutomationProject(CreateDataAutomationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon Bedrock Data Automation Project

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataAutomationProjects.CreateDataAutomationProject(
        new CreateDataAutomationProjectRequest());
    // TODO: Handle 'response' of type CreateDataAutomationProjectResponse
}
catch (ApiException<CreateDataAutomationProjectError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataAutomationProjectRequest](src/AmazonBedrock/Requests/DataAutomationProjects/CreateDataAutomationProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDataAutomationProjectResponse](src/AmazonBedrock/Models/CreateDataAutomationProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateDataAutomationProjectError](src/AmazonBedrock/Errors/CreateDataAutomationProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDataAutomationProjectResponse&gt; DeleteDataAutomationProject(DeleteDataAutomationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing Amazon Bedrock Data Automation Project

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataAutomationProjects.DeleteDataAutomationProject(
        new DeleteDataAutomationProjectRequest { ProjectArn = "some example string" });
    // TODO: Handle 'response' of type DeleteDataAutomationProjectResponse
}
catch (ApiException<DeleteDataAutomationProjectError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataAutomationProjectRequest](src/AmazonBedrock/Requests/DataAutomationProjects/DeleteDataAutomationProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDataAutomationProjectResponse](src/AmazonBedrock/Models/DeleteDataAutomationProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteDataAutomationProjectError](src/AmazonBedrock/Errors/DeleteDataAutomationProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataAutomationProjectResponse&gt; GetDataAutomationProject(GetDataAutomationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an existing Amazon Bedrock Data Automation Project

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataAutomationProjects.GetDataAutomationProject(new GetDataAutomationProjectRequest
    {
        ProjectArn = "some example string",
    });
    // TODO: Handle 'response' of type GetDataAutomationProjectResponse
}
catch (ApiException<GetDataAutomationProjectError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataAutomationProjectRequest](src/AmazonBedrock/Requests/DataAutomationProjects/GetDataAutomationProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataAutomationProjectResponse](src/AmazonBedrock/Models/GetDataAutomationProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetDataAutomationProjectError](src/AmazonBedrock/Errors/GetDataAutomationProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataAutomationProjectsResponse&gt; ListDataAutomationProjects(ListDataAutomationProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all existing Amazon Bedrock Data Automation Projects

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataAutomationProjects.ListDataAutomationProjects(
        new ListDataAutomationProjectsRequest());
    // TODO: Handle 'response' of type ListDataAutomationProjectsResponse
}
catch (ApiException<ListDataAutomationProjectsError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataAutomationProjectsRequest](src/AmazonBedrock/Requests/DataAutomationProjects/ListDataAutomationProjectsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataAutomationProjectsResponse](src/AmazonBedrock/Models/ListDataAutomationProjectsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListDataAutomationProjectsError](src/AmazonBedrock/Errors/ListDataAutomationProjectsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDataAutomationProjectResponse&gt; UpdateDataAutomationProject(UpdateDataAutomationProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Amazon Bedrock Data Automation Project

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataAutomationProjects.UpdateDataAutomationProject(
        new UpdateDataAutomationProjectRequest { ProjectArn = "some example string" });
    // TODO: Handle 'response' of type UpdateDataAutomationProjectResponse
}
catch (ApiException<UpdateDataAutomationProjectError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDataAutomationProjectRequest](src/AmazonBedrock/Requests/DataAutomationProjects/UpdateDataAutomationProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDataAutomationProjectResponse](src/AmazonBedrock/Models/UpdateDataAutomationProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateDataAutomationProjectError](src/AmazonBedrock/Errors/UpdateDataAutomationProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataSources

> Source: [DataSources](src/AmazonBedrock/Api/DataSources.cs)

<details>
<summary><code>Task&lt;CreateDataSourceResponse&gt; CreateDataSource(CreateDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Connects a knowledge base to a data source. You specify the configuration for the specific data source service in the dataSourceConfiguration field. You can't change the chunkingConfiguration after you create the data source connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.CreateDataSource(new CreateDataSourceRequest
    {
        KnowledgeBaseId = "some example string",
    });
    // TODO: Handle 'response' of type CreateDataSourceResponse
}
catch (ApiException<CreateDataSourceError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataSourceRequest](src/AmazonBedrock/Requests/DataSources/CreateDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDataSourceResponse](src/AmazonBedrock/Models/CreateDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateDataSourceError](src/AmazonBedrock/Errors/CreateDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDataSourceResponse&gt; DeleteDataSource(DeleteDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a data source from a knowledge base.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.DeleteDataSource(new DeleteDataSourceRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteDataSourceResponse
}
catch (ApiException<DeleteDataSourceError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataSourceRequest](src/AmazonBedrock/Requests/DataSources/DeleteDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDataSourceResponse](src/AmazonBedrock/Models/DeleteDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteDataSourceError](src/AmazonBedrock/Errors/DeleteDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataSourceResponse&gt; GetDataSource(GetDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a data source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.GetDataSource(new GetDataSourceRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
    });
    // TODO: Handle 'response' of type GetDataSourceResponse
}
catch (ApiException<GetDataSourceError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataSourceRequest](src/AmazonBedrock/Requests/DataSources/GetDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataSourceResponse](src/AmazonBedrock/Models/GetDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetDataSourceError](src/AmazonBedrock/Errors/GetDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataSourcesResponse&gt; ListDataSources(ListDataSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the data sources in a knowledge base and information about each one.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.ListDataSources(new ListDataSourcesRequest
    {
        KnowledgeBaseId = "some example string",
    });
    // TODO: Handle 'response' of type ListDataSourcesResponse
}
catch (ApiException<ListDataSourcesError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSourcesRequest](src/AmazonBedrock/Requests/DataSources/ListDataSourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataSourcesResponse](src/AmazonBedrock/Models/ListDataSourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListDataSourcesError](src/AmazonBedrock/Errors/ListDataSourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDataSourceResponse&gt; UpdateDataSource(UpdateDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configurations for a data source connector. You can't change the chunkingConfiguration after you create the data source connector. Specify the existing chunkingConfiguration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSources.UpdateDataSource(new UpdateDataSourceRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDataSourceResponse
}
catch (ApiException<UpdateDataSourceError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDataSourceRequest](src/AmazonBedrock/Requests/DataSources/UpdateDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDataSourceResponse](src/AmazonBedrock/Models/UpdateDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateDataSourceError](src/AmazonBedrock/Errors/UpdateDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Datasets

> Source: [Datasets](src/AmazonBedrock/Api/Datasets.cs)

<details>
<summary><code>Task&lt;CreateDatasetResponse&gt; CreateDataset(CreateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new dataset resource asynchronously. Returns immediately with status CREATING. Poll GetDataset until status transitions to ACTIVE or CREATE_FAILED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.CreateDataset(new CreateDatasetRequest());
    // TODO: Handle 'response' of type CreateDatasetResponse
}
catch (ApiException<CreateDatasetError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDatasetRequest](src/AmazonBedrock/Requests/Datasets/CreateDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDatasetResponse](src/AmazonBedrock/Models/CreateDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateDatasetError](src/AmazonBedrock/Errors/CreateDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDatasetResponse&gt; DeleteDataset(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a dataset version or an entire dataset asynchronously. If datasetVersion is absent, deletes all versions and the dataset record itself. If provided, deletes only that specific version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.DeleteDataset(new DeleteDatasetRequest { DatasetId = "some example string" });
    // TODO: Handle 'response' of type DeleteDatasetResponse
}
catch (ApiException<DeleteDatasetError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDatasetRequest](src/AmazonBedrock/Requests/Datasets/DeleteDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDatasetResponse](src/AmazonBedrock/Models/DeleteDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteDatasetError](src/AmazonBedrock/Errors/DeleteDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDatasetResponse&gt; GetDataset(GetDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves dataset metadata. Use the datasetVersion query parameter to retrieve a specific version's metadata. If absent, defaults to DRAFT. For paginated example content, use ListDatasetExamples.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.GetDataset(new GetDatasetRequest { DatasetId = "some example string" });
    // TODO: Handle 'response' of type GetDatasetResponse
}
catch (ApiException<GetDatasetError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDatasetRequest](src/AmazonBedrock/Requests/Datasets/GetDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDatasetResponse](src/AmazonBedrock/Models/GetDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetDatasetError](src/AmazonBedrock/Errors/GetDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatasetsResponse&gt; ListDatasets(ListDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all datasets in the caller's account, paginated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.ListDatasets(new ListDatasetsRequest());
    // TODO: Handle 'response' of type ListDatasetsResponse
}
catch (ApiException<ListDatasetsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasetsRequest](src/AmazonBedrock/Requests/Datasets/ListDatasetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatasetsResponse](src/AmazonBedrock/Models/ListDatasetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListDatasetsError](src/AmazonBedrock/Errors/ListDatasetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDatasetResponse&gt; UpdateDataset(UpdateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a dataset's metadata. Synchronous operation. Only provided fields are updated; omitted fields remain unchanged. To modify dataset content, use AddDatasetExamples, UpdateDatasetExamples, or DeleteDatasetExamples.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.UpdateDataset(new UpdateDatasetRequest { DatasetId = "some example string" });
    // TODO: Handle 'response' of type UpdateDatasetResponse
}
catch (ApiException<UpdateDatasetError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDatasetRequest](src/AmazonBedrock/Requests/Datasets/UpdateDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDatasetResponse](src/AmazonBedrock/Models/UpdateDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateDatasetError](src/AmazonBedrock/Errors/UpdateDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Documents

> Source: [Documents](src/AmazonBedrock/Api/Documents.cs)

<details>
<summary><code>Task&lt;DeleteKnowledgeBaseDocumentsResponse&gt; DeleteKnowledgeBaseDocuments(DeleteKnowledgeBaseDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes documents from a data source and syncs the changes to the knowledge base that is connected to it. For more information, see Ingest changes directly into a knowledge base in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.DeleteKnowledgeBaseDocuments(new DeleteKnowledgeBaseDocumentsRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteKnowledgeBaseDocumentsResponse
}
catch (ApiException<DeleteKnowledgeBaseDocumentsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteKnowledgeBaseDocumentsRequest](src/AmazonBedrock/Requests/Documents/DeleteKnowledgeBaseDocumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteKnowledgeBaseDocumentsResponse](src/AmazonBedrock/Models/DeleteKnowledgeBaseDocumentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteKnowledgeBaseDocumentsError](src/AmazonBedrock/Errors/DeleteKnowledgeBaseDocumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetKnowledgeBaseDocumentsResponse&gt; GetKnowledgeBaseDocuments(GetKnowledgeBaseDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves specific documents from a data source that is connected to a knowledge base. For more information, see Ingest changes directly into a knowledge base in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.GetKnowledgeBaseDocuments(new GetKnowledgeBaseDocumentsRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
    });
    // TODO: Handle 'response' of type GetKnowledgeBaseDocumentsResponse
}
catch (ApiException<GetKnowledgeBaseDocumentsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetKnowledgeBaseDocumentsRequest](src/AmazonBedrock/Requests/Documents/GetKnowledgeBaseDocumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetKnowledgeBaseDocumentsResponse](src/AmazonBedrock/Models/GetKnowledgeBaseDocumentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetKnowledgeBaseDocumentsError](src/AmazonBedrock/Errors/GetKnowledgeBaseDocumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IngestKnowledgeBaseDocumentsResponse&gt; IngestKnowledgeBaseDocuments(IngestKnowledgeBaseDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Ingests documents directly into the knowledge base that is connected to the data source. The dataSourceType specified in the content for each document must match the type of the data source that you specify in the header. For more information, see Ingest changes directly into a knowledge base in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.IngestKnowledgeBaseDocuments(new IngestKnowledgeBaseDocumentsRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
    });
    // TODO: Handle 'response' of type IngestKnowledgeBaseDocumentsResponse
}
catch (ApiException<IngestKnowledgeBaseDocumentsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IngestKnowledgeBaseDocumentsRequest](src/AmazonBedrock/Requests/Documents/IngestKnowledgeBaseDocumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[IngestKnowledgeBaseDocumentsResponse](src/AmazonBedrock/Models/IngestKnowledgeBaseDocumentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[IngestKnowledgeBaseDocumentsError](src/AmazonBedrock/Errors/IngestKnowledgeBaseDocumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListKnowledgeBaseDocumentsResponse&gt; ListKnowledgeBaseDocuments(ListKnowledgeBaseDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all the documents contained in a data source that is connected to a knowledge base. For more information, see Ingest changes directly into a knowledge base in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.ListKnowledgeBaseDocuments(new ListKnowledgeBaseDocumentsRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
    });
    // TODO: Handle 'response' of type ListKnowledgeBaseDocumentsResponse
}
catch (ApiException<ListKnowledgeBaseDocumentsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListKnowledgeBaseDocumentsRequest](src/AmazonBedrock/Requests/Documents/ListKnowledgeBaseDocumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListKnowledgeBaseDocumentsResponse](src/AmazonBedrock/Models/ListKnowledgeBaseDocumentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListKnowledgeBaseDocumentsError](src/AmazonBedrock/Errors/ListKnowledgeBaseDocumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Endpoints

> Source: [Endpoints](src/AmazonBedrock/Api/Endpoints.cs)

<details>
<summary><code>Task&lt;CreateHarnessEndpointResponse&gt; CreateHarnessEndpoint(CreateHarnessEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to create a harness endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoints.CreateHarnessEndpoint(new CreateHarnessEndpointRequest
    {
        HarnessId = "some example string",
    });
    // TODO: Handle 'response' of type CreateHarnessEndpointResponse
}
catch (ApiException<CreateHarnessEndpointError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateHarnessEndpointRequest](src/AmazonBedrock/Requests/Endpoints/CreateHarnessEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateHarnessEndpointResponse](src/AmazonBedrock/Models/CreateHarnessEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateHarnessEndpointError](src/AmazonBedrock/Errors/CreateHarnessEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteHarnessEndpointResponse&gt; DeleteHarnessEndpoint(DeleteHarnessEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to delete a harness endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoints.DeleteHarnessEndpoint(new DeleteHarnessEndpointRequest
    {
        HarnessId = "some example string",
        EndpointName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteHarnessEndpointResponse
}
catch (ApiException<DeleteHarnessEndpointError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteHarnessEndpointRequest](src/AmazonBedrock/Requests/Endpoints/DeleteHarnessEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteHarnessEndpointResponse](src/AmazonBedrock/Models/DeleteHarnessEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteHarnessEndpointError](src/AmazonBedrock/Errors/DeleteHarnessEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetHarnessEndpointResponse&gt; GetHarnessEndpoint(GetHarnessEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to get a single harness endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoints.GetHarnessEndpoint(new GetHarnessEndpointRequest
    {
        HarnessId = "some example string",
        EndpointName = "some example string",
    });
    // TODO: Handle 'response' of type GetHarnessEndpointResponse
}
catch (ApiException<GetHarnessEndpointError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHarnessEndpointRequest](src/AmazonBedrock/Requests/Endpoints/GetHarnessEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetHarnessEndpointResponse](src/AmazonBedrock/Models/GetHarnessEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetHarnessEndpointError](src/AmazonBedrock/Errors/GetHarnessEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListHarnessEndpointsResponse&gt; ListHarnessEndpoints(ListHarnessEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to list the endpoints of a harness.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoints.ListHarnessEndpoints(new ListHarnessEndpointsRequest
    {
        HarnessId = "some example string",
    });
    // TODO: Handle 'response' of type ListHarnessEndpointsResponse
}
catch (ApiException<ListHarnessEndpointsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHarnessEndpointsRequest](src/AmazonBedrock/Requests/Endpoints/ListHarnessEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListHarnessEndpointsResponse](src/AmazonBedrock/Models/ListHarnessEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListHarnessEndpointsError](src/AmazonBedrock/Errors/ListHarnessEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateHarnessEndpointResponse&gt; UpdateHarnessEndpoint(UpdateHarnessEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to update a harness endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Endpoints.UpdateHarnessEndpoint(new UpdateHarnessEndpointRequest
    {
        HarnessId = "some example string",
        EndpointName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateHarnessEndpointResponse
}
catch (ApiException<UpdateHarnessEndpointError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateHarnessEndpointRequest](src/AmazonBedrock/Requests/Endpoints/UpdateHarnessEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateHarnessEndpointResponse](src/AmazonBedrock/Models/UpdateHarnessEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateHarnessEndpointError](src/AmazonBedrock/Errors/UpdateHarnessEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Enforcedguardrailsconfiguration

> Source: [Enforcedguardrailsconfiguration](src/AmazonBedrock/Api/Enforcedguardrailsconfiguration.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteEnforcedGuardrailConfiguration(DeleteEnforcedGuardrailConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the account-level enforced guardrail configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enforcedguardrailsconfiguration.DeleteEnforcedGuardrailConfiguration(
        new DeleteEnforcedGuardrailConfigurationRequest { ConfigId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteEnforcedGuardrailConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEnforcedGuardrailConfigurationRequest](src/AmazonBedrock/Requests/Enforcedguardrailsconfiguration/DeleteEnforcedGuardrailConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteEnforcedGuardrailConfigurationError](src/AmazonBedrock/Errors/DeleteEnforcedGuardrailConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEnforcedGuardrailsConfigurationResponse&gt; ListEnforcedGuardrailsConfiguration(ListEnforcedGuardrailsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the account-level enforced guardrail configurations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enforcedguardrailsconfiguration.ListEnforcedGuardrailsConfiguration(
        new ListEnforcedGuardrailsConfigurationRequest());
    // TODO: Handle 'response' of type ListEnforcedGuardrailsConfigurationResponse
}
catch (ApiException<ListEnforcedGuardrailsConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEnforcedGuardrailsConfigurationRequest](src/AmazonBedrock/Requests/Enforcedguardrailsconfiguration/ListEnforcedGuardrailsConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEnforcedGuardrailsConfigurationResponse](src/AmazonBedrock/Models/ListEnforcedGuardrailsConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListEnforcedGuardrailsConfigurationError](src/AmazonBedrock/Errors/ListEnforcedGuardrailsConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutEnforcedGuardrailConfigurationResponse&gt; PutEnforcedGuardrailConfiguration(PutEnforcedGuardrailConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the account-level enforced guardrail configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enforcedguardrailsconfiguration.PutEnforcedGuardrailConfiguration(
        new PutEnforcedGuardrailConfigurationRequest());
    // TODO: Handle 'response' of type PutEnforcedGuardrailConfigurationResponse
}
catch (ApiException<PutEnforcedGuardrailConfigurationError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutEnforcedGuardrailConfigurationRequest](src/AmazonBedrock/Requests/Enforcedguardrailsconfiguration/PutEnforcedGuardrailConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutEnforcedGuardrailConfigurationResponse](src/AmazonBedrock/Models/PutEnforcedGuardrailConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[PutEnforcedGuardrailConfigurationError](src/AmazonBedrock/Errors/PutEnforcedGuardrailConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EvaluationJobs

> Source: [EvaluationJobs](src/AmazonBedrock/Api/EvaluationJobs.cs)

<details>
<summary><code>Task&lt;BatchDeleteEvaluationJobResponse&gt; BatchDeleteEvaluationJob(BatchDeleteEvaluationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a batch of evaluation jobs. An evaluation job can only be deleted if it has following status FAILED, COMPLETED, and STOPPED. You can request up to 25 model evaluation jobs be deleted in a single request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EvaluationJobs.BatchDeleteEvaluationJob(new BatchDeleteEvaluationJobRequest
    {
        Body = new EvaluationJobsBatchDeleteRequest
        {
            JobIdentifiers = [
                "arn:aws:bedrock:us-east-2:123456789012:evaluation-job/12rnxmplqv0v",
                "arn:aws:bedrock:us-east-2:123456789012:evaluation-job/rispxmpl12rn",
            ],
        },
    });
    // TODO: Handle 'response' of type BatchDeleteEvaluationJobResponse
}
catch (ApiException<BatchDeleteEvaluationJobApiError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteEvaluationJobRequest](src/AmazonBedrock/Requests/EvaluationJobs/BatchDeleteEvaluationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDeleteEvaluationJobResponse](src/AmazonBedrock/Models/BatchDeleteEvaluationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteEvaluationJobApiError](src/AmazonBedrock/Errors/BatchDeleteEvaluationJobApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateEvaluationJobResponse&gt; CreateEvaluationJob(CreateEvaluationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an evaluation job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EvaluationJobs.CreateEvaluationJob(new CreateEvaluationJobRequest());
    // TODO: Handle 'response' of type CreateEvaluationJobResponse
}
catch (ApiException<CreateEvaluationJobError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEvaluationJobRequest](src/AmazonBedrock/Requests/EvaluationJobs/CreateEvaluationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEvaluationJobResponse](src/AmazonBedrock/Models/CreateEvaluationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateEvaluationJobError](src/AmazonBedrock/Errors/CreateEvaluationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEvaluationJobResponse&gt; GetEvaluationJob(GetEvaluationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an evaluation job, such as the status of the job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EvaluationJobs.GetEvaluationJob(new GetEvaluationJobRequest
    {
        JobIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetEvaluationJobResponse
}
catch (ApiException<GetEvaluationJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEvaluationJobRequest](src/AmazonBedrock/Requests/EvaluationJobs/GetEvaluationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEvaluationJobResponse](src/AmazonBedrock/Models/GetEvaluationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetEvaluationJobError](src/AmazonBedrock/Errors/GetEvaluationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEvaluationJobsResponse&gt; ListEvaluationJobs(ListEvaluationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all existing evaluation jobs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EvaluationJobs.ListEvaluationJobs(new ListEvaluationJobsRequest());
    // TODO: Handle 'response' of type ListEvaluationJobsResponse
}
catch (ApiException<ListEvaluationJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEvaluationJobsRequest](src/AmazonBedrock/Requests/EvaluationJobs/ListEvaluationJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEvaluationJobsResponse](src/AmazonBedrock/Models/ListEvaluationJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListEvaluationJobsError](src/AmazonBedrock/Errors/ListEvaluationJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Evaluations

> Source: [Evaluations](src/AmazonBedrock/Api/Evaluations.cs)

<details>
<summary><code>Task&lt;DeleteBatchEvaluationResponse&gt; DeleteBatchEvaluation(DeleteBatchEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a batch evaluation and its associated results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Evaluations.DeleteBatchEvaluation(new DeleteBatchEvaluationRequest
    {
        BatchEvaluationId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteBatchEvaluationResponse
}
catch (ApiException<DeleteBatchEvaluationError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBatchEvaluationRequest](src/AmazonBedrock/Requests/Evaluations/DeleteBatchEvaluationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteBatchEvaluationResponse](src/AmazonBedrock/Models/DeleteBatchEvaluationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteBatchEvaluationError](src/AmazonBedrock/Errors/DeleteBatchEvaluationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EvaluateResponse&gt; Evaluate(EvaluateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Performs on-demand evaluation of agent traces using a specified evaluator. This synchronous API accepts traces in OpenTelemetry format and returns immediate scoring results with detailed explanations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Evaluations.Evaluate(new EvaluateRequest { EvaluatorId = "some example string" });
    // TODO: Handle 'response' of type EvaluateResponse
}
catch (ApiException<EvaluateError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EvaluateRequest](src/AmazonBedrock/Requests/Evaluations/EvaluateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EvaluateResponse](src/AmazonBedrock/Models/EvaluateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[EvaluateError](src/AmazonBedrock/Errors/EvaluateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBatchEvaluationResponse&gt; GetBatchEvaluation(GetBatchEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a batch evaluation, including its status, configuration, results, and any error details.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Evaluations.GetBatchEvaluation(new GetBatchEvaluationRequest
    {
        BatchEvaluationId = "some example string",
    });
    // TODO: Handle 'response' of type GetBatchEvaluationResponse
}
catch (ApiException<GetBatchEvaluationError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBatchEvaluationRequest](src/AmazonBedrock/Requests/Evaluations/GetBatchEvaluationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBatchEvaluationResponse](src/AmazonBedrock/Models/GetBatchEvaluationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetBatchEvaluationError](src/AmazonBedrock/Errors/GetBatchEvaluationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBatchEvaluationsResponse&gt; ListBatchEvaluations(ListBatchEvaluationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all batch evaluations in the account, providing summary information about each evaluation's status and configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Evaluations.ListBatchEvaluations(new ListBatchEvaluationsRequest());
    // TODO: Handle 'response' of type ListBatchEvaluationsResponse
}
catch (ApiException<ListBatchEvaluationsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBatchEvaluationsRequest](src/AmazonBedrock/Requests/Evaluations/ListBatchEvaluationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBatchEvaluationsResponse](src/AmazonBedrock/Models/ListBatchEvaluationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListBatchEvaluationsError](src/AmazonBedrock/Errors/ListBatchEvaluationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartBatchEvaluationResponse&gt; StartBatchEvaluation(StartBatchEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a batch evaluation job that evaluates agent performance across multiple sessions. Batch evaluations pull agent traces from CloudWatch Logs or an existing online evaluation configuration and run specified evaluators and insights against them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Evaluations.StartBatchEvaluation(new StartBatchEvaluationRequest());
    // TODO: Handle 'response' of type StartBatchEvaluationResponse
}
catch (ApiException<StartBatchEvaluationError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartBatchEvaluationRequest](src/AmazonBedrock/Requests/Evaluations/StartBatchEvaluationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartBatchEvaluationResponse](src/AmazonBedrock/Models/StartBatchEvaluationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StartBatchEvaluationError](src/AmazonBedrock/Errors/StartBatchEvaluationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Evaluators

> Source: [Evaluators](src/AmazonBedrock/Api/Evaluators.cs)

<details>
<summary><code>Task&lt;CreateEvaluatorResponse&gt; CreateEvaluator(CreateEvaluatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a custom evaluator for agent quality assessment. Custom evaluators can use either LLM-as-a-Judge configurations with user-defined prompts, rating scales, and model settings, or code-based configurations with customer-managed Lambda functions to evaluate agent performance at tool call, trace, or session levels.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Evaluators.CreateEvaluator(new CreateEvaluatorRequest());
    // TODO: Handle 'response' of type CreateEvaluatorResponse
}
catch (ApiException<CreateEvaluatorError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEvaluatorRequest](src/AmazonBedrock/Requests/Evaluators/CreateEvaluatorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEvaluatorResponse](src/AmazonBedrock/Models/CreateEvaluatorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateEvaluatorError](src/AmazonBedrock/Errors/CreateEvaluatorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteEvaluatorResponse&gt; DeleteEvaluator(DeleteEvaluatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a custom evaluator. Builtin evaluators cannot be deleted. The evaluator must not be referenced by any active online evaluation configurations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Evaluators.DeleteEvaluator(new DeleteEvaluatorRequest
    {
        EvaluatorId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteEvaluatorResponse
}
catch (ApiException<DeleteEvaluatorError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEvaluatorRequest](src/AmazonBedrock/Requests/Evaluators/DeleteEvaluatorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteEvaluatorResponse](src/AmazonBedrock/Models/DeleteEvaluatorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteEvaluatorError](src/AmazonBedrock/Errors/DeleteEvaluatorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEvaluatorResponse&gt; GetEvaluator(GetEvaluatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about an evaluator, including its configuration, status, and metadata. Works with both built-in and custom evaluators.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Evaluators.GetEvaluator(new GetEvaluatorRequest
    {
        EvaluatorId = "some example string",
    });
    // TODO: Handle 'response' of type GetEvaluatorResponse
}
catch (ApiException<GetEvaluatorError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEvaluatorRequest](src/AmazonBedrock/Requests/Evaluators/GetEvaluatorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEvaluatorResponse](src/AmazonBedrock/Models/GetEvaluatorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetEvaluatorError](src/AmazonBedrock/Errors/GetEvaluatorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEvaluatorsResponse&gt; ListEvaluators(ListEvaluatorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all available evaluators, including both builtin evaluators provided by the service and custom evaluators created by the user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Evaluators.ListEvaluators(new ListEvaluatorsRequest());
    // TODO: Handle 'response' of type ListEvaluatorsResponse
}
catch (ApiException<ListEvaluatorsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEvaluatorsRequest](src/AmazonBedrock/Requests/Evaluators/ListEvaluatorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEvaluatorsResponse](src/AmazonBedrock/Models/ListEvaluatorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListEvaluatorsError](src/AmazonBedrock/Errors/ListEvaluatorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateEvaluatorResponse&gt; UpdateEvaluator(UpdateEvaluatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a custom evaluator's configuration, description, or evaluation level. Built-in evaluators cannot be updated. The evaluator must not be locked for modification.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Evaluators.UpdateEvaluator(new UpdateEvaluatorRequest
    {
        EvaluatorId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateEvaluatorResponse
}
catch (ApiException<UpdateEvaluatorError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEvaluatorRequest](src/AmazonBedrock/Requests/Evaluators/UpdateEvaluatorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateEvaluatorResponse](src/AmazonBedrock/Models/UpdateEvaluatorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateEvaluatorError](src/AmazonBedrock/Errors/UpdateEvaluatorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Events

> Source: [Events](src/AmazonBedrock/Api/Events.cs)

<details>
<summary><code>Task&lt;CreateEventOutput&gt; CreateEvent(CreateEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an event in an AgentCore Memory resource. Events represent interactions or activities that occur within a session and are associated with specific actors. To use this operation, you must have the bedrock-agentcore:CreateEvent permission. This operation is subject to request rate limiting.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Events.CreateEvent(new CreateEventRequest { MemoryId = "some example string" });
    // TODO: Handle 'response' of type CreateEventOutput
}
catch (ApiException<CreateEventError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEventRequest](src/AmazonBedrock/Requests/Events/CreateEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEventOutput](src/AmazonBedrock/Models/CreateEventOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateEventError](src/AmazonBedrock/Errors/CreateEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteEventOutput&gt; DeleteEvent(DeleteEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an event from an AgentCore Memory resource. When you delete an event, it is permanently removed. To use this operation, you must have the bedrock-agentcore:DeleteEvent permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Events.DeleteEvent(new DeleteEventRequest
    {
        MemoryId = "some example string",
        SessionId = "some example string",
        EventId = "some example string",
        ActorId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteEventOutput
}
catch (ApiException<DeleteEventError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventRequest](src/AmazonBedrock/Requests/Events/DeleteEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteEventOutput](src/AmazonBedrock/Models/DeleteEventOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteEventError](src/AmazonBedrock/Errors/DeleteEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEventOutput&gt; GetEvent(GetEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific event in an AgentCore Memory resource. To use this operation, you must have the bedrock-agentcore:GetEvent permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Events.GetEvent(new GetEventRequest
    {
        MemoryId = "some example string",
        SessionId = "some example string",
        ActorId = "some example string",
        EventId = "some example string",
    });
    // TODO: Handle 'response' of type GetEventOutput
}
catch (ApiException<GetEventError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEventRequest](src/AmazonBedrock/Requests/Events/GetEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEventOutput](src/AmazonBedrock/Models/GetEventOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetEventError](src/AmazonBedrock/Errors/GetEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFlowExecutionEventsResponse&gt; ListFlowExecutionEvents(ListFlowExecutionEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists events that occurred during a flow execution. Events provide detailed information about the execution progress, including node inputs and outputs, flow inputs and outputs, condition results, and failure events. Flow executions is in preview release for Amazon Bedrock and is subject to change.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Events.ListFlowExecutionEvents(new ListFlowExecutionEventsRequest
    {
        FlowIdentifier = "some example string",
        FlowAliasIdentifier = "some example string",
        ExecutionIdentifier = "some example string",
        EventType = EventType.Node,
    });
    // TODO: Handle 'response' of type ListFlowExecutionEventsResponse
}
catch (ApiException<ListFlowExecutionEventsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFlowExecutionEventsRequest](src/AmazonBedrock/Requests/Events/ListFlowExecutionEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFlowExecutionEventsResponse](src/AmazonBedrock/Models/ListFlowExecutionEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListFlowExecutionEventsError](src/AmazonBedrock/Errors/ListFlowExecutionEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Examples

> Source: [Examples](src/AmazonBedrock/Api/Examples.cs)

<details>
<summary><code>Task&lt;AddDatasetExamplesResponse&gt; AddDatasetExamples(AddDatasetExamplesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds examples to the dataset's DRAFT. All examples are validated against the dataset's schema type before any writes occur. If any example fails validation, the entire batch is rejected (all-or-nothing semantics).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Examples.AddDatasetExamples(new AddDatasetExamplesRequest
    {
        DatasetId = "some example string",
    });
    // TODO: Handle 'response' of type AddDatasetExamplesResponse
}
catch (ApiException<AddDatasetExamplesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddDatasetExamplesRequest](src/AmazonBedrock/Requests/Examples/AddDatasetExamplesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddDatasetExamplesResponse](src/AmazonBedrock/Models/AddDatasetExamplesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[AddDatasetExamplesError](src/AmazonBedrock/Errors/AddDatasetExamplesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDatasetExamplesResponse&gt; DeleteDatasetExamples(DeleteDatasetExamplesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes specific examples by ID from DRAFT. All example IDs are validated before any deletes occur. If any ID does not exist in DRAFT, the entire batch is rejected (all-or-nothing semantics).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Examples.DeleteDatasetExamples(new DeleteDatasetExamplesRequest
    {
        DatasetId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteDatasetExamplesResponse
}
catch (ApiException<DeleteDatasetExamplesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDatasetExamplesRequest](src/AmazonBedrock/Requests/Examples/DeleteDatasetExamplesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDatasetExamplesResponse](src/AmazonBedrock/Models/DeleteDatasetExamplesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteDatasetExamplesError](src/AmazonBedrock/Errors/DeleteDatasetExamplesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatasetExamplesResponse&gt; ListDatasetExamples(ListDatasetExamplesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns paginated examples from the dataset. The server embeds the resolved version in the pagination token. Once pagination begins, all subsequent pages are pinned to that version regardless of concurrent mutations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Examples.ListDatasetExamples(new ListDatasetExamplesRequest
    {
        DatasetId = "some example string",
    });
    // TODO: Handle 'response' of type ListDatasetExamplesResponse
}
catch (ApiException<ListDatasetExamplesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasetExamplesRequest](src/AmazonBedrock/Requests/Examples/ListDatasetExamplesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatasetExamplesResponse](src/AmazonBedrock/Models/ListDatasetExamplesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListDatasetExamplesError](src/AmazonBedrock/Errors/ListDatasetExamplesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDatasetExamplesResponse&gt; UpdateDatasetExamples(UpdateDatasetExamplesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates multiple existing examples in-place on DRAFT. All examples are validated against the dataset's schema type before any writes occur. If any example fails validation, the entire batch is rejected (all-or-nothing semantics).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Examples.UpdateDatasetExamples(new UpdateDatasetExamplesRequest
    {
        DatasetId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDatasetExamplesResponse
}
catch (ApiException<UpdateDatasetExamplesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDatasetExamplesRequest](src/AmazonBedrock/Requests/Examples/UpdateDatasetExamplesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDatasetExamplesResponse](src/AmazonBedrock/Models/UpdateDatasetExamplesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateDatasetExamplesError](src/AmazonBedrock/Errors/UpdateDatasetExamplesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Executions

> Source: [Executions](src/AmazonBedrock/Api/Executions.cs)

<details>
<summary><code>Task&lt;GetFlowExecutionResponse&gt; GetFlowExecution(GetFlowExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a specific flow execution, including its status, start and end times, and any errors that occurred during execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Executions.GetFlowExecution(new GetFlowExecutionRequest
    {
        FlowIdentifier = "some example string",
        FlowAliasIdentifier = "some example string",
        ExecutionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetFlowExecutionResponse
}
catch (ApiException<GetFlowExecutionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFlowExecutionRequest](src/AmazonBedrock/Requests/Executions/GetFlowExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFlowExecutionResponse](src/AmazonBedrock/Models/GetFlowExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetFlowExecutionError](src/AmazonBedrock/Errors/GetFlowExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFlowExecutionsResponse&gt; ListFlowExecutions(ListFlowExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all executions of a flow. Results can be paginated and include summary information about each execution, such as status, start and end times, and the execution's Amazon Resource Name (ARN). Flow executions is in preview release for Amazon Bedrock and is subject to change.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Executions.ListFlowExecutions(new ListFlowExecutionsRequest
    {
        FlowIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListFlowExecutionsResponse
}
catch (ApiException<ListFlowExecutionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFlowExecutionsRequest](src/AmazonBedrock/Requests/Executions/ListFlowExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFlowExecutionsResponse](src/AmazonBedrock/Models/ListFlowExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListFlowExecutionsError](src/AmazonBedrock/Errors/ListFlowExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartFlowExecutionResponse&gt; StartFlowExecution(StartFlowExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an execution of an Amazon Bedrock flow. Unlike flows that run until completion or time out after five minutes, flow executions let you run flows asynchronously for longer durations. Flow executions also yield control so that your application can perform other tasks. This operation returns an Amazon Resource Name (ARN) that you can use to track and manage your flow execution. Flow executions is in preview release for Amazon Bedrock and is subject to change.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Executions.StartFlowExecution(new StartFlowExecutionRequest
    {
        FlowIdentifier = "some example string",
        FlowAliasIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartFlowExecutionResponse
}
catch (ApiException<StartFlowExecutionError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartFlowExecutionRequest](src/AmazonBedrock/Requests/Executions/StartFlowExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartFlowExecutionResponse](src/AmazonBedrock/Models/StartFlowExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StartFlowExecutionError](src/AmazonBedrock/Errors/StartFlowExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Flows

> Source: [Flows](src/AmazonBedrock/Api/Flows.cs)

<details>
<summary><code>Task&lt;CreateFlowResponse&gt; CreateFlow(CreateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a prompt flow that you can use to send an input through various steps to yield an output. Configure nodes, each of which corresponds to a step of the flow, and create connections between the nodes to create paths to different outputs. For more information, see How it works and Create a flow in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.CreateFlow(new CreateFlowRequest());
    // TODO: Handle 'response' of type CreateFlowResponse
}
catch (ApiException<CreateFlowError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFlowRequest](src/AmazonBedrock/Requests/Flows/CreateFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFlowResponse](src/AmazonBedrock/Models/CreateFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateFlowError](src/AmazonBedrock/Errors/CreateFlowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteFlowResponse&gt; DeleteFlow(DeleteFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.DeleteFlow(new DeleteFlowRequest { FlowIdentifier = "some example string" });
    // TODO: Handle 'response' of type DeleteFlowResponse
}
catch (ApiException<DeleteFlowError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFlowRequest](src/AmazonBedrock/Requests/Flows/DeleteFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteFlowResponse](src/AmazonBedrock/Models/DeleteFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteFlowError](src/AmazonBedrock/Errors/DeleteFlowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFlowResponse&gt; GetFlow(GetFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a flow. For more information, see Manage a flow in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.GetFlow(new GetFlowRequest { FlowIdentifier = "some example string" });
    // TODO: Handle 'response' of type GetFlowResponse
}
catch (ApiException<GetFlowError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFlowRequest](src/AmazonBedrock/Requests/Flows/GetFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFlowResponse](src/AmazonBedrock/Models/GetFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetFlowError](src/AmazonBedrock/Errors/GetFlowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFlowsResponse&gt; ListFlows(ListFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of flows and information about each flow. For more information, see Manage a flow in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.ListFlows(new ListFlowsRequest());
    // TODO: Handle 'response' of type ListFlowsResponse
}
catch (ApiException<ListFlowsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFlowsRequest](src/AmazonBedrock/Requests/Flows/ListFlowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFlowsResponse](src/AmazonBedrock/Models/ListFlowsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListFlowsError](src/AmazonBedrock/Errors/ListFlowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PrepareFlowResponse&gt; PrepareFlow(PrepareFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Prepares the DRAFT version of a flow so that it can be invoked. For more information, see Test a flow in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.PrepareFlow(new PrepareFlowRequest { FlowIdentifier = "some example string" });
    // TODO: Handle 'response' of type PrepareFlowResponse
}
catch (ApiException<PrepareFlowError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PrepareFlowRequest](src/AmazonBedrock/Requests/Flows/PrepareFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PrepareFlowResponse](src/AmazonBedrock/Models/PrepareFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[PrepareFlowError](src/AmazonBedrock/Errors/PrepareFlowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowResponse&gt; UpdateFlow(UpdateFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies a flow. Include both fields that you want to keep and fields that you want to change. For more information, see How it works and Create a flow in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.UpdateFlow(new UpdateFlowRequest { FlowIdentifier = "some example string" });
    // TODO: Handle 'response' of type UpdateFlowResponse
}
catch (ApiException<UpdateFlowError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFlowRequest](src/AmazonBedrock/Requests/Flows/UpdateFlowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowResponse](src/AmazonBedrock/Models/UpdateFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowError](src/AmazonBedrock/Errors/UpdateFlowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ValidateFlowDefinitionResponse&gt; ValidateFlowDefinition(ValidateFlowDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Validates the definition of a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.ValidateFlowDefinition(new ValidateFlowDefinitionRequest());
    // TODO: Handle 'response' of type ValidateFlowDefinitionResponse
}
catch (ApiException<ValidateFlowDefinitionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ValidateFlowDefinitionRequest](src/AmazonBedrock/Requests/Flows/ValidateFlowDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ValidateFlowDefinitionResponse](src/AmazonBedrock/Models/ValidateFlowDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ValidateFlowDefinitionError](src/AmazonBedrock/Errors/ValidateFlowDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FoundationModels

> Source: [FoundationModels](src/AmazonBedrock/Api/FoundationModels.cs)

<details>
<summary><code>Task&lt;GetFoundationModelResponse&gt; GetFoundationModel(GetFoundationModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get details about a Amazon Bedrock foundation model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FoundationModels.GetFoundationModel(new GetFoundationModelRequest
    {
        ModelIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetFoundationModelResponse
}
catch (ApiException<GetFoundationModelError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFoundationModelRequest](src/AmazonBedrock/Requests/FoundationModels/GetFoundationModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFoundationModelResponse](src/AmazonBedrock/Models/GetFoundationModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetFoundationModelError](src/AmazonBedrock/Errors/GetFoundationModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFoundationModelsResponse&gt; ListFoundationModels(ListFoundationModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Amazon Bedrock foundation models that you can use. You can filter the results with the request parameters. For more information, see Foundation models in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FoundationModels.ListFoundationModels(new ListFoundationModelsRequest());
    // TODO: Handle 'response' of type ListFoundationModelsResponse
}
catch (ApiException<ListFoundationModelsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFoundationModelsRequest](src/AmazonBedrock/Requests/FoundationModels/ListFoundationModelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFoundationModelsResponse](src/AmazonBedrock/Models/ListFoundationModelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListFoundationModelsError](src/AmazonBedrock/Errors/ListFoundationModelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Gateways

> Source: [Gateways](src/AmazonBedrock/Api/Gateways.cs)

<details>
<summary><code>Task&lt;CreateGatewayResponse&gt; CreateGateway(CreateGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a gateway for Amazon Bedrock Agent. A gateway serves as an integration point between your agent and external services. If you specify CUSTOM_JWT as the authorizerType, you must provide an authorizerConfiguration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.CreateGateway(new CreateGatewayRequest());
    // TODO: Handle 'response' of type CreateGatewayResponse
}
catch (ApiException<CreateGatewayError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGatewayRequest](src/AmazonBedrock/Requests/Gateways/CreateGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGatewayResponse](src/AmazonBedrock/Models/CreateGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateGatewayError](src/AmazonBedrock/Errors/CreateGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteGatewayResponse&gt; DeleteGateway(DeleteGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.DeleteGateway(new DeleteGatewayRequest
    {
        GatewayIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type DeleteGatewayResponse
}
catch (ApiException<DeleteGatewayError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGatewayRequest](src/AmazonBedrock/Requests/Gateways/DeleteGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteGatewayResponse](src/AmazonBedrock/Models/DeleteGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteGatewayError](src/AmazonBedrock/Errors/DeleteGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGatewayResponse&gt; GetGateway(GetGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific Gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.GetGateway(new GetGatewayRequest
    {
        GatewayIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetGatewayResponse
}
catch (ApiException<GetGatewayError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGatewayRequest](src/AmazonBedrock/Requests/Gateways/GetGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGatewayResponse](src/AmazonBedrock/Models/GetGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetGatewayError](src/AmazonBedrock/Errors/GetGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGatewaysResponse&gt; ListGateways(ListGatewaysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all gateways in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.ListGateways(new ListGatewaysRequest());
    // TODO: Handle 'response' of type ListGatewaysResponse
}
catch (ApiException<ListGatewaysError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGatewaysRequest](src/AmazonBedrock/Requests/Gateways/ListGatewaysRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGatewaysResponse](src/AmazonBedrock/Models/ListGatewaysResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListGatewaysError](src/AmazonBedrock/Errors/ListGatewaysError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGatewayResponse&gt; UpdateGateway(UpdateGatewayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing gateway. Replaces the entire gateway configuration. Any optional field that you omit, including fields in protocolConfiguration, is reset. For information about retrieving the current configuration, see GetGateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Gateways.UpdateGateway(new UpdateGatewayRequest
    {
        GatewayIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateGatewayResponse
}
catch (ApiException<UpdateGatewayError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGatewayRequest](src/AmazonBedrock/Requests/Gateways/UpdateGatewayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGatewayResponse](src/AmazonBedrock/Models/UpdateGatewayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateGatewayError](src/AmazonBedrock/Errors/UpdateGatewayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Guardrails

> Source: [Guardrails](src/AmazonBedrock/Api/Guardrails.cs)

<details>
<summary><code>Task&lt;CreateGuardrailResponse&gt; CreateGuardrail(CreateGuardrailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a guardrail to block topics and to implement safeguards for your generative AI applications. You can configure the following policies in a guardrail to avoid undesirable and harmful content, filter out denied topics and words, and remove sensitive information for privacy protection. Content filters - Adjust filter strengths to block input prompts or model responses containing harmful content. Denied topics - Define a set of topics that are undesirable in the context of your application. These topics will be blocked if detected in user queries or model responses. Word filters - Configure filters to block undesirable words, phrases, and profanity. Such words can include offensive terms, competitor names etc. Sensitive information filters - Block or mask sensitive information such as personally identifiable information (PII) or custom regex in user inputs and model responses. In addition to the above policies, you can also configure the messages to be returned to the user if a user input or model response is in violation of the policies defined in the guardrail. For more information, see Amazon Bedrock Guardrails in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Guardrails.CreateGuardrail(new CreateGuardrailRequest());
    // TODO: Handle 'response' of type CreateGuardrailResponse
}
catch (ApiException<CreateGuardrailError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGuardrailRequest](src/AmazonBedrock/Requests/Guardrails/CreateGuardrailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGuardrailResponse](src/AmazonBedrock/Models/CreateGuardrailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateGuardrailError](src/AmazonBedrock/Errors/CreateGuardrailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateGuardrailVersionResponse&gt; CreateGuardrailVersion(CreateGuardrailVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a version of the guardrail. Use this API to create a snapshot of the guardrail when you are satisfied with a configuration, or to compare the configuration with another version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Guardrails.CreateGuardrailVersion(new CreateGuardrailVersionRequest
    {
        GuardrailIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateGuardrailVersionResponse
}
catch (ApiException<CreateGuardrailVersionError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGuardrailVersionRequest](src/AmazonBedrock/Requests/Guardrails/CreateGuardrailVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGuardrailVersionResponse](src/AmazonBedrock/Models/CreateGuardrailVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateGuardrailVersionError](src/AmazonBedrock/Errors/CreateGuardrailVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteGuardrail(DeleteGuardrailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a guardrail. To delete a guardrail, only specify the ARN of the guardrail in the guardrailIdentifier field. If you delete a guardrail, all of its versions will be deleted. To delete a version of a guardrail, specify the ARN of the guardrail in the guardrailIdentifier field and the version in the guardrailVersion field.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Guardrails.DeleteGuardrail(new DeleteGuardrailRequest
    {
        GuardrailIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteGuardrailError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGuardrailRequest](src/AmazonBedrock/Requests/Guardrails/DeleteGuardrailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteGuardrailError](src/AmazonBedrock/Errors/DeleteGuardrailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGuardrailResponse&gt; GetGuardrail(GetGuardrailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets details about a guardrail. If you don't specify a version, the response returns details for the DRAFT version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Guardrails.GetGuardrail(new GetGuardrailRequest
    {
        GuardrailIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetGuardrailResponse
}
catch (ApiException<GetGuardrailError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGuardrailRequest](src/AmazonBedrock/Requests/Guardrails/GetGuardrailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGuardrailResponse](src/AmazonBedrock/Models/GetGuardrailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetGuardrailError](src/AmazonBedrock/Errors/GetGuardrailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGuardrailsResponse&gt; ListGuardrails(ListGuardrailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists details about all the guardrails in an account. To list the DRAFT version of all your guardrails, don't specify the guardrailIdentifier field. To list all versions of a guardrail, specify the ARN of the guardrail in the guardrailIdentifier field. You can set the maximum number of results to return in a response in the maxResults field. If there are more results than the number you set, the response returns a nextToken that you can send in another ListGuardrails request to see the next batch of results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Guardrails.ListGuardrails(new ListGuardrailsRequest());
    // TODO: Handle 'response' of type ListGuardrailsResponse
}
catch (ApiException<ListGuardrailsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGuardrailsRequest](src/AmazonBedrock/Requests/Guardrails/ListGuardrailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGuardrailsResponse](src/AmazonBedrock/Models/ListGuardrailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListGuardrailsError](src/AmazonBedrock/Errors/ListGuardrailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGuardrailResponse&gt; UpdateGuardrail(UpdateGuardrailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a guardrail with the values you specify. Specify a name and optional description. Specify messages for when the guardrail successfully blocks a prompt or a model response in the blockedInputMessaging and blockedOutputsMessaging fields. Specify topics for the guardrail to deny in the topicPolicyConfig object. Each GuardrailTopicConfig object in the topicsConfig list pertains to one topic. Give a name and description so that the guardrail can properly identify the topic. Specify DENY in the type field. (Optional) Provide up to five prompts that you would categorize as belonging to the topic in the examples list. Specify filter strengths for the harmful categories defined in Amazon Bedrock in the contentPolicyConfig object. Each GuardrailContentFilterConfig object in the filtersConfig list pertains to a harmful category. For more information, see Content filters. For more information about the fields in a content filter, see GuardrailContentFilterConfig. Specify the category in the type field. Specify the strength of the filter for prompts in the inputStrength field and for model responses in the strength field of the GuardrailContentFilterConfig. (Optional) For security, incl

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Guardrails.UpdateGuardrail(new UpdateGuardrailRequest
    {
        GuardrailIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateGuardrailResponse
}
catch (ApiException<UpdateGuardrailError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGuardrailRequest](src/AmazonBedrock/Requests/Guardrails/UpdateGuardrailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGuardrailResponse](src/AmazonBedrock/Models/UpdateGuardrailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateGuardrailError](src/AmazonBedrock/Errors/UpdateGuardrailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Harnesses

> Source: [Harnesses](src/AmazonBedrock/Api/Harnesses.cs)

<details>
<summary><code>Task&lt;CreateHarnessResponse&gt; CreateHarness(CreateHarnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to create a harness.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Harnesses.CreateHarness(new CreateHarnessRequest());
    // TODO: Handle 'response' of type CreateHarnessResponse
}
catch (ApiException<CreateHarnessError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateHarnessRequest](src/AmazonBedrock/Requests/Harnesses/CreateHarnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateHarnessResponse](src/AmazonBedrock/Models/CreateHarnessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateHarnessError](src/AmazonBedrock/Errors/CreateHarnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteHarnessResponse&gt; DeleteHarness(DeleteHarnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to delete a Harness.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Harnesses.DeleteHarness(new DeleteHarnessRequest { HarnessId = "some example string" });
    // TODO: Handle 'response' of type DeleteHarnessResponse
}
catch (ApiException<DeleteHarnessError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteHarnessRequest](src/AmazonBedrock/Requests/Harnesses/DeleteHarnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteHarnessResponse](src/AmazonBedrock/Models/DeleteHarnessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteHarnessError](src/AmazonBedrock/Errors/DeleteHarnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetHarnessResponse&gt; GetHarness(GetHarnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to get a single harness.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Harnesses.GetHarness(new GetHarnessRequest { HarnessId = "some example string" });
    // TODO: Handle 'response' of type GetHarnessResponse
}
catch (ApiException<GetHarnessError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHarnessRequest](src/AmazonBedrock/Requests/Harnesses/GetHarnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetHarnessResponse](src/AmazonBedrock/Models/GetHarnessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetHarnessError](src/AmazonBedrock/Errors/GetHarnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeHarnessResponse&gt; InvokeHarness(InvokeHarnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to invoke a Harness.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Harnesses.InvokeHarness(new InvokeHarnessRequest
    {
        HarnessArn = "some example string",
        XAmznBedrockAgentCoreRuntimeSessionId = "some example string",
    });
    // TODO: Handle 'response' of type InvokeHarnessResponse
}
catch (ApiException<InvokeHarnessError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeHarnessRequest](src/AmazonBedrock/Requests/Harnesses/InvokeHarnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeHarnessResponse](src/AmazonBedrock/Models/InvokeHarnessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeHarnessError](src/AmazonBedrock/Errors/InvokeHarnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListHarnessesResponse&gt; ListHarnesses(ListHarnessesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to list harnesses.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Harnesses.ListHarnesses(new ListHarnessesRequest());
    // TODO: Handle 'response' of type ListHarnessesResponse
}
catch (ApiException<ListHarnessesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHarnessesRequest](src/AmazonBedrock/Requests/Harnesses/ListHarnessesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListHarnessesResponse](src/AmazonBedrock/Models/ListHarnessesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListHarnessesError](src/AmazonBedrock/Errors/ListHarnessesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateHarnessResponse&gt; UpdateHarness(UpdateHarnessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to update a harness.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Harnesses.UpdateHarness(new UpdateHarnessRequest { HarnessId = "some example string" });
    // TODO: Handle 'response' of type UpdateHarnessResponse
}
catch (ApiException<UpdateHarnessError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateHarnessRequest](src/AmazonBedrock/Requests/Harnesses/UpdateHarnessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateHarnessResponse](src/AmazonBedrock/Models/UpdateHarnessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateHarnessError](src/AmazonBedrock/Errors/UpdateHarnessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Identities

> Source: [Identities](src/AmazonBedrock/Api/Identities.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CompleteResourceTokenAuth(CompleteResourceTokenAuthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms the user authentication session for obtaining OAuth2.0 tokens for a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.CompleteResourceTokenAuth(new CompleteResourceTokenAuthRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CompleteResourceTokenAuthError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompleteResourceTokenAuthRequest](src/AmazonBedrock/Requests/Identities/CompleteResourceTokenAuthRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CompleteResourceTokenAuthError](src/AmazonBedrock/Errors/CompleteResourceTokenAuthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateApiKeyCredentialProviderResponse&gt; CreateApiKeyCredentialProvider(CreateApiKeyCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new API key credential provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.CreateApiKeyCredentialProvider(new CreateApiKeyCredentialProviderRequest());
    // TODO: Handle 'response' of type CreateApiKeyCredentialProviderResponse
}
catch (ApiException<CreateApiKeyCredentialProviderError> ex)
{
    if (ex.Error.TryGetDecryptionFailure(out var error))
    {
        // TODO: Handle 'error' of type DecryptionFailure
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApiKeyCredentialProviderRequest](src/AmazonBedrock/Requests/Identities/CreateApiKeyCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateApiKeyCredentialProviderResponse](src/AmazonBedrock/Models/CreateApiKeyCredentialProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateApiKeyCredentialProviderError](src/AmazonBedrock/Errors/CreateApiKeyCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateConsentPortalResponse&gt; CreateConsentPortal(CreateConsentPortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new consent portal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.CreateConsentPortal(new CreateConsentPortalRequest());
    // TODO: Handle 'response' of type CreateConsentPortalResponse
}
catch (ApiException<CreateConsentPortalError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConsentPortalRequest](src/AmazonBedrock/Requests/Identities/CreateConsentPortalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConsentPortalResponse](src/AmazonBedrock/Models/CreateConsentPortalResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateConsentPortalError](src/AmazonBedrock/Errors/CreateConsentPortalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateOauth2CredentialProviderResponse&gt; CreateOauth2CredentialProvider(CreateOauth2CredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new OAuth2 credential provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.CreateOauth2CredentialProvider(new CreateOauth2CredentialProviderRequest());
    // TODO: Handle 'response' of type CreateOauth2CredentialProviderResponse
}
catch (ApiException<CreateOauth2CredentialProviderError> ex)
{
    if (ex.Error.TryGetDecryptionFailure(out var error))
    {
        // TODO: Handle 'error' of type DecryptionFailure
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOauth2CredentialProviderRequest](src/AmazonBedrock/Requests/Identities/CreateOauth2CredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateOauth2CredentialProviderResponse](src/AmazonBedrock/Models/CreateOauth2CredentialProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateOauth2CredentialProviderError](src/AmazonBedrock/Errors/CreateOauth2CredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePaymentCredentialProviderResponse&gt; CreatePaymentCredentialProvider(CreatePaymentCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new payment credential provider for storing authentication credentials used by payment connectors to communicate with external payment providers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.CreatePaymentCredentialProvider(
        new CreatePaymentCredentialProviderRequest());
    // TODO: Handle 'response' of type CreatePaymentCredentialProviderResponse
}
catch (ApiException<CreatePaymentCredentialProviderError> ex)
{
    if (ex.Error.TryGetDecryptionFailure(out var error))
    {
        // TODO: Handle 'error' of type DecryptionFailure
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePaymentCredentialProviderRequest](src/AmazonBedrock/Requests/Identities/CreatePaymentCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePaymentCredentialProviderResponse](src/AmazonBedrock/Models/CreatePaymentCredentialProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreatePaymentCredentialProviderError](src/AmazonBedrock/Errors/CreatePaymentCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateWorkloadIdentityResponse&gt; CreateWorkloadIdentity(CreateWorkloadIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new workload identity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.CreateWorkloadIdentity(new CreateWorkloadIdentityRequest());
    // TODO: Handle 'response' of type CreateWorkloadIdentityResponse
}
catch (ApiException<CreateWorkloadIdentityError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWorkloadIdentityRequest](src/AmazonBedrock/Requests/Identities/CreateWorkloadIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWorkloadIdentityResponse](src/AmazonBedrock/Models/CreateWorkloadIdentityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateWorkloadIdentityError](src/AmazonBedrock/Errors/CreateWorkloadIdentityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteApiKeyCredentialProvider(DeleteApiKeyCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an API key credential provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.DeleteApiKeyCredentialProvider(new DeleteApiKeyCredentialProviderRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteApiKeyCredentialProviderError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApiKeyCredentialProviderRequest](src/AmazonBedrock/Requests/Identities/DeleteApiKeyCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteApiKeyCredentialProviderError](src/AmazonBedrock/Errors/DeleteApiKeyCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteConsentPortal(DeleteConsentPortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a consent portal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.DeleteConsentPortal(new DeleteConsentPortalRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteConsentPortalError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConsentPortalRequest](src/AmazonBedrock/Requests/Identities/DeleteConsentPortalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteConsentPortalError](src/AmazonBedrock/Errors/DeleteConsentPortalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteOauth2CredentialProvider(DeleteOauth2CredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an OAuth2 credential provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.DeleteOauth2CredentialProvider(new DeleteOauth2CredentialProviderRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteOauth2CredentialProviderError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteOauth2CredentialProviderRequest](src/AmazonBedrock/Requests/Identities/DeleteOauth2CredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteOauth2CredentialProviderError](src/AmazonBedrock/Errors/DeleteOauth2CredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePaymentCredentialProvider(DeletePaymentCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a payment credential provider and its associated stored credentials.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.DeletePaymentCredentialProvider(
        new DeletePaymentCredentialProviderRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePaymentCredentialProviderError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePaymentCredentialProviderRequest](src/AmazonBedrock/Requests/Identities/DeletePaymentCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeletePaymentCredentialProviderError](src/AmazonBedrock/Errors/DeletePaymentCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteWorkloadIdentity(DeleteWorkloadIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a workload identity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.DeleteWorkloadIdentity(new DeleteWorkloadIdentityRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteWorkloadIdentityError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWorkloadIdentityRequest](src/AmazonBedrock/Requests/Identities/DeleteWorkloadIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteWorkloadIdentityError](src/AmazonBedrock/Errors/DeleteWorkloadIdentityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetApiKeyCredentialProviderResponse&gt; GetApiKeyCredentialProvider(GetApiKeyCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an API key credential provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetApiKeyCredentialProvider(new GetApiKeyCredentialProviderRequest());
    // TODO: Handle 'response' of type GetApiKeyCredentialProviderResponse
}
catch (ApiException<GetApiKeyCredentialProviderError> ex)
{
    if (ex.Error.TryGetDecryptionFailure(out var error))
    {
        // TODO: Handle 'error' of type DecryptionFailure
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApiKeyCredentialProviderRequest](src/AmazonBedrock/Requests/Identities/GetApiKeyCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetApiKeyCredentialProviderResponse](src/AmazonBedrock/Models/GetApiKeyCredentialProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetApiKeyCredentialProviderError](src/AmazonBedrock/Errors/GetApiKeyCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConsentPortalResponse&gt; GetConsentPortal(GetConsentPortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a consent portal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetConsentPortal(new GetConsentPortalRequest());
    // TODO: Handle 'response' of type GetConsentPortalResponse
}
catch (ApiException<GetConsentPortalError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConsentPortalRequest](src/AmazonBedrock/Requests/Identities/GetConsentPortalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConsentPortalResponse](src/AmazonBedrock/Models/GetConsentPortalResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetConsentPortalError](src/AmazonBedrock/Errors/GetConsentPortalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOauth2CredentialProviderResponse&gt; GetOauth2CredentialProvider(GetOauth2CredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an OAuth2 credential provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetOauth2CredentialProvider(new GetOauth2CredentialProviderRequest());
    // TODO: Handle 'response' of type GetOauth2CredentialProviderResponse
}
catch (ApiException<GetOauth2CredentialProviderError> ex)
{
    if (ex.Error.TryGetDecryptionFailure(out var error))
    {
        // TODO: Handle 'error' of type DecryptionFailure
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOauth2CredentialProviderRequest](src/AmazonBedrock/Requests/Identities/GetOauth2CredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOauth2CredentialProviderResponse](src/AmazonBedrock/Models/GetOauth2CredentialProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetOauth2CredentialProviderError](src/AmazonBedrock/Errors/GetOauth2CredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPaymentCredentialProviderResponse&gt; GetPaymentCredentialProvider(GetPaymentCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific payment credential provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetPaymentCredentialProvider(new GetPaymentCredentialProviderRequest());
    // TODO: Handle 'response' of type GetPaymentCredentialProviderResponse
}
catch (ApiException<GetPaymentCredentialProviderError> ex)
{
    if (ex.Error.TryGetDecryptionFailure(out var error))
    {
        // TODO: Handle 'error' of type DecryptionFailure
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentCredentialProviderRequest](src/AmazonBedrock/Requests/Identities/GetPaymentCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPaymentCredentialProviderResponse](src/AmazonBedrock/Models/GetPaymentCredentialProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPaymentCredentialProviderError](src/AmazonBedrock/Errors/GetPaymentCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourceApiKeyResponse&gt; GetResourceApiKey(GetResourceApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the API key associated with an API key credential provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetResourceApiKey(new GetResourceApiKeyRequest());
    // TODO: Handle 'response' of type GetResourceApiKeyResponse
}
catch (ApiException<GetResourceApiKeyError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceApiKeyRequest](src/AmazonBedrock/Requests/Identities/GetResourceApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourceApiKeyResponse](src/AmazonBedrock/Models/GetResourceApiKeyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetResourceApiKeyError](src/AmazonBedrock/Errors/GetResourceApiKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourceOauth2TokenResponse&gt; GetResourceOauth2Token(GetResourceOauth2TokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the OAuth 2.0 token of the provided resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetResourceOauth2Token(new GetResourceOauth2TokenRequest());
    // TODO: Handle 'response' of type GetResourceOauth2TokenResponse
}
catch (ApiException<GetResourceOauth2TokenError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceOauth2TokenRequest](src/AmazonBedrock/Requests/Identities/GetResourceOauth2TokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourceOauth2TokenResponse](src/AmazonBedrock/Models/GetResourceOauth2TokenResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetResourceOauth2TokenError](src/AmazonBedrock/Errors/GetResourceOauth2TokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourcePaymentTokenResponse&gt; GetResourcePaymentToken(GetResourcePaymentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates authentication tokens for payment providers that use vendor-specific authentication mechanisms.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetResourcePaymentToken(new GetResourcePaymentTokenRequest());
    // TODO: Handle 'response' of type GetResourcePaymentTokenResponse
}
catch (ApiException<GetResourcePaymentTokenError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcePaymentTokenRequest](src/AmazonBedrock/Requests/Identities/GetResourcePaymentTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourcePaymentTokenResponse](src/AmazonBedrock/Models/GetResourcePaymentTokenResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetResourcePaymentTokenError](src/AmazonBedrock/Errors/GetResourcePaymentTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetTokenVaultResponse&gt; GetTokenVault(GetTokenVaultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a token vault.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetTokenVault(new GetTokenVaultRequest());
    // TODO: Handle 'response' of type GetTokenVaultResponse
}
catch (ApiException<GetTokenVaultError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTokenVaultRequest](src/AmazonBedrock/Requests/Identities/GetTokenVaultRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTokenVaultResponse](src/AmazonBedrock/Models/GetTokenVaultResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetTokenVaultError](src/AmazonBedrock/Errors/GetTokenVaultError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWorkloadAccessTokenResponse&gt; GetWorkloadAccessToken(GetWorkloadAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains a workload access token for agentic workloads not acting on behalf of a user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetWorkloadAccessToken(new GetWorkloadAccessTokenRequest());
    // TODO: Handle 'response' of type GetWorkloadAccessTokenResponse
}
catch (ApiException<GetWorkloadAccessTokenError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkloadAccessTokenRequest](src/AmazonBedrock/Requests/Identities/GetWorkloadAccessTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWorkloadAccessTokenResponse](src/AmazonBedrock/Models/GetWorkloadAccessTokenResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetWorkloadAccessTokenError](src/AmazonBedrock/Errors/GetWorkloadAccessTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWorkloadAccessTokenForJwtResponse&gt; GetWorkloadAccessTokenForJwt(GetWorkloadAccessTokenForJwtRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains a workload access token for agentic workloads acting on behalf of a user, using a JWT token.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetWorkloadAccessTokenForJwt(new GetWorkloadAccessTokenForJwtRequest());
    // TODO: Handle 'response' of type GetWorkloadAccessTokenForJwtResponse
}
catch (ApiException<GetWorkloadAccessTokenForJwtError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkloadAccessTokenForJwtRequest](src/AmazonBedrock/Requests/Identities/GetWorkloadAccessTokenForJwtRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWorkloadAccessTokenForJwtResponse](src/AmazonBedrock/Models/GetWorkloadAccessTokenForJwtResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetWorkloadAccessTokenForJwtError](src/AmazonBedrock/Errors/GetWorkloadAccessTokenForJwtError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWorkloadAccessTokenForUserIdResponse&gt; GetWorkloadAccessTokenForUserId(GetWorkloadAccessTokenForUserIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Obtains a workload access token for agentic workloads acting on behalf of a user, using the user's ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetWorkloadAccessTokenForUserId(
        new GetWorkloadAccessTokenForUserIdRequest());
    // TODO: Handle 'response' of type GetWorkloadAccessTokenForUserIdResponse
}
catch (ApiException<GetWorkloadAccessTokenForUserIdError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkloadAccessTokenForUserIdRequest](src/AmazonBedrock/Requests/Identities/GetWorkloadAccessTokenForUserIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWorkloadAccessTokenForUserIdResponse](src/AmazonBedrock/Models/GetWorkloadAccessTokenForUserIdResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetWorkloadAccessTokenForUserIdError](src/AmazonBedrock/Errors/GetWorkloadAccessTokenForUserIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWorkloadIdentityResponse&gt; GetWorkloadIdentity(GetWorkloadIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a workload identity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.GetWorkloadIdentity(new GetWorkloadIdentityRequest());
    // TODO: Handle 'response' of type GetWorkloadIdentityResponse
}
catch (ApiException<GetWorkloadIdentityError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkloadIdentityRequest](src/AmazonBedrock/Requests/Identities/GetWorkloadIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWorkloadIdentityResponse](src/AmazonBedrock/Models/GetWorkloadIdentityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetWorkloadIdentityError](src/AmazonBedrock/Errors/GetWorkloadIdentityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListApiKeyCredentialProvidersResponse&gt; ListApiKeyCredentialProviders(ListApiKeyCredentialProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all API key credential providers in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.ListApiKeyCredentialProviders(new ListApiKeyCredentialProvidersRequest());
    // TODO: Handle 'response' of type ListApiKeyCredentialProvidersResponse
}
catch (ApiException<ListApiKeyCredentialProvidersError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApiKeyCredentialProvidersRequest](src/AmazonBedrock/Requests/Identities/ListApiKeyCredentialProvidersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListApiKeyCredentialProvidersResponse](src/AmazonBedrock/Models/ListApiKeyCredentialProvidersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListApiKeyCredentialProvidersError](src/AmazonBedrock/Errors/ListApiKeyCredentialProvidersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConsentPortalsResponse&gt; ListConsentPortals(ListConsentPortalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the consent portals in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.ListConsentPortals(new ListConsentPortalsRequest());
    // TODO: Handle 'response' of type ListConsentPortalsResponse
}
catch (ApiException<ListConsentPortalsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConsentPortalsRequest](src/AmazonBedrock/Requests/Identities/ListConsentPortalsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConsentPortalsResponse](src/AmazonBedrock/Models/ListConsentPortalsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListConsentPortalsError](src/AmazonBedrock/Errors/ListConsentPortalsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOauth2CredentialProvidersResponse&gt; ListOauth2CredentialProviders(ListOauth2CredentialProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all OAuth2 credential providers in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.ListOauth2CredentialProviders(new ListOauth2CredentialProvidersRequest());
    // TODO: Handle 'response' of type ListOauth2CredentialProvidersResponse
}
catch (ApiException<ListOauth2CredentialProvidersError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOauth2CredentialProvidersRequest](src/AmazonBedrock/Requests/Identities/ListOauth2CredentialProvidersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOauth2CredentialProvidersResponse](src/AmazonBedrock/Models/ListOauth2CredentialProvidersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListOauth2CredentialProvidersError](src/AmazonBedrock/Errors/ListOauth2CredentialProvidersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPaymentCredentialProvidersResponse&gt; ListPaymentCredentialProviders(ListPaymentCredentialProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all payment credential providers in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.ListPaymentCredentialProviders(new ListPaymentCredentialProvidersRequest());
    // TODO: Handle 'response' of type ListPaymentCredentialProvidersResponse
}
catch (ApiException<ListPaymentCredentialProvidersError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPaymentCredentialProvidersRequest](src/AmazonBedrock/Requests/Identities/ListPaymentCredentialProvidersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPaymentCredentialProvidersResponse](src/AmazonBedrock/Models/ListPaymentCredentialProvidersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPaymentCredentialProvidersError](src/AmazonBedrock/Errors/ListPaymentCredentialProvidersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWorkloadIdentitiesResponse&gt; ListWorkloadIdentities(ListWorkloadIdentitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all workload identities in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.ListWorkloadIdentities(new ListWorkloadIdentitiesRequest());
    // TODO: Handle 'response' of type ListWorkloadIdentitiesResponse
}
catch (ApiException<ListWorkloadIdentitiesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWorkloadIdentitiesRequest](src/AmazonBedrock/Requests/Identities/ListWorkloadIdentitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWorkloadIdentitiesResponse](src/AmazonBedrock/Models/ListWorkloadIdentitiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListWorkloadIdentitiesError](src/AmazonBedrock/Errors/ListWorkloadIdentitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResetTokenVaultKeyMaterialResponse&gt; ResetTokenVaultKeyMaterial(ResetTokenVaultKeyMaterialRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resets the key material for a token vault whose customer managed KMS key has been deleted, and re-encrypts the token vault with an Amazon Web Services managed key so that you can use the token vault again. This operation can't be undone. The reset permanently deletes the OAuth2 access tokens and refresh tokens stored in the token vault, including tokens obtained through all supported flows. After the reset, your agents must complete these flows again to get new tokens, and for user-delegated flows your users must authorize access again. The reset doesn't delete your credential providers or their configuration. You can reset a token vault only if its customer managed key has been deleted. If the key still exists, including when it's disabled or scheduled for deletion, this operation returns a ValidationException. To use the token vault again, enable the key or cancel its scheduled deletion in KMS. To switch to a different key, use SetTokenVaultCMK.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.ResetTokenVaultKeyMaterial(new ResetTokenVaultKeyMaterialRequest());
    // TODO: Handle 'response' of type ResetTokenVaultKeyMaterialResponse
}
catch (ApiException<ResetTokenVaultKeyMaterialError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetTokenVaultKeyMaterialRequest](src/AmazonBedrock/Requests/Identities/ResetTokenVaultKeyMaterialRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResetTokenVaultKeyMaterialResponse](src/AmazonBedrock/Models/ResetTokenVaultKeyMaterialResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ResetTokenVaultKeyMaterialError](src/AmazonBedrock/Errors/ResetTokenVaultKeyMaterialError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SetTokenVaultCmkResponse&gt; SetTokenVaultCmk(SetTokenVaultCmkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the customer master key (CMK) for a token vault.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.SetTokenVaultCmk(new SetTokenVaultCmkRequest());
    // TODO: Handle 'response' of type SetTokenVaultCmkResponse
}
catch (ApiException<SetTokenVaultCmkError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetTokenVaultCmkRequest](src/AmazonBedrock/Requests/Identities/SetTokenVaultCmkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SetTokenVaultCmkResponse](src/AmazonBedrock/Models/SetTokenVaultCmkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[SetTokenVaultCmkError](src/AmazonBedrock/Errors/SetTokenVaultCmkError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateApiKeyCredentialProviderResponse&gt; UpdateApiKeyCredentialProvider(UpdateApiKeyCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing API key credential provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.UpdateApiKeyCredentialProvider(new UpdateApiKeyCredentialProviderRequest());
    // TODO: Handle 'response' of type UpdateApiKeyCredentialProviderResponse
}
catch (ApiException<UpdateApiKeyCredentialProviderError> ex)
{
    if (ex.Error.TryGetDecryptionFailure(out var error))
    {
        // TODO: Handle 'error' of type DecryptionFailure
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApiKeyCredentialProviderRequest](src/AmazonBedrock/Requests/Identities/UpdateApiKeyCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateApiKeyCredentialProviderResponse](src/AmazonBedrock/Models/UpdateApiKeyCredentialProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateApiKeyCredentialProviderError](src/AmazonBedrock/Errors/UpdateApiKeyCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConsentPortalResponse&gt; UpdateConsentPortal(UpdateConsentPortalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing consent portal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.UpdateConsentPortal(new UpdateConsentPortalRequest());
    // TODO: Handle 'response' of type UpdateConsentPortalResponse
}
catch (ApiException<UpdateConsentPortalError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConsentPortalRequest](src/AmazonBedrock/Requests/Identities/UpdateConsentPortalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConsentPortalResponse](src/AmazonBedrock/Models/UpdateConsentPortalResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateConsentPortalError](src/AmazonBedrock/Errors/UpdateConsentPortalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateOauth2CredentialProviderResponse&gt; UpdateOauth2CredentialProvider(UpdateOauth2CredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing OAuth2 credential provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.UpdateOauth2CredentialProvider(new UpdateOauth2CredentialProviderRequest());
    // TODO: Handle 'response' of type UpdateOauth2CredentialProviderResponse
}
catch (ApiException<UpdateOauth2CredentialProviderError> ex)
{
    if (ex.Error.TryGetDecryptionFailure(out var error))
    {
        // TODO: Handle 'error' of type DecryptionFailure
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateOauth2CredentialProviderRequest](src/AmazonBedrock/Requests/Identities/UpdateOauth2CredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateOauth2CredentialProviderResponse](src/AmazonBedrock/Models/UpdateOauth2CredentialProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateOauth2CredentialProviderError](src/AmazonBedrock/Errors/UpdateOauth2CredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePaymentCredentialProviderResponse&gt; UpdatePaymentCredentialProvider(UpdatePaymentCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing payment credential provider with new authentication credentials.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.UpdatePaymentCredentialProvider(
        new UpdatePaymentCredentialProviderRequest());
    // TODO: Handle 'response' of type UpdatePaymentCredentialProviderResponse
}
catch (ApiException<UpdatePaymentCredentialProviderError> ex)
{
    if (ex.Error.TryGetDecryptionFailure(out var error))
    {
        // TODO: Handle 'error' of type DecryptionFailure
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePaymentCredentialProviderRequest](src/AmazonBedrock/Requests/Identities/UpdatePaymentCredentialProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePaymentCredentialProviderResponse](src/AmazonBedrock/Models/UpdatePaymentCredentialProviderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdatePaymentCredentialProviderError](src/AmazonBedrock/Errors/UpdatePaymentCredentialProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateWorkloadIdentityResponse&gt; UpdateWorkloadIdentity(UpdateWorkloadIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing workload identity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Identities.UpdateWorkloadIdentity(new UpdateWorkloadIdentityRequest());
    // TODO: Handle 'response' of type UpdateWorkloadIdentityResponse
}
catch (ApiException<UpdateWorkloadIdentityError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWorkloadIdentityRequest](src/AmazonBedrock/Requests/Identities/UpdateWorkloadIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateWorkloadIdentityResponse](src/AmazonBedrock/Models/UpdateWorkloadIdentityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateWorkloadIdentityError](src/AmazonBedrock/Errors/UpdateWorkloadIdentityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ImportedModels

> Source: [ImportedModels](src/AmazonBedrock/Api/ImportedModels.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteImportedModel(DeleteImportedModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a custom model that you imported earlier. For more information, see Import a customized model in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ImportedModels.DeleteImportedModel(new DeleteImportedModelRequest
    {
        ModelIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteImportedModelError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteImportedModelRequest](src/AmazonBedrock/Requests/ImportedModels/DeleteImportedModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteImportedModelError](src/AmazonBedrock/Errors/DeleteImportedModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetImportedModelResponse&gt; GetImportedModel(GetImportedModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets properties associated with a customized model you imported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ImportedModels.GetImportedModel(new GetImportedModelRequest
    {
        ModelIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetImportedModelResponse
}
catch (ApiException<GetImportedModelError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetImportedModelRequest](src/AmazonBedrock/Requests/ImportedModels/GetImportedModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetImportedModelResponse](src/AmazonBedrock/Models/GetImportedModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetImportedModelError](src/AmazonBedrock/Errors/GetImportedModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListImportedModelsResponse&gt; ListImportedModels(ListImportedModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of models you've imported. You can filter the results to return based on one or more criteria. For more information, see Import a customized model in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ImportedModels.ListImportedModels(new ListImportedModelsRequest());
    // TODO: Handle 'response' of type ListImportedModelsResponse
}
catch (ApiException<ListImportedModelsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListImportedModelsRequest](src/AmazonBedrock/Requests/ImportedModels/ListImportedModelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListImportedModelsResponse](src/AmazonBedrock/Models/ListImportedModelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListImportedModelsError](src/AmazonBedrock/Errors/ListImportedModelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Inference

> Source: [Inference](src/AmazonBedrock/Api/Inference.cs)

<details>
<summary><code>Task&lt;InvokeModelResponse&gt; InvokeModel(InvokeModelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invokes the specified Amazon Bedrock model to run inference using the prompt and inference parameters provided in the request body. You use model inference to generate text, images, and embeddings. For example code, see Invoke model code examples in the Amazon Bedrock User Guide. This operation requires permission for the bedrock:InvokeModel action. To deny all inference access to resources that you specify in the modelId field, you need to deny access to the bedrock:InvokeModel and bedrock:InvokeModelWithResponseStream actions. Doing this also denies access to the resource through the Converse API actions (Converse and ConverseStream). For more information see Deny access for inference on specific models. For troubleshooting some of the common errors you might encounter when using the InvokeModel API, see Troubleshooting Amazon Bedrock API Error Codes in the Amazon Bedrock User Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Inference.InvokeModel(new InvokeModelRequest { ModelId = "some example string" });
    // TODO: Handle 'response' of type InvokeModelResponse
}
catch (ApiException<InvokeModelError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeModelRequest](src/AmazonBedrock/Requests/Inference/InvokeModelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeModelResponse](src/AmazonBedrock/Models/InvokeModelResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeModelError](src/AmazonBedrock/Errors/InvokeModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeModelWithResponseStreamResponse&gt; InvokeModelWithResponseStream(InvokeModelWithResponseStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invoke the specified Amazon Bedrock model to run inference using the prompt and inference parameters provided in the request body. The response is returned in a stream. To see if a model supports streaming, call GetFoundationModel and check the responseStreamingSupported field in the response. The CLI doesn't support streaming operations in Amazon Bedrock, including InvokeModelWithResponseStream. For example code, see Invoke model with streaming code example in the Amazon Bedrock User Guide. This operation requires permissions to perform the bedrock:InvokeModelWithResponseStream action. To deny all inference access to resources that you specify in the modelId field, you need to deny access to the bedrock:InvokeModel and bedrock:InvokeModelWithResponseStream actions. Doing this also denies access to the resource through the Converse API actions (Converse and ConverseStream). For more information see Deny access for inference on specific models. For troubleshooting some of the common errors you might encounter when using the InvokeModelWithResponseStream API, see Troubleshooting Amazon Bedrock API Error Codes in the Amazon Bedrock User Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Inference.InvokeModelWithResponseStream(new InvokeModelWithResponseStreamRequest
    {
        ModelId = "some example string",
    });
    // TODO: Handle 'response' of type InvokeModelWithResponseStreamResponse
}
catch (ApiException<InvokeModelWithResponseStreamError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeModelWithResponseStreamRequest](src/AmazonBedrock/Requests/Inference/InvokeModelWithResponseStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeModelWithResponseStreamResponse](src/AmazonBedrock/Models/InvokeModelWithResponseStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeModelWithResponseStreamError](src/AmazonBedrock/Errors/InvokeModelWithResponseStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## InferenceProfiles

> Source: [InferenceProfiles](src/AmazonBedrock/Api/InferenceProfiles.cs)

<details>
<summary><code>Task&lt;CreateInferenceProfileResponse&gt; CreateInferenceProfile(CreateInferenceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an application inference profile to track metrics and costs when invoking a model. To create an application inference profile for a foundation model in one region, specify the ARN of the model in that region. To create an application inference profile for a foundation model across multiple regions, specify the ARN of the system-defined inference profile that contains the regions that you want to route requests to. For more information, see Increase throughput and resilience with cross-region inference in Amazon Bedrock. in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InferenceProfiles.CreateInferenceProfile(new CreateInferenceProfileRequest());
    // TODO: Handle 'response' of type CreateInferenceProfileResponse
}
catch (ApiException<CreateInferenceProfileError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInferenceProfileRequest](src/AmazonBedrock/Requests/InferenceProfiles/CreateInferenceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateInferenceProfileResponse](src/AmazonBedrock/Models/CreateInferenceProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateInferenceProfileError](src/AmazonBedrock/Errors/CreateInferenceProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteInferenceProfile(DeleteInferenceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an application inference profile. For more information, see Increase throughput and resilience with cross-region inference in Amazon Bedrock. in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InferenceProfiles.DeleteInferenceProfile(new DeleteInferenceProfileRequest
    {
        InferenceProfileIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteInferenceProfileError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInferenceProfileRequest](src/AmazonBedrock/Requests/InferenceProfiles/DeleteInferenceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteInferenceProfileError](src/AmazonBedrock/Errors/DeleteInferenceProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetInferenceProfileResponse&gt; GetInferenceProfile(GetInferenceProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an inference profile. For more information, see Increase throughput and resilience with cross-region inference in Amazon Bedrock. in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InferenceProfiles.GetInferenceProfile(new GetInferenceProfileRequest
    {
        InferenceProfileIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetInferenceProfileResponse
}
catch (ApiException<GetInferenceProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInferenceProfileRequest](src/AmazonBedrock/Requests/InferenceProfiles/GetInferenceProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetInferenceProfileResponse](src/AmazonBedrock/Models/GetInferenceProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetInferenceProfileError](src/AmazonBedrock/Errors/GetInferenceProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInferenceProfilesResponse&gt; ListInferenceProfiles(ListInferenceProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of inference profiles that you can use. For more information, see Increase throughput and resilience with cross-region inference in Amazon Bedrock. in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InferenceProfiles.ListInferenceProfiles(new ListInferenceProfilesRequest());
    // TODO: Handle 'response' of type ListInferenceProfilesResponse
}
catch (ApiException<ListInferenceProfilesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInferenceProfilesRequest](src/AmazonBedrock/Requests/InferenceProfiles/ListInferenceProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInferenceProfilesResponse](src/AmazonBedrock/Models/ListInferenceProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListInferenceProfilesError](src/AmazonBedrock/Errors/ListInferenceProfilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ingestionjobs

> Source: [Ingestionjobs](src/AmazonBedrock/Api/Ingestionjobs.cs)

<details>
<summary><code>Task&lt;GetIngestionJobResponse&gt; GetIngestionJob(GetIngestionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a data ingestion job. Data sources are ingested into your knowledge base so that Large Language Models (LLMs) can use your data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ingestionjobs.GetIngestionJob(new GetIngestionJobRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
        IngestionJobId = "some example string",
    });
    // TODO: Handle 'response' of type GetIngestionJobResponse
}
catch (ApiException<GetIngestionJobError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIngestionJobRequest](src/AmazonBedrock/Requests/Ingestionjobs/GetIngestionJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIngestionJobResponse](src/AmazonBedrock/Models/GetIngestionJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetIngestionJobError](src/AmazonBedrock/Errors/GetIngestionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIngestionJobsResponse&gt; ListIngestionJobs(ListIngestionJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the data ingestion jobs for a data source. The list also includes information about each job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ingestionjobs.ListIngestionJobs(new ListIngestionJobsRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
    });
    // TODO: Handle 'response' of type ListIngestionJobsResponse
}
catch (ApiException<ListIngestionJobsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIngestionJobsRequest](src/AmazonBedrock/Requests/Ingestionjobs/ListIngestionJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIngestionJobsResponse](src/AmazonBedrock/Models/ListIngestionJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListIngestionJobsError](src/AmazonBedrock/Errors/ListIngestionJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartIngestionJobResponse&gt; StartIngestionJob(StartIngestionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Begins a data ingestion job. Data sources are ingested into your knowledge base so that Large Language Models (LLMs) can use your data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ingestionjobs.StartIngestionJob(new StartIngestionJobRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
    });
    // TODO: Handle 'response' of type StartIngestionJobResponse
}
catch (ApiException<StartIngestionJobError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartIngestionJobRequest](src/AmazonBedrock/Requests/Ingestionjobs/StartIngestionJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartIngestionJobResponse](src/AmazonBedrock/Models/StartIngestionJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StartIngestionJobError](src/AmazonBedrock/Errors/StartIngestionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Invocations

> Source: [Invocations](src/AmazonBedrock/Api/Invocations.cs)

<details>
<summary><code>Task&lt;CreateInvocationResponse&gt; CreateInvocation(CreateInvocationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new invocation within a session. An invocation groups the related invocation steps that store the content from a conversation. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions. Related APIs ListInvocations ListSessions GetSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invocations.CreateInvocation(new CreateInvocationRequest
    {
        SessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateInvocationResponse
}
catch (ApiException<CreateInvocationError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInvocationRequest](src/AmazonBedrock/Requests/Invocations/CreateInvocationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateInvocationResponse](src/AmazonBedrock/Models/CreateInvocationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateInvocationError](src/AmazonBedrock/Errors/CreateInvocationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAgentCardResponse&gt; GetAgentCard(GetAgentCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the A2A agent card associated with an AgentCore Runtime agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invocations.GetAgentCard(new GetAgentCardRequest
    {
        AgentRuntimeArn = "some example string",
    });
    // TODO: Handle 'response' of type GetAgentCardResponse
}
catch (ApiException<GetAgentCardError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentCardRequest](src/AmazonBedrock/Requests/Invocations/GetAgentCardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentCardResponse](src/AmazonBedrock/Models/GetAgentCardResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAgentCardError](src/AmazonBedrock/Errors/GetAgentCardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeAgentRuntimeResponse&gt; InvokeAgentRuntime(InvokeAgentRuntimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a request to an agent or tool hosted in an Amazon Bedrock AgentCore Runtime and receives responses in real-time. To invoke an agent, you can specify either the AgentCore Runtime ARN or the agent ID with an account ID, and provide a payload containing your request. When you use the agent ID instead of the full ARN, you don't need to URL-encode the identifier. You can optionally specify a qualifier to target a specific endpoint of the agent. This operation supports streaming responses, allowing you to receive partial responses as they become available. We recommend using pagination to ensure that the operation returns quickly and successfully when processing large responses. For example code, see Invoke an AgentCore Runtime agent. If you're integrating your agent with OAuth, you can't use the Amazon Web Services SDK to call InvokeAgentRuntime. Instead, make a HTTPS request to InvokeAgentRuntime. For an example, see Authenticate and authorize with Inbound Auth and Outbound Auth. To use this operation, you must have the bedrock-agentcore:InvokeAgentRuntime permission. If you are making a call to InvokeAgentRuntime on behalf of a user ID with the X-Amzn-Bedrock-AgentCore-Runtime-U

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invocations.InvokeAgentRuntime(new InvokeAgentRuntimeRequest
    {
        AgentRuntimeArn = "some example string",
    });
    // TODO: Handle 'response' of type InvokeAgentRuntimeResponse
}
catch (ApiException<InvokeAgentRuntimeError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeAgentRuntimeRequest](src/AmazonBedrock/Requests/Invocations/InvokeAgentRuntimeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeAgentRuntimeResponse](src/AmazonBedrock/Models/InvokeAgentRuntimeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeAgentRuntimeError](src/AmazonBedrock/Errors/InvokeAgentRuntimeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInvocationsResponse&gt; ListInvocations(ListInvocationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all invocations associated with a specific session. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invocations.ListInvocations(new ListInvocationsRequest
    {
        SessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListInvocationsResponse
}
catch (ApiException<ListInvocationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInvocationsRequest](src/AmazonBedrock/Requests/Invocations/ListInvocationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInvocationsResponse](src/AmazonBedrock/Models/ListInvocationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListInvocationsError](src/AmazonBedrock/Errors/ListInvocationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Invocationsteps

> Source: [Invocationsteps](src/AmazonBedrock/Api/Invocationsteps.cs)

<details>
<summary><code>Task&lt;GetInvocationStepResponse&gt; GetInvocationStep(GetInvocationStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the details of a specific invocation step within an invocation in a session. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invocationsteps.GetInvocationStep(new GetInvocationStepRequest
    {
        InvocationStepId = "some example string",
        SessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetInvocationStepResponse
}
catch (ApiException<GetInvocationStepError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInvocationStepRequest](src/AmazonBedrock/Requests/Invocationsteps/GetInvocationStepRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetInvocationStepResponse](src/AmazonBedrock/Models/GetInvocationStepResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetInvocationStepError](src/AmazonBedrock/Errors/GetInvocationStepError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInvocationStepsResponse&gt; ListInvocationSteps(ListInvocationStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all invocation steps associated with a session and optionally, an invocation within the session. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invocationsteps.ListInvocationSteps(new ListInvocationStepsRequest
    {
        SessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListInvocationStepsResponse
}
catch (ApiException<ListInvocationStepsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInvocationStepsRequest](src/AmazonBedrock/Requests/Invocationsteps/ListInvocationStepsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInvocationStepsResponse](src/AmazonBedrock/Models/ListInvocationStepsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListInvocationStepsError](src/AmazonBedrock/Errors/ListInvocationStepsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutInvocationStepResponse&gt; PutInvocationStep(PutInvocationStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add an invocation step to an invocation in a session. An invocation step stores fine-grained state checkpoints, including text and images, for each interaction. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions. Related APIs: GetInvocationStep ListInvocationSteps ListInvocations ListSessions

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invocationsteps.PutInvocationStep(new PutInvocationStepRequest
    {
        SessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type PutInvocationStepResponse
}
catch (ApiException<PutInvocationStepError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutInvocationStepRequest](src/AmazonBedrock/Requests/Invocationsteps/PutInvocationStepRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutInvocationStepResponse](src/AmazonBedrock/Models/PutInvocationStepResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[PutInvocationStepError](src/AmazonBedrock/Errors/PutInvocationStepError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## KnowledgeBases

> Source: [KnowledgeBases](src/AmazonBedrock/Api/KnowledgeBases.cs)

<details>
<summary><code>Task&lt;AssociateAgentKnowledgeBaseResponse&gt; AssociateAgentKnowledgeBase(AssociateAgentKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a knowledge base with an agent. If a knowledge base is associated and its indexState is set to Enabled, the agent queries the knowledge base for information to augment its response to the user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KnowledgeBases.AssociateAgentKnowledgeBase(new AssociateAgentKnowledgeBaseRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
    });
    // TODO: Handle 'response' of type AssociateAgentKnowledgeBaseResponse
}
catch (ApiException<AssociateAgentKnowledgeBaseError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateAgentKnowledgeBaseRequest](src/AmazonBedrock/Requests/KnowledgeBases/AssociateAgentKnowledgeBaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociateAgentKnowledgeBaseResponse](src/AmazonBedrock/Models/AssociateAgentKnowledgeBaseResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[AssociateAgentKnowledgeBaseError](src/AmazonBedrock/Errors/AssociateAgentKnowledgeBaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateKnowledgeBaseResponse&gt; CreateKnowledgeBase(CreateKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a knowledge base. A knowledge base contains your data sources so that Large Language Models (LLMs) can use your data. To create a knowledge base, you must first set up your data sources and configure a supported vector store. For more information, see Set up a knowledge base. To create a managed knowledge base, provide a managedKnowledgeBaseConfiguration during creation. For more information, see Build a managed knowledge base. Provide the name and an optional description. Provide the Amazon Resource Name (ARN) with permissions to create a knowledge base in the roleArn field. For managed knowledge bases, set embeddingModelType to MANAGED to use the service-managed embedding model, or CUSTOM with an embeddingModelArn to use your own. To use your own KMS key for encryption, provide the ARN in serverSideEncryptionConfiguration. No vector store configuration is required for managed knowledge bases. For self-managed knowledge bases, provide the embedding model to use in the embeddingModelArn field in the knowledgeBaseConfiguration object. For self-managed knowledge bases, provide the configuration for your vector store in the storageConfiguration object. For an Amazon OpenSearch

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KnowledgeBases.CreateKnowledgeBase(new CreateKnowledgeBaseRequest());
    // TODO: Handle 'response' of type CreateKnowledgeBaseResponse
}
catch (ApiException<CreateKnowledgeBaseError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateKnowledgeBaseRequest](src/AmazonBedrock/Requests/KnowledgeBases/CreateKnowledgeBaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateKnowledgeBaseResponse](src/AmazonBedrock/Models/CreateKnowledgeBaseResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateKnowledgeBaseError](src/AmazonBedrock/Errors/CreateKnowledgeBaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteKnowledgeBaseResponse&gt; DeleteKnowledgeBase(DeleteKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a knowledge base. Before deleting a knowledge base, you should disassociate the knowledge base from any agents that it is associated with by making a DisassociateAgentKnowledgeBase request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KnowledgeBases.DeleteKnowledgeBase(new DeleteKnowledgeBaseRequest
    {
        KnowledgeBaseId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteKnowledgeBaseResponse
}
catch (ApiException<DeleteKnowledgeBaseError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteKnowledgeBaseRequest](src/AmazonBedrock/Requests/KnowledgeBases/DeleteKnowledgeBaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteKnowledgeBaseResponse](src/AmazonBedrock/Models/DeleteKnowledgeBaseResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteKnowledgeBaseError](src/AmazonBedrock/Errors/DeleteKnowledgeBaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateAgentKnowledgeBase(DisassociateAgentKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a knowledge base from an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KnowledgeBases.DisassociateAgentKnowledgeBase(new DisassociateAgentKnowledgeBaseRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
        KnowledgeBaseId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateAgentKnowledgeBaseError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateAgentKnowledgeBaseRequest](src/AmazonBedrock/Requests/KnowledgeBases/DisassociateAgentKnowledgeBaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DisassociateAgentKnowledgeBaseError](src/AmazonBedrock/Errors/DisassociateAgentKnowledgeBaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAgentKnowledgeBaseResponse&gt; GetAgentKnowledgeBase(GetAgentKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a knowledge base associated with an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KnowledgeBases.GetAgentKnowledgeBase(new GetAgentKnowledgeBaseRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
        KnowledgeBaseId = "some example string",
    });
    // TODO: Handle 'response' of type GetAgentKnowledgeBaseResponse
}
catch (ApiException<GetAgentKnowledgeBaseError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentKnowledgeBaseRequest](src/AmazonBedrock/Requests/KnowledgeBases/GetAgentKnowledgeBaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentKnowledgeBaseResponse](src/AmazonBedrock/Models/GetAgentKnowledgeBaseResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAgentKnowledgeBaseError](src/AmazonBedrock/Errors/GetAgentKnowledgeBaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetKnowledgeBaseResponse&gt; GetKnowledgeBase(GetKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a knowledge base.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KnowledgeBases.GetKnowledgeBase(new GetKnowledgeBaseRequest
    {
        KnowledgeBaseId = "some example string",
    });
    // TODO: Handle 'response' of type GetKnowledgeBaseResponse
}
catch (ApiException<GetKnowledgeBaseError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetKnowledgeBaseRequest](src/AmazonBedrock/Requests/KnowledgeBases/GetKnowledgeBaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetKnowledgeBaseResponse](src/AmazonBedrock/Models/GetKnowledgeBaseResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetKnowledgeBaseError](src/AmazonBedrock/Errors/GetKnowledgeBaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAgentKnowledgeBasesResponse&gt; ListAgentKnowledgeBases(ListAgentKnowledgeBasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists knowledge bases associated with an agent and information about each one.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KnowledgeBases.ListAgentKnowledgeBases(new ListAgentKnowledgeBasesRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
    });
    // TODO: Handle 'response' of type ListAgentKnowledgeBasesResponse
}
catch (ApiException<ListAgentKnowledgeBasesError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAgentKnowledgeBasesRequest](src/AmazonBedrock/Requests/KnowledgeBases/ListAgentKnowledgeBasesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAgentKnowledgeBasesResponse](src/AmazonBedrock/Models/ListAgentKnowledgeBasesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAgentKnowledgeBasesError](src/AmazonBedrock/Errors/ListAgentKnowledgeBasesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListKnowledgeBasesResponse&gt; ListKnowledgeBases(ListKnowledgeBasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the knowledge bases in an account. The list also includesinformation about each knowledge base.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KnowledgeBases.ListKnowledgeBases(new ListKnowledgeBasesRequest());
    // TODO: Handle 'response' of type ListKnowledgeBasesResponse
}
catch (ApiException<ListKnowledgeBasesError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListKnowledgeBasesRequest](src/AmazonBedrock/Requests/KnowledgeBases/ListKnowledgeBasesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListKnowledgeBasesResponse](src/AmazonBedrock/Models/ListKnowledgeBasesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListKnowledgeBasesError](src/AmazonBedrock/Errors/ListKnowledgeBasesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAgentKnowledgeBaseResponse&gt; UpdateAgentKnowledgeBase(UpdateAgentKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration for a knowledge base that has been associated with an agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KnowledgeBases.UpdateAgentKnowledgeBase(new UpdateAgentKnowledgeBaseRequest
    {
        AgentId = "some example string",
        AgentVersion = "some example string",
        KnowledgeBaseId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAgentKnowledgeBaseResponse
}
catch (ApiException<UpdateAgentKnowledgeBaseError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAgentKnowledgeBaseRequest](src/AmazonBedrock/Requests/KnowledgeBases/UpdateAgentKnowledgeBaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAgentKnowledgeBaseResponse](src/AmazonBedrock/Models/UpdateAgentKnowledgeBaseResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateAgentKnowledgeBaseError](src/AmazonBedrock/Errors/UpdateAgentKnowledgeBaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateKnowledgeBaseResponse&gt; UpdateKnowledgeBase(UpdateKnowledgeBaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of a knowledge base with the fields that you specify. Because all fields will be overwritten, you must include the same values for fields that you want to keep the same. You can change the following fields: name description roleArn You can't change the knowledgeBaseConfiguration or storageConfiguration fields, so you must specify the same configurations as when you created the knowledge base. You can send a GetKnowledgeBase request and copy the same configurations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KnowledgeBases.UpdateKnowledgeBase(new UpdateKnowledgeBaseRequest
    {
        KnowledgeBaseId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateKnowledgeBaseResponse
}
catch (ApiException<UpdateKnowledgeBaseError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateKnowledgeBaseRequest](src/AmazonBedrock/Requests/KnowledgeBases/UpdateKnowledgeBaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateKnowledgeBaseResponse](src/AmazonBedrock/Models/UpdateKnowledgeBaseResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateKnowledgeBaseError](src/AmazonBedrock/Errors/UpdateKnowledgeBaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LibraryIngestionJobs

> Source: [LibraryIngestionJobs](src/AmazonBedrock/Api/LibraryIngestionJobs.cs)

<details>
<summary><code>Task&lt;GetDataAutomationLibraryIngestionJobResponse&gt; GetDataAutomationLibraryIngestionJob(GetDataAutomationLibraryIngestionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

API used to get status of data automation library ingestion job

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LibraryIngestionJobs.GetDataAutomationLibraryIngestionJob(
        new GetDataAutomationLibraryIngestionJobRequest
        {
            LibraryArn = "some example string",
            JobArn = "some example string",
        });
    // TODO: Handle 'response' of type GetDataAutomationLibraryIngestionJobResponse
}
catch (ApiException<GetDataAutomationLibraryIngestionJobError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataAutomationLibraryIngestionJobRequest](src/AmazonBedrock/Requests/LibraryIngestionJobs/GetDataAutomationLibraryIngestionJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataAutomationLibraryIngestionJobResponse](src/AmazonBedrock/Models/GetDataAutomationLibraryIngestionJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetDataAutomationLibraryIngestionJobError](src/AmazonBedrock/Errors/GetDataAutomationLibraryIngestionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeDataAutomationLibraryIngestionJobResponse&gt; InvokeDataAutomationLibraryIngestionJob(InvokeDataAutomationLibraryIngestionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Async API: Invoke data automation library ingestion job

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LibraryIngestionJobs.InvokeDataAutomationLibraryIngestionJob(
        new InvokeDataAutomationLibraryIngestionJobRequest { LibraryArn = "some example string" });
    // TODO: Handle 'response' of type InvokeDataAutomationLibraryIngestionJobResponse
}
catch (ApiException<InvokeDataAutomationLibraryIngestionJobError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeDataAutomationLibraryIngestionJobRequest](src/AmazonBedrock/Requests/LibraryIngestionJobs/InvokeDataAutomationLibraryIngestionJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeDataAutomationLibraryIngestionJobResponse](src/AmazonBedrock/Models/InvokeDataAutomationLibraryIngestionJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeDataAutomationLibraryIngestionJobError](src/AmazonBedrock/Errors/InvokeDataAutomationLibraryIngestionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataAutomationLibraryIngestionJobsResponse&gt; ListDataAutomationLibraryIngestionJobs(ListDataAutomationLibraryIngestionJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all data automation library ingestion jobs

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LibraryIngestionJobs.ListDataAutomationLibraryIngestionJobs(
        new ListDataAutomationLibraryIngestionJobsRequest { LibraryArn = "some example string" });
    // TODO: Handle 'response' of type ListDataAutomationLibraryIngestionJobsResponse
}
catch (ApiException<ListDataAutomationLibraryIngestionJobsError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataAutomationLibraryIngestionJobsRequest](src/AmazonBedrock/Requests/LibraryIngestionJobs/ListDataAutomationLibraryIngestionJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataAutomationLibraryIngestionJobsResponse](src/AmazonBedrock/Models/ListDataAutomationLibraryIngestionJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListDataAutomationLibraryIngestionJobsError](src/AmazonBedrock/Errors/ListDataAutomationLibraryIngestionJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LoggingApi

> Source: [LoggingApi](src/AmazonBedrock/Api/LoggingApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteModelInvocationLoggingConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete the invocation logging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.DeleteModelInvocationLoggingConfiguration();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteModelInvocationLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteModelInvocationLoggingConfigurationError](src/AmazonBedrock/Errors/DeleteModelInvocationLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetModelInvocationLoggingConfigurationResponse&gt; GetModelInvocationLoggingConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current configuration values for model invocation logging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.GetModelInvocationLoggingConfiguration();
    // TODO: Handle 'response' of type GetModelInvocationLoggingConfigurationResponse
}
catch (ApiException<GetModelInvocationLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetModelInvocationLoggingConfigurationResponse](src/AmazonBedrock/Models/GetModelInvocationLoggingConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetModelInvocationLoggingConfigurationError](src/AmazonBedrock/Errors/GetModelInvocationLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutModelInvocationLoggingConfiguration(PutModelInvocationLoggingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Set the configuration values for model invocation logging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LoggingApi.PutModelInvocationLoggingConfiguration(
        new PutModelInvocationLoggingConfigurationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutModelInvocationLoggingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutModelInvocationLoggingConfigurationRequest](src/AmazonBedrock/Requests/LoggingApi/PutModelInvocationLoggingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[PutModelInvocationLoggingConfigurationError](src/AmazonBedrock/Errors/PutModelInvocationLoggingConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MarketplaceModel

> Source: [MarketplaceModel](src/AmazonBedrock/Api/MarketplaceModel.cs)

<details>
<summary><code>Task&lt;CreateMarketplaceModelEndpointResponse&gt; CreateMarketplaceModelEndpoint(CreateMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an endpoint for a model from Amazon Bedrock Marketplace. The endpoint is hosted by Amazon SageMaker.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MarketplaceModel.CreateMarketplaceModelEndpoint(
        new CreateMarketplaceModelEndpointRequest());
    // TODO: Handle 'response' of type CreateMarketplaceModelEndpointResponse
}
catch (ApiException<CreateMarketplaceModelEndpointError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMarketplaceModelEndpointRequest](src/AmazonBedrock/Requests/MarketplaceModel/CreateMarketplaceModelEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMarketplaceModelEndpointResponse](src/AmazonBedrock/Models/CreateMarketplaceModelEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateMarketplaceModelEndpointError](src/AmazonBedrock/Errors/CreateMarketplaceModelEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteMarketplaceModelEndpoint(DeleteMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an endpoint for a model from Amazon Bedrock Marketplace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MarketplaceModel.DeleteMarketplaceModelEndpoint(
        new DeleteMarketplaceModelEndpointRequest { EndpointArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteMarketplaceModelEndpointError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMarketplaceModelEndpointRequest](src/AmazonBedrock/Requests/MarketplaceModel/DeleteMarketplaceModelEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteMarketplaceModelEndpointError](src/AmazonBedrock/Errors/DeleteMarketplaceModelEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMarketplaceModelEndpointResponse&gt; GetMarketplaceModelEndpoint(GetMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a specific endpoint for a model from Amazon Bedrock Marketplace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MarketplaceModel.GetMarketplaceModelEndpoint(new GetMarketplaceModelEndpointRequest
    {
        EndpointArn = "some example string",
    });
    // TODO: Handle 'response' of type GetMarketplaceModelEndpointResponse
}
catch (ApiException<GetMarketplaceModelEndpointError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMarketplaceModelEndpointRequest](src/AmazonBedrock/Requests/MarketplaceModel/GetMarketplaceModelEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMarketplaceModelEndpointResponse](src/AmazonBedrock/Models/GetMarketplaceModelEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetMarketplaceModelEndpointError](src/AmazonBedrock/Errors/GetMarketplaceModelEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMarketplaceModelEndpointsResponse&gt; ListMarketplaceModelEndpoints(ListMarketplaceModelEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the endpoints for models from Amazon Bedrock Marketplace in your Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MarketplaceModel.ListMarketplaceModelEndpoints(
        new ListMarketplaceModelEndpointsRequest());
    // TODO: Handle 'response' of type ListMarketplaceModelEndpointsResponse
}
catch (ApiException<ListMarketplaceModelEndpointsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMarketplaceModelEndpointsRequest](src/AmazonBedrock/Requests/MarketplaceModel/ListMarketplaceModelEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMarketplaceModelEndpointsResponse](src/AmazonBedrock/Models/ListMarketplaceModelEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListMarketplaceModelEndpointsError](src/AmazonBedrock/Errors/ListMarketplaceModelEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateMarketplaceModelEndpointResponse&gt; UpdateMarketplaceModelEndpoint(UpdateMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of an existing endpoint for a model from Amazon Bedrock Marketplace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MarketplaceModel.UpdateMarketplaceModelEndpoint(
        new UpdateMarketplaceModelEndpointRequest { EndpointArn = "some example string" });
    // TODO: Handle 'response' of type UpdateMarketplaceModelEndpointResponse
}
catch (ApiException<UpdateMarketplaceModelEndpointError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMarketplaceModelEndpointRequest](src/AmazonBedrock/Requests/MarketplaceModel/UpdateMarketplaceModelEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateMarketplaceModelEndpointResponse](src/AmazonBedrock/Models/UpdateMarketplaceModelEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateMarketplaceModelEndpointError](src/AmazonBedrock/Errors/UpdateMarketplaceModelEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Memories

> Source: [Memories](src/AmazonBedrock/Api/Memories.cs)

<details>
<summary><code>Task&lt;CreateMemoryOutput&gt; CreateMemory(CreateMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Amazon Bedrock AgentCore Memory resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memories.CreateMemory(new CreateMemoryRequest());
    // TODO: Handle 'response' of type CreateMemoryOutput
}
catch (ApiException<CreateMemoryError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMemoryRequest](src/AmazonBedrock/Requests/Memories/CreateMemoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMemoryOutput](src/AmazonBedrock/Models/CreateMemoryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateMemoryError](src/AmazonBedrock/Errors/CreateMemoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAgentMemory(DeleteAgentMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes memory from the specified memory identifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memories.DeleteAgentMemory(new DeleteAgentMemoryRequest
    {
        AgentId = "some example string",
        AgentAliasId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAgentMemoryError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAgentMemoryRequest](src/AmazonBedrock/Requests/Memories/DeleteAgentMemoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteAgentMemoryError](src/AmazonBedrock/Errors/DeleteAgentMemoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAgentMemoryResponse&gt; GetAgentMemory(GetAgentMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the sessions stored in the memory of the agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memories.GetAgentMemory(new GetAgentMemoryRequest
    {
        AgentId = "some example string",
        AgentAliasId = "some example string",
        MemoryType = MemoryType.SessionSummary,
        MemoryId = "some example string",
    });
    // TODO: Handle 'response' of type GetAgentMemoryResponse
}
catch (ApiException<GetAgentMemoryError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentMemoryRequest](src/AmazonBedrock/Requests/Memories/GetAgentMemoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentMemoryResponse](src/AmazonBedrock/Models/GetAgentMemoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAgentMemoryError](src/AmazonBedrock/Errors/GetAgentMemoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMemoriesOutput&gt; ListMemories(ListMemoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the available Amazon Bedrock AgentCore Memory resources in the current Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memories.ListMemories(new ListMemoriesRequest());
    // TODO: Handle 'response' of type ListMemoriesOutput
}
catch (ApiException<ListMemoriesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMemoriesRequest](src/AmazonBedrock/Requests/Memories/ListMemoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMemoriesOutput](src/AmazonBedrock/Models/ListMemoriesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListMemoriesError](src/AmazonBedrock/Errors/ListMemoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Memoryrecords

> Source: [Memoryrecords](src/AmazonBedrock/Api/Memoryrecords.cs)

<details>
<summary><code>Task&lt;BatchCreateMemoryRecordsOutput&gt; BatchCreateMemoryRecords(BatchCreateMemoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates multiple memory records in a single batch operation for the specified memory with custom content.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memoryrecords.BatchCreateMemoryRecords(new BatchCreateMemoryRecordsRequest
    {
        MemoryId = "some example string",
    });
    // TODO: Handle 'response' of type BatchCreateMemoryRecordsOutput
}
catch (ApiException<BatchCreateMemoryRecordsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchCreateMemoryRecordsRequest](src/AmazonBedrock/Requests/Memoryrecords/BatchCreateMemoryRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchCreateMemoryRecordsOutput](src/AmazonBedrock/Models/BatchCreateMemoryRecordsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[BatchCreateMemoryRecordsError](src/AmazonBedrock/Errors/BatchCreateMemoryRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDeleteMemoryRecordsOutput&gt; BatchDeleteMemoryRecords(BatchDeleteMemoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes multiple memory records in a single batch operation from the specified memory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memoryrecords.BatchDeleteMemoryRecords(new BatchDeleteMemoryRecordsRequest
    {
        MemoryId = "some example string",
    });
    // TODO: Handle 'response' of type BatchDeleteMemoryRecordsOutput
}
catch (ApiException<BatchDeleteMemoryRecordsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteMemoryRecordsRequest](src/AmazonBedrock/Requests/Memoryrecords/BatchDeleteMemoryRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDeleteMemoryRecordsOutput](src/AmazonBedrock/Models/BatchDeleteMemoryRecordsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteMemoryRecordsError](src/AmazonBedrock/Errors/BatchDeleteMemoryRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchUpdateMemoryRecordsOutput&gt; BatchUpdateMemoryRecords(BatchUpdateMemoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates multiple memory records with custom content in a single batch operation within the specified memory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memoryrecords.BatchUpdateMemoryRecords(new BatchUpdateMemoryRecordsRequest
    {
        MemoryId = "some example string",
    });
    // TODO: Handle 'response' of type BatchUpdateMemoryRecordsOutput
}
catch (ApiException<BatchUpdateMemoryRecordsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchUpdateMemoryRecordsRequest](src/AmazonBedrock/Requests/Memoryrecords/BatchUpdateMemoryRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchUpdateMemoryRecordsOutput](src/AmazonBedrock/Models/BatchUpdateMemoryRecordsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[BatchUpdateMemoryRecordsError](src/AmazonBedrock/Errors/BatchUpdateMemoryRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteMemoryRecordOutput&gt; DeleteMemoryRecord(DeleteMemoryRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a memory record from an AgentCore Memory resource. When you delete a memory record, it is permanently removed. To use this operation, you must have the bedrock-agentcore:DeleteMemoryRecord permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memoryrecords.DeleteMemoryRecord(new DeleteMemoryRecordRequest
    {
        MemoryId = "some example string",
        MemoryRecordId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteMemoryRecordOutput
}
catch (ApiException<DeleteMemoryRecordError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMemoryRecordRequest](src/AmazonBedrock/Requests/Memoryrecords/DeleteMemoryRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteMemoryRecordOutput](src/AmazonBedrock/Models/DeleteMemoryRecordOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteMemoryRecordError](src/AmazonBedrock/Errors/DeleteMemoryRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMemoryRecordOutput&gt; GetMemoryRecord(GetMemoryRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a specific memory record from an AgentCore Memory resource. To use this operation, you must have the bedrock-agentcore:GetMemoryRecord permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memoryrecords.GetMemoryRecord(new GetMemoryRecordRequest
    {
        MemoryId = "some example string",
        MemoryRecordId = "some example string",
    });
    // TODO: Handle 'response' of type GetMemoryRecordOutput
}
catch (ApiException<GetMemoryRecordError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMemoryRecordRequest](src/AmazonBedrock/Requests/Memoryrecords/GetMemoryRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMemoryRecordOutput](src/AmazonBedrock/Models/GetMemoryRecordOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetMemoryRecordError](src/AmazonBedrock/Errors/GetMemoryRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMemoryRecordsOutput&gt; ListMemoryRecords(ListMemoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists memory records in an AgentCore Memory resource based on specified criteria. We recommend using pagination to ensure that the operation returns quickly and successfully. To use this operation, you must have the bedrock-agentcore:ListMemoryRecords permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Memoryrecords.ListMemoryRecords(new ListMemoryRecordsRequest
    {
        MemoryId = "some example string",
    });
    // TODO: Handle 'response' of type ListMemoryRecordsOutput
}
catch (ApiException<ListMemoryRecordsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMemoryRecordsRequest](src/AmazonBedrock/Requests/Memoryrecords/ListMemoryRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMemoryRecordsOutput](src/AmazonBedrock/Models/ListMemoryRecordsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListMemoryRecordsError](src/AmazonBedrock/Errors/ListMemoryRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ModelCopyJobs

> Source: [ModelCopyJobs](src/AmazonBedrock/Api/ModelCopyJobs.cs)

<details>
<summary><code>Task&lt;CreateModelCopyJobResponse&gt; CreateModelCopyJob(CreateModelCopyJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copies a model to another region so that it can be used there. For more information, see Copy models to be used in other regions in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelCopyJobs.CreateModelCopyJob(new CreateModelCopyJobRequest());
    // TODO: Handle 'response' of type CreateModelCopyJobResponse
}
catch (ApiException<CreateModelCopyJobError> ex)
{
    if (ex.Error.TryGetTooManyTagsException(out var error))
    {
        // TODO: Handle 'error' of type TooManyTagsException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateModelCopyJobRequest](src/AmazonBedrock/Requests/ModelCopyJobs/CreateModelCopyJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateModelCopyJobResponse](src/AmazonBedrock/Models/CreateModelCopyJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateModelCopyJobError](src/AmazonBedrock/Errors/CreateModelCopyJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetModelCopyJobResponse&gt; GetModelCopyJob(GetModelCopyJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a model copy job. For more information, see Copy models to be used in other regions in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelCopyJobs.GetModelCopyJob(new GetModelCopyJobRequest
    {
        JobArn = "some example string",
    });
    // TODO: Handle 'response' of type GetModelCopyJobResponse
}
catch (ApiException<GetModelCopyJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetModelCopyJobRequest](src/AmazonBedrock/Requests/ModelCopyJobs/GetModelCopyJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetModelCopyJobResponse](src/AmazonBedrock/Models/GetModelCopyJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetModelCopyJobError](src/AmazonBedrock/Errors/GetModelCopyJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListModelCopyJobsResponse&gt; ListModelCopyJobs(ListModelCopyJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of model copy jobs that you have submitted. You can filter the jobs to return based on one or more criteria. For more information, see Copy models to be used in other regions in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelCopyJobs.ListModelCopyJobs(new ListModelCopyJobsRequest());
    // TODO: Handle 'response' of type ListModelCopyJobsResponse
}
catch (ApiException<ListModelCopyJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListModelCopyJobsRequest](src/AmazonBedrock/Requests/ModelCopyJobs/ListModelCopyJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListModelCopyJobsResponse](src/AmazonBedrock/Models/ListModelCopyJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListModelCopyJobsError](src/AmazonBedrock/Errors/ListModelCopyJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ModelCustomization

> Source: [ModelCustomization](src/AmazonBedrock/Api/ModelCustomization.cs)

<details>
<summary><code>Task&lt;CreateCustomModelDeploymentResponse&gt; CreateCustomModelDeployment(CreateCustomModelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deploys a custom model for on-demand inference in Amazon Bedrock. After you deploy your custom model, you use the deployment's Amazon Resource Name (ARN) as the modelId parameter when you submit prompts and generate responses with model inference. For more information about setting up on-demand inference for custom models, see Set up inference for a custom model. The following actions are related to the CreateCustomModelDeployment operation: GetCustomModelDeployment ListCustomModelDeployments DeleteCustomModelDeployment

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelCustomization.CreateCustomModelDeployment(
        new CreateCustomModelDeploymentRequest());
    // TODO: Handle 'response' of type CreateCustomModelDeploymentResponse
}
catch (ApiException<CreateCustomModelDeploymentError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomModelDeploymentRequest](src/AmazonBedrock/Requests/ModelCustomization/CreateCustomModelDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCustomModelDeploymentResponse](src/AmazonBedrock/Models/CreateCustomModelDeploymentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateCustomModelDeploymentError](src/AmazonBedrock/Errors/CreateCustomModelDeploymentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateModelCustomizationJobResponse&gt; CreateModelCustomizationJob(CreateModelCustomizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a fine-tuning job to customize a base model. You specify the base foundation model and the location of the training data. After the model-customization job completes successfully, your custom model resource will be ready to use. Amazon Bedrock returns validation loss metrics and output generations after the job completes. For information on the format of training and validation data, see Prepare the datasets. Model-customization jobs are asynchronous and the completion time depends on the base model and the training/validation data size. To monitor a job, use the GetModelCustomizationJob operation to retrieve the job status. For more information, see Custom models in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelCustomization.CreateModelCustomizationJob(
        new CreateModelCustomizationJobRequest());
    // TODO: Handle 'response' of type CreateModelCustomizationJobResponse
}
catch (ApiException<CreateModelCustomizationJobError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateModelCustomizationJobRequest](src/AmazonBedrock/Requests/ModelCustomization/CreateModelCustomizationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateModelCustomizationJobResponse](src/AmazonBedrock/Models/CreateModelCustomizationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateModelCustomizationJobError](src/AmazonBedrock/Errors/CreateModelCustomizationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCustomModelDeployment(DeleteCustomModelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a custom model deployment. This operation stops the deployment and removes it from your account. After deletion, the deployment ARN can no longer be used for inference requests. The following actions are related to the DeleteCustomModelDeployment operation: CreateCustomModelDeployment GetCustomModelDeployment ListCustomModelDeployments

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelCustomization.DeleteCustomModelDeployment(new DeleteCustomModelDeploymentRequest
    {
        CustomModelDeploymentIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCustomModelDeploymentError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomModelDeploymentRequest](src/AmazonBedrock/Requests/ModelCustomization/DeleteCustomModelDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomModelDeploymentError](src/AmazonBedrock/Errors/DeleteCustomModelDeploymentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCustomModelDeploymentResponse&gt; GetCustomModelDeployment(GetCustomModelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a custom model deployment, including its status, configuration, and metadata. Use this operation to monitor the deployment status and retrieve details needed for inference requests. The following actions are related to the GetCustomModelDeployment operation: CreateCustomModelDeployment ListCustomModelDeployments DeleteCustomModelDeployment

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelCustomization.GetCustomModelDeployment(new GetCustomModelDeploymentRequest
    {
        CustomModelDeploymentIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetCustomModelDeploymentResponse
}
catch (ApiException<GetCustomModelDeploymentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCustomModelDeploymentRequest](src/AmazonBedrock/Requests/ModelCustomization/GetCustomModelDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCustomModelDeploymentResponse](src/AmazonBedrock/Models/GetCustomModelDeploymentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetCustomModelDeploymentError](src/AmazonBedrock/Errors/GetCustomModelDeploymentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetModelCustomizationJobResponse&gt; GetModelCustomizationJob(GetModelCustomizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the properties associated with a model-customization job, including the status of the job. For more information, see Custom models in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelCustomization.GetModelCustomizationJob(new GetModelCustomizationJobRequest
    {
        JobIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetModelCustomizationJobResponse
}
catch (ApiException<GetModelCustomizationJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetModelCustomizationJobRequest](src/AmazonBedrock/Requests/ModelCustomization/GetModelCustomizationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetModelCustomizationJobResponse](src/AmazonBedrock/Models/GetModelCustomizationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetModelCustomizationJobError](src/AmazonBedrock/Errors/GetModelCustomizationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCustomModelDeploymentsResponse&gt; ListCustomModelDeployments(ListCustomModelDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists custom model deployments in your account. You can filter the results by creation time, name, status, and associated model. Use this operation to manage and monitor your custom model deployments. We recommend using pagination to ensure that the operation returns quickly and successfully. The following actions are related to the ListCustomModelDeployments operation: CreateCustomModelDeployment GetCustomModelDeployment DeleteCustomModelDeployment

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelCustomization.ListCustomModelDeployments(new ListCustomModelDeploymentsRequest());
    // TODO: Handle 'response' of type ListCustomModelDeploymentsResponse
}
catch (ApiException<ListCustomModelDeploymentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomModelDeploymentsRequest](src/AmazonBedrock/Requests/ModelCustomization/ListCustomModelDeploymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCustomModelDeploymentsResponse](src/AmazonBedrock/Models/ListCustomModelDeploymentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListCustomModelDeploymentsError](src/AmazonBedrock/Errors/ListCustomModelDeploymentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListModelCustomizationJobsResponse&gt; ListModelCustomizationJobs(ListModelCustomizationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of model customization jobs that you have submitted. You can filter the jobs to return based on one or more criteria. For more information, see Custom models in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelCustomization.ListModelCustomizationJobs(new ListModelCustomizationJobsRequest());
    // TODO: Handle 'response' of type ListModelCustomizationJobsResponse
}
catch (ApiException<ListModelCustomizationJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListModelCustomizationJobsRequest](src/AmazonBedrock/Requests/ModelCustomization/ListModelCustomizationJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListModelCustomizationJobsResponse](src/AmazonBedrock/Models/ListModelCustomizationJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListModelCustomizationJobsError](src/AmazonBedrock/Errors/ListModelCustomizationJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCustomModelDeploymentResponse&gt; UpdateCustomModelDeployment(UpdateCustomModelDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a custom model deployment with a new custom model. This allows you to deploy updated models without creating new deployment endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelCustomization.UpdateCustomModelDeployment(new UpdateCustomModelDeploymentRequest
    {
        CustomModelDeploymentIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateCustomModelDeploymentResponse
}
catch (ApiException<UpdateCustomModelDeploymentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCustomModelDeploymentRequest](src/AmazonBedrock/Requests/ModelCustomization/UpdateCustomModelDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCustomModelDeploymentResponse](src/AmazonBedrock/Models/UpdateCustomModelDeploymentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateCustomModelDeploymentError](src/AmazonBedrock/Errors/UpdateCustomModelDeploymentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ModelImportJobs

> Source: [ModelImportJobs](src/AmazonBedrock/Api/ModelImportJobs.cs)

<details>
<summary><code>Task&lt;CreateModelImportJobResponse&gt; CreateModelImportJob(CreateModelImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a model import job to import model that you have customized in other environments, such as Amazon SageMaker. For more information, see Import a customized model

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelImportJobs.CreateModelImportJob(new CreateModelImportJobRequest());
    // TODO: Handle 'response' of type CreateModelImportJobResponse
}
catch (ApiException<CreateModelImportJobError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateModelImportJobRequest](src/AmazonBedrock/Requests/ModelImportJobs/CreateModelImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateModelImportJobResponse](src/AmazonBedrock/Models/CreateModelImportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateModelImportJobError](src/AmazonBedrock/Errors/CreateModelImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetModelImportJobResponse&gt; GetModelImportJob(GetModelImportJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the properties associated with import model job, including the status of the job. For more information, see Import a customized model in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelImportJobs.GetModelImportJob(new GetModelImportJobRequest
    {
        JobIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetModelImportJobResponse
}
catch (ApiException<GetModelImportJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetModelImportJobRequest](src/AmazonBedrock/Requests/ModelImportJobs/GetModelImportJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetModelImportJobResponse](src/AmazonBedrock/Models/GetModelImportJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetModelImportJobError](src/AmazonBedrock/Errors/GetModelImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListModelImportJobsResponse&gt; ListModelImportJobs(ListModelImportJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of import jobs you've submitted. You can filter the results to return based on one or more criteria. For more information, see Import a customized model in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelImportJobs.ListModelImportJobs(new ListModelImportJobsRequest());
    // TODO: Handle 'response' of type ListModelImportJobsResponse
}
catch (ApiException<ListModelImportJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListModelImportJobsRequest](src/AmazonBedrock/Requests/ModelImportJobs/ListModelImportJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListModelImportJobsResponse](src/AmazonBedrock/Models/ListModelImportJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListModelImportJobsError](src/AmazonBedrock/Errors/ListModelImportJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## OnlineEvaluationConfigs

> Source: [OnlineEvaluationConfigs](src/AmazonBedrock/Api/OnlineEvaluationConfigs.cs)

<details>
<summary><code>Task&lt;CreateOnlineEvaluationConfigResponse&gt; CreateOnlineEvaluationConfig(CreateOnlineEvaluationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an online evaluation configuration for continuous monitoring of agent performance. Online evaluation automatically samples live traffic from CloudWatch logs at specified rates and applies evaluators to assess agent quality in production.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OnlineEvaluationConfigs.CreateOnlineEvaluationConfig(
        new CreateOnlineEvaluationConfigRequest());
    // TODO: Handle 'response' of type CreateOnlineEvaluationConfigResponse
}
catch (ApiException<CreateOnlineEvaluationConfigError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOnlineEvaluationConfigRequest](src/AmazonBedrock/Requests/OnlineEvaluationConfigs/CreateOnlineEvaluationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateOnlineEvaluationConfigResponse](src/AmazonBedrock/Models/CreateOnlineEvaluationConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateOnlineEvaluationConfigError](src/AmazonBedrock/Errors/CreateOnlineEvaluationConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteOnlineEvaluationConfigResponse&gt; DeleteOnlineEvaluationConfig(DeleteOnlineEvaluationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an online evaluation configuration and stops any ongoing evaluation processes associated with it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OnlineEvaluationConfigs.DeleteOnlineEvaluationConfig(
        new DeleteOnlineEvaluationConfigRequest { OnlineEvaluationConfigId = "some example string" });
    // TODO: Handle 'response' of type DeleteOnlineEvaluationConfigResponse
}
catch (ApiException<DeleteOnlineEvaluationConfigError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteOnlineEvaluationConfigRequest](src/AmazonBedrock/Requests/OnlineEvaluationConfigs/DeleteOnlineEvaluationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteOnlineEvaluationConfigResponse](src/AmazonBedrock/Models/DeleteOnlineEvaluationConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteOnlineEvaluationConfigError](src/AmazonBedrock/Errors/DeleteOnlineEvaluationConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOnlineEvaluationConfigResponse&gt; GetOnlineEvaluationConfig(GetOnlineEvaluationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about an online evaluation configuration, including its rules, data sources, evaluators, and execution status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OnlineEvaluationConfigs.GetOnlineEvaluationConfig(new GetOnlineEvaluationConfigRequest
    {
        OnlineEvaluationConfigId = "some example string",
    });
    // TODO: Handle 'response' of type GetOnlineEvaluationConfigResponse
}
catch (ApiException<GetOnlineEvaluationConfigError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOnlineEvaluationConfigRequest](src/AmazonBedrock/Requests/OnlineEvaluationConfigs/GetOnlineEvaluationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetOnlineEvaluationConfigResponse](src/AmazonBedrock/Models/GetOnlineEvaluationConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetOnlineEvaluationConfigError](src/AmazonBedrock/Errors/GetOnlineEvaluationConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListOnlineEvaluationConfigsResponse&gt; ListOnlineEvaluationConfigs(ListOnlineEvaluationConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all online evaluation configurations in the account, providing summary information about each configuration's status and settings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OnlineEvaluationConfigs.ListOnlineEvaluationConfigs(
        new ListOnlineEvaluationConfigsRequest());
    // TODO: Handle 'response' of type ListOnlineEvaluationConfigsResponse
}
catch (ApiException<ListOnlineEvaluationConfigsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOnlineEvaluationConfigsRequest](src/AmazonBedrock/Requests/OnlineEvaluationConfigs/ListOnlineEvaluationConfigsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListOnlineEvaluationConfigsResponse](src/AmazonBedrock/Models/ListOnlineEvaluationConfigsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListOnlineEvaluationConfigsError](src/AmazonBedrock/Errors/ListOnlineEvaluationConfigsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateOnlineEvaluationConfigResponse&gt; UpdateOnlineEvaluationConfig(UpdateOnlineEvaluationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an online evaluation configuration's settings, including rules, data sources, evaluators, and execution status. Changes take effect immediately for ongoing evaluations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OnlineEvaluationConfigs.UpdateOnlineEvaluationConfig(
        new UpdateOnlineEvaluationConfigRequest { OnlineEvaluationConfigId = "some example string" });
    // TODO: Handle 'response' of type UpdateOnlineEvaluationConfigResponse
}
catch (ApiException<UpdateOnlineEvaluationConfigError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateOnlineEvaluationConfigRequest](src/AmazonBedrock/Requests/OnlineEvaluationConfigs/UpdateOnlineEvaluationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateOnlineEvaluationConfigResponse](src/AmazonBedrock/Models/UpdateOnlineEvaluationConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateOnlineEvaluationConfigError](src/AmazonBedrock/Errors/UpdateOnlineEvaluationConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonBedrock/Api/Operations.cs)

<details>
<summary><code>Task&lt;AgenticRetrieveStreamResponse&gt; AgenticRetrieveStream(AgenticRetrieveStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information from one or more knowledge bases using an agentic approach. Agentic retrieval uses a foundation model to intelligently decompose complex queries into sub-queries and iteratively retrieve relevant information from your knowledge bases. This approach improves retrieval accuracy for complex, multi-step questions that a single retrieval pass might not fully address. The operation returns results through a stream that includes retrieval results, trace events for visibility into the process, and a generated response synthesized from the results by default, which can be turned off.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AgenticRetrieveStream(new AgenticRetrieveStreamOperationRequest());
    // TODO: Handle 'response' of type AgenticRetrieveStreamResponse
}
catch (ApiException<AgenticRetrieveStreamError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AgenticRetrieveStreamOperationRequest](src/AmazonBedrock/Requests/Operations/AgenticRetrieveStreamOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgenticRetrieveStreamResponse](src/AmazonBedrock/Models/AgenticRetrieveStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[AgenticRetrieveStreamError](src/AmazonBedrock/Errors/AgenticRetrieveStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApplyGuardrailResponse&gt; ApplyGuardrail(ApplyGuardrailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The action to apply a guardrail. For troubleshooting some of the common errors you might encounter when using the ApplyGuardrail API, see Troubleshooting Amazon Bedrock API Error Codes in the Amazon Bedrock User Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ApplyGuardrail(new ApplyGuardrailRequest
    {
        GuardrailIdentifier = "some example string",
        GuardrailVersion = "some example string",
    });
    // TODO: Handle 'response' of type ApplyGuardrailResponse
}
catch (ApiException<ApplyGuardrailError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ApplyGuardrailRequest](src/AmazonBedrock/Requests/Operations/ApplyGuardrailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApplyGuardrailResponse](src/AmazonBedrock/Models/ApplyGuardrailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ApplyGuardrailError](src/AmazonBedrock/Errors/ApplyGuardrailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelAutomatedReasoningPolicyBuildWorkflow(CancelAutomatedReasoningPolicyBuildWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a running Automated Reasoning policy build workflow. This stops the policy generation process and prevents further processing of the source documents.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CancelAutomatedReasoningPolicyBuildWorkflow(
        new CancelAutomatedReasoningPolicyBuildWorkflowRequest
        {
            PolicyArn = "some example string",
            BuildWorkflowId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelAutomatedReasoningPolicyBuildWorkflowError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelAutomatedReasoningPolicyBuildWorkflowRequest](src/AmazonBedrock/Requests/Operations/CancelAutomatedReasoningPolicyBuildWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CancelAutomatedReasoningPolicyBuildWorkflowError](src/AmazonBedrock/Errors/CancelAutomatedReasoningPolicyBuildWorkflowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CheckIngestedDocumentAclResponse&gt; CheckIngestedDocumentAcl(CheckIngestedDocumentAclRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Checks whether a user has access to a specific document by verifying against the ingested access control list (ACL) in a knowledge base. Use this operation to validate that document-level access control is working as expected after ingestion. To use this operation, you must have the bedrock:CheckIngestedDocumentAcl permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CheckIngestedDocumentAcl(new CheckIngestedDocumentAclRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
    });
    // TODO: Handle 'response' of type CheckIngestedDocumentAclResponse
}
catch (ApiException<CheckIngestedDocumentAclError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CheckIngestedDocumentAclRequest](src/AmazonBedrock/Requests/Operations/CheckIngestedDocumentAclRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CheckIngestedDocumentAclResponse](src/AmazonBedrock/Models/CheckIngestedDocumentAclResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CheckIngestedDocumentAclError](src/AmazonBedrock/Errors/CheckIngestedDocumentAclError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CopyBlueprintStage(CopyBlueprintStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copies a Blueprint from one stage to another

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CopyBlueprintStage(new CopyBlueprintStageRequest
    {
        BlueprintArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CopyBlueprintStageError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopyBlueprintStageRequest](src/AmazonBedrock/Requests/Operations/CopyBlueprintStageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CopyBlueprintStageError](src/AmazonBedrock/Errors/CopyBlueprintStageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CountTokensResponse&gt; CountTokens(CountTokensRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the token count for a given inference request. This operation helps you estimate token usage before sending requests to foundation models by returning the token count that would be used if the same input were sent to the model in an inference request. Token counting is model-specific because different models use different tokenization strategies. The token count returned by this operation will match the token count that would be charged if the same input were sent to the model in an InvokeModel or Converse request. You can use this operation to: Estimate costs before sending inference requests. Optimize prompts to fit within token limits. Plan for token usage in your applications. This operation accepts the same input formats as InvokeModel and Converse, allowing you to count tokens for both raw text inputs and structured conversation formats. The following operations are related to CountTokens: InvokeModel - Sends inference requests to foundation models Converse - Sends conversation-based inference requests to foundation models

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CountTokens(new CountTokensRequest { ModelId = "some example string" });
    // TODO: Handle 'response' of type CountTokensResponse
}
catch (ApiException<CountTokensError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CountTokensRequest](src/AmazonBedrock/Requests/Operations/CountTokensRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CountTokensResponse](src/AmazonBedrock/Models/CountTokensResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CountTokensError](src/AmazonBedrock/Errors/CountTokensError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateAutomatedReasoningPolicyVersionResponse&gt; CreateAutomatedReasoningPolicyVersion(CreateAutomatedReasoningPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version of an existing Automated Reasoning policy. This allows you to iterate on your policy rules while maintaining previous versions for rollback or comparison purposes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateAutomatedReasoningPolicyVersion(
        new CreateAutomatedReasoningPolicyVersionRequest { PolicyArn = "some example string" });
    // TODO: Handle 'response' of type CreateAutomatedReasoningPolicyVersionResponse
}
catch (ApiException<CreateAutomatedReasoningPolicyVersionError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAutomatedReasoningPolicyVersionRequest](src/AmazonBedrock/Requests/Operations/CreateAutomatedReasoningPolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAutomatedReasoningPolicyVersionResponse](src/AmazonBedrock/Models/CreateAutomatedReasoningPolicyVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateAutomatedReasoningPolicyVersionError](src/AmazonBedrock/Errors/CreateAutomatedReasoningPolicyVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateFoundationModelAgreementResponse&gt; CreateFoundationModelAgreement(CreateFoundationModelAgreementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Request a model access agreement for the specified model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateFoundationModelAgreement(
        new CreateFoundationModelAgreementOperationRequest());
    // TODO: Handle 'response' of type CreateFoundationModelAgreementResponse
}
catch (ApiException<CreateFoundationModelAgreementError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFoundationModelAgreementOperationRequest](src/AmazonBedrock/Requests/Operations/CreateFoundationModelAgreementOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFoundationModelAgreementResponse](src/AmazonBedrock/Models/CreateFoundationModelAgreementResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateFoundationModelAgreementError](src/AmazonBedrock/Errors/CreateFoundationModelAgreementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateModelInvocationJobResponse&gt; CreateModelInvocationJob(CreateModelInvocationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a batch inference job to invoke a model on multiple prompts. Format your data according to Format your inference data and upload it to an Amazon S3 bucket. For more information, see Process multiple prompts with batch inference. The response returns a jobArn that you can use to stop or get details about the job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateModelInvocationJob(new CreateModelInvocationJobRequest());
    // TODO: Handle 'response' of type CreateModelInvocationJobResponse
}
catch (ApiException<CreateModelInvocationJobError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateModelInvocationJobRequest](src/AmazonBedrock/Requests/Operations/CreateModelInvocationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateModelInvocationJobResponse](src/AmazonBedrock/Models/CreateModelInvocationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateModelInvocationJobError](src/AmazonBedrock/Errors/CreateModelInvocationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteFoundationModelAgreement(DeleteFoundationModelAgreementOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete the model access agreement for the specified model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteFoundationModelAgreement(
        new DeleteFoundationModelAgreementOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteFoundationModelAgreementError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFoundationModelAgreementOperationRequest](src/AmazonBedrock/Requests/Operations/DeleteFoundationModelAgreementOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteFoundationModelAgreementError](src/AmazonBedrock/Errors/DeleteFoundationModelAgreementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteMemoryOutput&gt; DeleteMemory(DeleteMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon Bedrock AgentCore Memory resource. When you delete a memory resource, it is permanently removed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteMemory(new DeleteMemoryRequest { MemoryId = "some example string" });
    // TODO: Handle 'response' of type DeleteMemoryOutput
}
catch (ApiException<DeleteMemoryError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMemoryRequest](src/AmazonBedrock/Requests/Operations/DeleteMemoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteMemoryOutput](src/AmazonBedrock/Models/DeleteMemoryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteMemoryError](src/AmazonBedrock/Errors/DeleteMemoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeregisterMarketplaceModelEndpoint(DeregisterMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters an endpoint for a model from Amazon Bedrock Marketplace. This operation removes the endpoint's association with Amazon Bedrock but does not delete the underlying Amazon SageMaker endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeregisterMarketplaceModelEndpoint(
        new DeregisterMarketplaceModelEndpointRequest { EndpointArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeregisterMarketplaceModelEndpointError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterMarketplaceModelEndpointRequest](src/AmazonBedrock/Requests/Operations/DeregisterMarketplaceModelEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeregisterMarketplaceModelEndpointError](src/AmazonBedrock/Errors/DeregisterMarketplaceModelEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ExportAutomatedReasoningPolicyVersionResponse&gt; ExportAutomatedReasoningPolicyVersion(ExportAutomatedReasoningPolicyVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exports the policy definition for an Automated Reasoning policy version. Returns the complete policy definition including rules, variables, and custom variable types in a structured format.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ExportAutomatedReasoningPolicyVersion(
        new ExportAutomatedReasoningPolicyVersionRequest { PolicyArn = "some example string" });
    // TODO: Handle 'response' of type ExportAutomatedReasoningPolicyVersionResponse
}
catch (ApiException<ExportAutomatedReasoningPolicyVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportAutomatedReasoningPolicyVersionRequest](src/AmazonBedrock/Requests/Operations/ExportAutomatedReasoningPolicyVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ExportAutomatedReasoningPolicyVersionResponse](src/AmazonBedrock/Models/ExportAutomatedReasoningPolicyVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ExportAutomatedReasoningPolicyVersionError](src/AmazonBedrock/Errors/ExportAutomatedReasoningPolicyVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GenerateQueryResponse&gt; GenerateQuery(GenerateQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates an SQL query from a natural language query. For more information, see Generate a query for structured data in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GenerateQuery(new GenerateQueryOperationRequest());
    // TODO: Handle 'response' of type GenerateQueryResponse
}
catch (ApiException<GenerateQueryError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GenerateQueryOperationRequest](src/AmazonBedrock/Requests/Operations/GenerateQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GenerateQueryResponse](src/AmazonBedrock/Models/GenerateQueryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GenerateQueryError](src/AmazonBedrock/Errors/GenerateQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAccountDataRetentionResponse&gt; GetAccountDataRetention(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the account-wide data retention mode for Amazon Bedrock.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetAccountDataRetention();
    // TODO: Handle 'response' of type GetAccountDataRetentionResponse
}
catch (ApiException<GetAccountDataRetentionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAccountDataRetentionResponse](src/AmazonBedrock/Models/GetAccountDataRetentionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAccountDataRetentionError](src/AmazonBedrock/Errors/GetAccountDataRetentionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAutomatedReasoningPolicyAnnotationsResponse&gt; GetAutomatedReasoningPolicyAnnotations(GetAutomatedReasoningPolicyAnnotationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the current annotations for an Automated Reasoning policy build workflow. Annotations contain corrections to the rules, variables and types to be applied to the policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetAutomatedReasoningPolicyAnnotations(
        new GetAutomatedReasoningPolicyAnnotationsRequest
        {
            PolicyArn = "some example string",
            BuildWorkflowId = "some example string",
        });
    // TODO: Handle 'response' of type GetAutomatedReasoningPolicyAnnotationsResponse
}
catch (ApiException<GetAutomatedReasoningPolicyAnnotationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutomatedReasoningPolicyAnnotationsRequest](src/AmazonBedrock/Requests/Operations/GetAutomatedReasoningPolicyAnnotationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAutomatedReasoningPolicyAnnotationsResponse](src/AmazonBedrock/Models/GetAutomatedReasoningPolicyAnnotationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAutomatedReasoningPolicyAnnotationsError](src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyAnnotationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAutomatedReasoningPolicyBuildWorkflowResultAssetsResponse&gt; GetAutomatedReasoningPolicyBuildWorkflowResultAssets(GetAutomatedReasoningPolicyBuildWorkflowResultAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the resulting assets from a completed Automated Reasoning policy build workflow, including build logs, quality reports, and generated policy artifacts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetAutomatedReasoningPolicyBuildWorkflowResultAssets(
        new GetAutomatedReasoningPolicyBuildWorkflowResultAssetsRequest
        {
            PolicyArn = "some example string",
            BuildWorkflowId = "some example string",
            AssetType = AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets.BuildLog,
        });
    // TODO: Handle 'response' of type GetAutomatedReasoningPolicyBuildWorkflowResultAssetsResponse
}
catch (ApiException<GetAutomatedReasoningPolicyBuildWorkflowResultAssetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutomatedReasoningPolicyBuildWorkflowResultAssetsRequest](src/AmazonBedrock/Requests/Operations/GetAutomatedReasoningPolicyBuildWorkflowResultAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAutomatedReasoningPolicyBuildWorkflowResultAssetsResponse](src/AmazonBedrock/Models/GetAutomatedReasoningPolicyBuildWorkflowResultAssetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAutomatedReasoningPolicyBuildWorkflowResultAssetsError](src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyBuildWorkflowResultAssetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAutomatedReasoningPolicyNextScenarioResponse&gt; GetAutomatedReasoningPolicyNextScenario(GetAutomatedReasoningPolicyNextScenarioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the next test scenario for validating an Automated Reasoning policy. This is used during the interactive policy refinement process to test policy behavior.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetAutomatedReasoningPolicyNextScenario(
        new GetAutomatedReasoningPolicyNextScenarioRequest
        {
            PolicyArn = "some example string",
            BuildWorkflowId = "some example string",
        });
    // TODO: Handle 'response' of type GetAutomatedReasoningPolicyNextScenarioResponse
}
catch (ApiException<GetAutomatedReasoningPolicyNextScenarioError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutomatedReasoningPolicyNextScenarioRequest](src/AmazonBedrock/Requests/Operations/GetAutomatedReasoningPolicyNextScenarioRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAutomatedReasoningPolicyNextScenarioResponse](src/AmazonBedrock/Models/GetAutomatedReasoningPolicyNextScenarioResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAutomatedReasoningPolicyNextScenarioError](src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyNextScenarioError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAutomatedReasoningPolicyTestResultResponse&gt; GetAutomatedReasoningPolicyTestResult(GetAutomatedReasoningPolicyTestResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the test result for a specific Automated Reasoning policy test. Returns detailed validation findings and execution status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetAutomatedReasoningPolicyTestResult(
        new GetAutomatedReasoningPolicyTestResultRequest
        {
            PolicyArn = "some example string",
            BuildWorkflowId = "some example string",
            TestCaseId = "some example string",
        });
    // TODO: Handle 'response' of type GetAutomatedReasoningPolicyTestResultResponse
}
catch (ApiException<GetAutomatedReasoningPolicyTestResultError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutomatedReasoningPolicyTestResultRequest](src/AmazonBedrock/Requests/Operations/GetAutomatedReasoningPolicyTestResultRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAutomatedReasoningPolicyTestResultResponse](src/AmazonBedrock/Models/GetAutomatedReasoningPolicyTestResultResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAutomatedReasoningPolicyTestResultError](src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyTestResultError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBlueprintOptimizationStatusResponse&gt; GetBlueprintOptimizationStatus(GetBlueprintOptimizationStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

API used to get blueprint optimization status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetBlueprintOptimizationStatus(new GetBlueprintOptimizationStatusRequest
    {
        InvocationArn = "some example string",
    });
    // TODO: Handle 'response' of type GetBlueprintOptimizationStatusResponse
}
catch (ApiException<GetBlueprintOptimizationStatusError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBlueprintOptimizationStatusRequest](src/AmazonBedrock/Requests/Operations/GetBlueprintOptimizationStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBlueprintOptimizationStatusResponse](src/AmazonBedrock/Models/GetBlueprintOptimizationStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetBlueprintOptimizationStatusError](src/AmazonBedrock/Errors/GetBlueprintOptimizationStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataAutomationLibraryEntityResponse&gt; GetDataAutomationLibraryEntity(GetDataAutomationLibraryEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an existing entity based on entity type from the library

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetDataAutomationLibraryEntity(new GetDataAutomationLibraryEntityRequest
    {
        LibraryArn = "some example string",
        EntityType = EntityType.Vocabulary,
        EntityId = "some example string",
    });
    // TODO: Handle 'response' of type GetDataAutomationLibraryEntityResponse
}
catch (ApiException<GetDataAutomationLibraryEntityError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataAutomationLibraryEntityRequest](src/AmazonBedrock/Requests/Operations/GetDataAutomationLibraryEntityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataAutomationLibraryEntityResponse](src/AmazonBedrock/Models/GetDataAutomationLibraryEntityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetDataAutomationLibraryEntityError](src/AmazonBedrock/Errors/GetDataAutomationLibraryEntityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDataAutomationStatus(GetDataAutomationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

API used to get data automation status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetDataAutomationStatus(new GetDataAutomationStatusOperationRequest
    {
        XAmzTarget = XAmzTargetGetDataAutomationStatus.AmazonBedrockKeystoneRuntimeServiceGetDataAutomationStatus,
    });
}
catch (ApiException<GetDataAutomationStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataAutomationStatusOperationRequest](src/AmazonBedrock/Requests/Operations/GetDataAutomationStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetDataAutomationStatusError](src/AmazonBedrock/Errors/GetDataAutomationStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDocumentContentResponse&gt; GetDocumentContent(GetDocumentContentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the content of an ingested document from a knowledge base, or of an image embedded in the document. Returns a pre-signed URL for downloading the content. Use this operation to display the source of a Retrieve result.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetDocumentContent(new GetDocumentContentRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
        DocumentId = "some example string",
    });
    // TODO: Handle 'response' of type GetDocumentContentResponse
}
catch (ApiException<GetDocumentContentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDocumentContentRequest](src/AmazonBedrock/Requests/Operations/GetDocumentContentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDocumentContentResponse](src/AmazonBedrock/Models/GetDocumentContentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetDocumentContentError](src/AmazonBedrock/Errors/GetDocumentContentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetExecutionFlowSnapshotResponse&gt; GetExecutionFlowSnapshot(GetExecutionFlowSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the flow definition snapshot used for a flow execution. The snapshot represents the flow metadata and definition as it existed at the time the execution was started. Note that even if the flow is edited after an execution starts, the snapshot connected to the execution remains unchanged. Flow executions is in preview release for Amazon Bedrock and is subject to change.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetExecutionFlowSnapshot(new GetExecutionFlowSnapshotRequest
    {
        FlowIdentifier = "some example string",
        FlowAliasIdentifier = "some example string",
        ExecutionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetExecutionFlowSnapshotResponse
}
catch (ApiException<GetExecutionFlowSnapshotError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetExecutionFlowSnapshotRequest](src/AmazonBedrock/Requests/Operations/GetExecutionFlowSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetExecutionFlowSnapshotResponse](src/AmazonBedrock/Models/GetExecutionFlowSnapshotResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetExecutionFlowSnapshotError](src/AmazonBedrock/Errors/GetExecutionFlowSnapshotError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFoundationModelAvailabilityResponse&gt; GetFoundationModelAvailability(GetFoundationModelAvailabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get information about the Foundation model availability.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetFoundationModelAvailability(new GetFoundationModelAvailabilityRequest
    {
        ModelId = "some example string",
    });
    // TODO: Handle 'response' of type GetFoundationModelAvailabilityResponse
}
catch (ApiException<GetFoundationModelAvailabilityError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFoundationModelAvailabilityRequest](src/AmazonBedrock/Requests/Operations/GetFoundationModelAvailabilityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFoundationModelAvailabilityResponse](src/AmazonBedrock/Models/GetFoundationModelAvailabilityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetFoundationModelAvailabilityError](src/AmazonBedrock/Errors/GetFoundationModelAvailabilityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIngestedDocumentAclResponse&gt; GetIngestedDocumentAcl(GetIngestedDocumentAclRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the ingested access control list (ACL) for a specific document in a knowledge base. Use this operation to inspect the allow and deny lists that were ingested for a document to troubleshoot access control issues. To use this operation, you must have the bedrock:GetIngestedDocumentAcl permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetIngestedDocumentAcl(new GetIngestedDocumentAclRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
    });
    // TODO: Handle 'response' of type GetIngestedDocumentAclResponse
}
catch (ApiException<GetIngestedDocumentAclError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIngestedDocumentAclRequest](src/AmazonBedrock/Requests/Operations/GetIngestedDocumentAclRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIngestedDocumentAclResponse](src/AmazonBedrock/Models/GetIngestedDocumentAclResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetIngestedDocumentAclError](src/AmazonBedrock/Errors/GetIngestedDocumentAclError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMemoryOutput&gt; GetMemory(GetMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an existing Amazon Bedrock AgentCore Memory resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetMemory(new GetMemoryRequest { MemoryId = "some example string" });
    // TODO: Handle 'response' of type GetMemoryOutput
}
catch (ApiException<GetMemoryError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMemoryRequest](src/AmazonBedrock/Requests/Operations/GetMemoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMemoryOutput](src/AmazonBedrock/Models/GetMemoryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetMemoryError](src/AmazonBedrock/Errors/GetMemoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMemoryRecordOutput&gt; GetMemoryRecord2(GetMemoryRecord2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a specific memory record from an AgentCore Memory resource. To use this operation, you must have the bedrock-agentcore:GetMemoryRecord permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetMemoryRecord2(new GetMemoryRecord2Request
    {
        MemoryId = "some example string",
        MemoryRecordId = "some example string",
    });
    // TODO: Handle 'response' of type GetMemoryRecordOutput
}
catch (ApiException<GetMemoryRecord2Error> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMemoryRecord2Request](src/AmazonBedrock/Requests/Operations/GetMemoryRecord2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMemoryRecordOutput](src/AmazonBedrock/Models/GetMemoryRecordOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetMemoryRecord2Error](src/AmazonBedrock/Errors/GetMemoryRecord2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetModelInvocationJobResponse&gt; GetModelInvocationJob(GetModelInvocationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets details about a batch inference job. For more information, see Monitor batch inference jobs

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetModelInvocationJob(new GetModelInvocationJobRequest
    {
        JobIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetModelInvocationJobResponse
}
catch (ApiException<GetModelInvocationJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetModelInvocationJobRequest](src/AmazonBedrock/Requests/Operations/GetModelInvocationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetModelInvocationJobResponse](src/AmazonBedrock/Models/GetModelInvocationJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetModelInvocationJobError](src/AmazonBedrock/Errors/GetModelInvocationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyEngineSummaryResponse&gt; GetPolicyEngineSummary(GetPolicyEngineSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a metadata-only summary of a specific policy engine without decrypting customer content. This lightweight read operation returns resource identifiers, status, timestamps, and the encryption key ARN, but does not include the description or status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPolicyEngineSummary(new GetPolicyEngineSummaryRequest
    {
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type GetPolicyEngineSummaryResponse
}
catch (ApiException<GetPolicyEngineSummaryError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyEngineSummaryRequest](src/AmazonBedrock/Requests/Operations/GetPolicyEngineSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyEngineSummaryResponse](src/AmazonBedrock/Models/GetPolicyEngineSummaryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPolicyEngineSummaryError](src/AmazonBedrock/Errors/GetPolicyEngineSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyGenerationSummaryResponse&gt; GetPolicyGenerationSummary(GetPolicyGenerationSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a metadata-only summary of a specific policy generation request without decrypting customer content. This lightweight read operation returns resource identifiers, status, timestamps, and findings, but does not include status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPolicyGenerationSummary(new GetPolicyGenerationSummaryRequest
    {
        PolicyGenerationId = "some example string",
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type GetPolicyGenerationSummaryResponse
}
catch (ApiException<GetPolicyGenerationSummaryError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyGenerationSummaryRequest](src/AmazonBedrock/Requests/Operations/GetPolicyGenerationSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyGenerationSummaryResponse](src/AmazonBedrock/Models/GetPolicyGenerationSummaryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPolicyGenerationSummaryError](src/AmazonBedrock/Errors/GetPolicyGenerationSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicySummaryResponse&gt; GetPolicySummary(GetPolicySummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a metadata-only summary of a specific policy without decrypting customer content. This lightweight read operation returns resource identifiers, status, and timestamps, but does not include the policy definition, description, or status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPolicySummary(new GetPolicySummaryRequest
    {
        PolicyEngineId = "some example string",
        PolicyId = "some example string",
    });
    // TODO: Handle 'response' of type GetPolicySummaryResponse
}
catch (ApiException<GetPolicySummaryError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicySummaryRequest](src/AmazonBedrock/Requests/Operations/GetPolicySummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicySummaryResponse](src/AmazonBedrock/Models/GetPolicySummaryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPolicySummaryError](src/AmazonBedrock/Errors/GetPolicySummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetUseCaseForModelAccessResponse&gt; GetUseCaseForModelAccess(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get usecase for model access.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetUseCaseForModelAccess();
    // TODO: Handle 'response' of type GetUseCaseForModelAccessResponse
}
catch (ApiException<GetUseCaseForModelAccessError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetUseCaseForModelAccessResponse](src/AmazonBedrock/Models/GetUseCaseForModelAccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetUseCaseForModelAccessError](src/AmazonBedrock/Errors/GetUseCaseForModelAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IngestDataOutput&gt; IngestData(IngestDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits content directly for ingestion to generate long-term memory records in a AgentCore Memory resource. To use this operation, you must have the bedrock-agentcore:IngestData permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.IngestData(new IngestDataRequest { MemoryId = "some example string" });
    // TODO: Handle 'response' of type IngestDataOutput
}
catch (ApiException<IngestDataError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IngestDataRequest](src/AmazonBedrock/Requests/Operations/IngestDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[IngestDataOutput](src/AmazonBedrock/Models/IngestDataOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[IngestDataError](src/AmazonBedrock/Errors/IngestDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeAgentResponse&gt; InvokeAgent(InvokeAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Amazon Bedrock Agents (now Amazon Bedrock Agents Classic) is no longer open to new customers. For capabilities similar to Bedrock Agents Classic, explore Amazon Bedrock AgentCore. Existing customers can continue to use the service as normal. For more information, see Amazon Bedrock Agents Classic availability change. Sends a prompt for the agent to process and respond to. Note the following fields for the request: To continue the same conversation with an agent, use the same sessionId value in the request. To activate trace enablement, turn enableTrace to true. Trace enablement helps you follow the agent's reasoning process that led it to the information it processed, the actions it took, and the final result it yielded. For more information, see Trace enablement. End a conversation by setting endSession to true. In the sessionState object, you can include attributes for the session or prompt or, if you configured an action group to return control, results from invocation of the action group. The response contains both chunk and trace attributes. The final response is returned in the bytes field of the chunk object. The InvokeAgent returns one chunk for the entire interaction. The

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.InvokeAgent(new InvokeAgentRequest
    {
        AgentId = "some example string",
        AgentAliasId = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type InvokeAgentResponse
}
catch (ApiException<InvokeAgentError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeAgentRequest](src/AmazonBedrock/Requests/Operations/InvokeAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeAgentResponse](src/AmazonBedrock/Models/InvokeAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeAgentError](src/AmazonBedrock/Errors/InvokeAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeAgentRuntimeCommandResponse&gt; InvokeAgentRuntimeCommand(InvokeAgentRuntimeCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Executes a command in a runtime session container and streams the output back to the caller. This operation allows you to run shell commands within the agent runtime environment and receive real-time streaming responses including standard output and standard error. To invoke a command, you must specify the agent runtime ARN and a runtime session ID. The command execution supports streaming responses, allowing you to receive output as it becomes available through contentStart, contentDelta, and contentStop events. To use this operation, you must have the bedrock-agentcore:InvokeAgentRuntimeCommand permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.InvokeAgentRuntimeCommand(new InvokeAgentRuntimeCommandRequest
    {
        AgentRuntimeArn = "some example string",
    });
    // TODO: Handle 'response' of type InvokeAgentRuntimeCommandResponse
}
catch (ApiException<InvokeAgentRuntimeCommandError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeAgentRuntimeCommandRequest](src/AmazonBedrock/Requests/Operations/InvokeAgentRuntimeCommandRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeAgentRuntimeCommandResponse](src/AmazonBedrock/Models/InvokeAgentRuntimeCommandResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeAgentRuntimeCommandError](src/AmazonBedrock/Errors/InvokeAgentRuntimeCommandError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeBlueprintOptimizationAsyncResponse&gt; InvokeBlueprintOptimizationAsync(InvokeBlueprintOptimizationAsyncOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invoke an async job to perform Blueprint Optimization

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.InvokeBlueprintOptimizationAsync(
        new InvokeBlueprintOptimizationAsyncOperationRequest());
    // TODO: Handle 'response' of type InvokeBlueprintOptimizationAsyncResponse
}
catch (ApiException<InvokeBlueprintOptimizationAsyncError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeBlueprintOptimizationAsyncOperationRequest](src/AmazonBedrock/Requests/Operations/InvokeBlueprintOptimizationAsyncOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeBlueprintOptimizationAsyncResponse](src/AmazonBedrock/Models/InvokeBlueprintOptimizationAsyncResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeBlueprintOptimizationAsyncError](src/AmazonBedrock/Errors/InvokeBlueprintOptimizationAsyncError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeCodeInterpreterResponse&gt; InvokeCodeInterpreter(InvokeCodeInterpreterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Executes code within an active code interpreter session in Amazon Bedrock AgentCore. This operation processes the provided code, runs it in a secure environment, and returns the execution results including output, errors, and generated visualizations. To execute code, you must specify the code interpreter identifier, session ID, and the code to run in the arguments parameter. The operation returns a stream containing the execution results, which can include text output, error messages, and data visualizations. This operation is subject to request rate limiting based on your account's service quotas. The following operations are related to InvokeCodeInterpreter: StartCodeInterpreterSession GetCodeInterpreterSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.InvokeCodeInterpreter(new InvokeCodeInterpreterRequest
    {
        CodeInterpreterIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type InvokeCodeInterpreterResponse
}
catch (ApiException<InvokeCodeInterpreterError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeCodeInterpreterRequest](src/AmazonBedrock/Requests/Operations/InvokeCodeInterpreterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeCodeInterpreterResponse](src/AmazonBedrock/Models/InvokeCodeInterpreterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeCodeInterpreterError](src/AmazonBedrock/Errors/InvokeCodeInterpreterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task InvokeDataAutomation(InvokeDataAutomationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sync API: Invoke data automation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.InvokeDataAutomation(new InvokeDataAutomationOperationRequest
    {
        XAmzTarget = XAmzTarget.AmazonBedrockKeystoneRuntimeServiceInvokeDataAutomation,
    });
}
catch (ApiException<InvokeDataAutomationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeDataAutomationOperationRequest](src/AmazonBedrock/Requests/Operations/InvokeDataAutomationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeDataAutomationError](src/AmazonBedrock/Errors/InvokeDataAutomationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task InvokeDataAutomationAsync(InvokeDataAutomationAsyncOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Async API: Invoke data automation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.InvokeDataAutomationAsync(new InvokeDataAutomationAsyncOperationRequest
    {
        XAmzTarget = XAmzTargetInvokeDataAutomationAsync.AmazonBedrockKeystoneRuntimeServiceInvokeDataAutomationAsync,
    });
}
catch (ApiException<InvokeDataAutomationAsyncError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeDataAutomationAsyncOperationRequest](src/AmazonBedrock/Requests/Operations/InvokeDataAutomationAsyncOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeDataAutomationAsyncError](src/AmazonBedrock/Errors/InvokeDataAutomationAsyncError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeGuardrailChecksResponse&gt; InvokeGuardrailChecks(InvokeGuardrailChecksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Evaluates messages against inline guardrail checks. You specify the check configurations directly in the request, and Amazon Bedrock returns per-check results with severity or confidence scores.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.InvokeGuardrailChecks(new InvokeGuardrailChecksRequest());
    // TODO: Handle 'response' of type InvokeGuardrailChecksResponse
}
catch (ApiException<InvokeGuardrailChecksError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeGuardrailChecksRequest](src/AmazonBedrock/Requests/Operations/InvokeGuardrailChecksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeGuardrailChecksResponse](src/AmazonBedrock/Models/InvokeGuardrailChecksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeGuardrailChecksError](src/AmazonBedrock/Errors/InvokeGuardrailChecksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeModelWithBidirectionalStreamResponse&gt; InvokeModelWithBidirectionalStream(InvokeModelWithBidirectionalStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invoke the specified Amazon Bedrock model to run inference using the bidirectional stream. The response is returned in a stream that remains open for 8 minutes. A single session can contain multiple prompts and responses from the model. The prompts to the model are provided as audio files and the model's responses are spoken back to the user and transcribed. It is possible for users to interrupt the model's response with a new prompt, which will halt the response speech. The model will retain contextual awareness of the conversation while pivoting to respond to the new prompt.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.InvokeModelWithBidirectionalStream(
        new InvokeModelWithBidirectionalStreamRequest { ModelId = "some example string" });
    // TODO: Handle 'response' of type InvokeModelWithBidirectionalStreamResponse
}
catch (ApiException<InvokeModelWithBidirectionalStreamError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeModelWithBidirectionalStreamRequest](src/AmazonBedrock/Requests/Operations/InvokeModelWithBidirectionalStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeModelWithBidirectionalStreamResponse](src/AmazonBedrock/Models/InvokeModelWithBidirectionalStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeModelWithBidirectionalStreamError](src/AmazonBedrock/Errors/InvokeModelWithBidirectionalStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeWebSearchOutput&gt; InvokeWebSearch(InvokeWebSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches the web and returns a ranked list of results. Each result includes a text extract from the page. You can filter the results by domain and by publication date. To use this operation, you must have the bedrock-agentcore:InvokeWebSearch permission on the resource arn:${Partition}:bedrock-agentcore:${Region}:aws:tool/web-search.v1.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.InvokeWebSearch(new InvokeWebSearchRequest
    {
        WebSearchId = "some example string",
        Body = new WebSearchInvokeRequest
        {
            SearchQuery = "Amazon Bedrock AgentCore web search",
            MaxResults = 1,
            Filters = new WebSearchFilters
            {
                DomainFilter = new DomainFilter { Include = ["example.com"] },
                PublishedDateFilter = new PublishedDateFilter
                {
                    PublishedAfter = DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
                },
            },
        },
    });
    // TODO: Handle 'response' of type InvokeWebSearchOutput
}
catch (ApiException<InvokeWebSearchError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeWebSearchRequest](src/AmazonBedrock/Requests/Operations/InvokeWebSearchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeWebSearchOutput](src/AmazonBedrock/Models/InvokeWebSearchOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeWebSearchError](src/AmazonBedrock/Errors/InvokeWebSearchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListActorsOutput&gt; ListActors(ListActorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all actors in an AgentCore Memory resource. We recommend using pagination to ensure that the operation returns quickly and successfully. To use this operation, you must have the bedrock-agentcore:ListActors permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListActors(new ListActorsRequest { MemoryId = "some example string" });
    // TODO: Handle 'response' of type ListActorsOutput
}
catch (ApiException<ListActorsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListActorsRequest](src/AmazonBedrock/Requests/Operations/ListActorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListActorsOutput](src/AmazonBedrock/Models/ListActorsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListActorsError](src/AmazonBedrock/Errors/ListActorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAgentRuntimeVersionsByCapacityProviderOutput&gt; ListAgentRuntimeVersionsByCapacityProvider(ListAgentRuntimeVersionsByCapacityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the agent runtime versions that are associated with a capacity provider. Use this operation to identify the runtimes you must disassociate before you can delete the capacity provider. Results are paginated; use the nextToken parameter to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAgentRuntimeVersionsByCapacityProvider(
        new ListAgentRuntimeVersionsByCapacityProviderRequest { CapacityProviderId = "some example string" });
    // TODO: Handle 'response' of type ListAgentRuntimeVersionsByCapacityProviderOutput
}
catch (ApiException<ListAgentRuntimeVersionsByCapacityProviderError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAgentRuntimeVersionsByCapacityProviderRequest](src/AmazonBedrock/Requests/Operations/ListAgentRuntimeVersionsByCapacityProviderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAgentRuntimeVersionsByCapacityProviderOutput](src/AmazonBedrock/Models/ListAgentRuntimeVersionsByCapacityProviderOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAgentRuntimeVersionsByCapacityProviderError](src/AmazonBedrock/Errors/ListAgentRuntimeVersionsByCapacityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAutomatedReasoningPolicyTestResultsResponse&gt; ListAutomatedReasoningPolicyTestResults(ListAutomatedReasoningPolicyTestResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists test results for an Automated Reasoning policy, showing how the policy performed against various test scenarios and validation checks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAutomatedReasoningPolicyTestResults(
        new ListAutomatedReasoningPolicyTestResultsRequest
        {
            PolicyArn = "some example string",
            BuildWorkflowId = "some example string",
        });
    // TODO: Handle 'response' of type ListAutomatedReasoningPolicyTestResultsResponse
}
catch (ApiException<ListAutomatedReasoningPolicyTestResultsError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAutomatedReasoningPolicyTestResultsRequest](src/AmazonBedrock/Requests/Operations/ListAutomatedReasoningPolicyTestResultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAutomatedReasoningPolicyTestResultsResponse](src/AmazonBedrock/Models/ListAutomatedReasoningPolicyTestResultsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAutomatedReasoningPolicyTestResultsError](src/AmazonBedrock/Errors/ListAutomatedReasoningPolicyTestResultsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataAutomationLibraryEntitiesResponse&gt; ListDataAutomationLibraryEntities(ListDataAutomationLibraryEntitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all stored entities in the library

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListDataAutomationLibraryEntities(
        new ListDataAutomationLibraryEntitiesRequest
        {
            LibraryArn = "some example string",
            EntityType = EntityType.Vocabulary,
        });
    // TODO: Handle 'response' of type ListDataAutomationLibraryEntitiesResponse
}
catch (ApiException<ListDataAutomationLibraryEntitiesError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataAutomationLibraryEntitiesRequest](src/AmazonBedrock/Requests/Operations/ListDataAutomationLibraryEntitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataAutomationLibraryEntitiesResponse](src/AmazonBedrock/Models/ListDataAutomationLibraryEntitiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListDataAutomationLibraryEntitiesError](src/AmazonBedrock/Errors/ListDataAutomationLibraryEntitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFoundationModelAgreementOffersResponse&gt; ListFoundationModelAgreementOffers(ListFoundationModelAgreementOffersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the offers associated with the specified model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListFoundationModelAgreementOffers(
        new ListFoundationModelAgreementOffersRequest { ModelId = "some example string" });
    // TODO: Handle 'response' of type ListFoundationModelAgreementOffersResponse
}
catch (ApiException<ListFoundationModelAgreementOffersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFoundationModelAgreementOffersRequest](src/AmazonBedrock/Requests/Operations/ListFoundationModelAgreementOffersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFoundationModelAgreementOffersResponse](src/AmazonBedrock/Models/ListFoundationModelAgreementOffersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListFoundationModelAgreementOffersError](src/AmazonBedrock/Errors/ListFoundationModelAgreementOffersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMemoryExtractionJobsOutput&gt; ListMemoryExtractionJobs(ListMemoryExtractionJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all long-term memory extraction jobs that are eligible to be started with optional filtering. To use this operation, you must have the bedrock-agentcore:ListMemoryExtractionJobs permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListMemoryExtractionJobs(new ListMemoryExtractionJobsRequest
    {
        MemoryId = "some example string",
    });
    // TODO: Handle 'response' of type ListMemoryExtractionJobsOutput
}
catch (ApiException<ListMemoryExtractionJobsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMemoryExtractionJobsRequest](src/AmazonBedrock/Requests/Operations/ListMemoryExtractionJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMemoryExtractionJobsOutput](src/AmazonBedrock/Models/ListMemoryExtractionJobsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListMemoryExtractionJobsError](src/AmazonBedrock/Errors/ListMemoryExtractionJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListModelInvocationJobsResponse&gt; ListModelInvocationJobs(ListModelInvocationJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all batch inference jobs in the account. For more information, see View details about a batch inference job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListModelInvocationJobs(new ListModelInvocationJobsRequest());
    // TODO: Handle 'response' of type ListModelInvocationJobsResponse
}
catch (ApiException<ListModelInvocationJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListModelInvocationJobsRequest](src/AmazonBedrock/Requests/Operations/ListModelInvocationJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListModelInvocationJobsResponse](src/AmazonBedrock/Models/ListModelInvocationJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListModelInvocationJobsError](src/AmazonBedrock/Errors/ListModelInvocationJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPaymentConnectorsResponse&gt; ListPaymentConnectors(ListPaymentConnectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all payment connectors for a specified payment manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListPaymentConnectors(new ListPaymentConnectorsRequest
    {
        PaymentManagerId = "some example string",
    });
    // TODO: Handle 'response' of type ListPaymentConnectorsResponse
}
catch (ApiException<ListPaymentConnectorsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPaymentConnectorsRequest](src/AmazonBedrock/Requests/Operations/ListPaymentConnectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPaymentConnectorsResponse](src/AmazonBedrock/Models/ListPaymentConnectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPaymentConnectorsError](src/AmazonBedrock/Errors/ListPaymentConnectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPolicyEngineSummariesResponse&gt; ListPolicyEngineSummaries(ListPolicyEngineSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of metadata-only policy engine summaries without decrypting customer content. This lightweight read operation returns resource identifiers, status, and timestamps for each policy engine, but does not include descriptions or status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListPolicyEngineSummaries(new ListPolicyEngineSummariesRequest());
    // TODO: Handle 'response' of type ListPolicyEngineSummariesResponse
}
catch (ApiException<ListPolicyEngineSummariesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyEngineSummariesRequest](src/AmazonBedrock/Requests/Operations/ListPolicyEngineSummariesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyEngineSummariesResponse](src/AmazonBedrock/Models/ListPolicyEngineSummariesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPolicyEngineSummariesError](src/AmazonBedrock/Errors/ListPolicyEngineSummariesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPolicyGenerationAssetsResponse&gt; ListPolicyGenerationAssets(ListPolicyGenerationAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of generated policy assets from a policy generation request within the AgentCore Policy system. This operation returns the actual Dogwood policies and related artifacts produced by the AI-powered policy generation process, allowing users to review and select from multiple generated policy options.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListPolicyGenerationAssets(new ListPolicyGenerationAssetsRequest
    {
        PolicyGenerationId = "some example string",
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type ListPolicyGenerationAssetsResponse
}
catch (ApiException<ListPolicyGenerationAssetsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyGenerationAssetsRequest](src/AmazonBedrock/Requests/Operations/ListPolicyGenerationAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyGenerationAssetsResponse](src/AmazonBedrock/Models/ListPolicyGenerationAssetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPolicyGenerationAssetsError](src/AmazonBedrock/Errors/ListPolicyGenerationAssetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPolicyGenerationSummariesResponse&gt; ListPolicyGenerationSummaries(ListPolicyGenerationSummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of metadata-only policy generation summaries within a policy engine without decrypting customer content. This lightweight read operation returns resource identifiers, status, timestamps, and findings for each policy generation, but does not include status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListPolicyGenerationSummaries(new ListPolicyGenerationSummariesRequest
    {
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type ListPolicyGenerationSummariesResponse
}
catch (ApiException<ListPolicyGenerationSummariesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyGenerationSummariesRequest](src/AmazonBedrock/Requests/Operations/ListPolicyGenerationSummariesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyGenerationSummariesResponse](src/AmazonBedrock/Models/ListPolicyGenerationSummariesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPolicyGenerationSummariesError](src/AmazonBedrock/Errors/ListPolicyGenerationSummariesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPolicySummariesResponse&gt; ListPolicySummaries(ListPolicySummariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a paginated list of metadata-only policy summaries within a policy engine without decrypting customer content. This lightweight read operation returns resource identifiers, status, and timestamps for each policy, but does not include policy definitions, descriptions, or status reasons. Because this operation does not require access to the customer's KMS key, it is suitable for resource discovery, inventory, and integration scenarios where only metadata is needed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListPolicySummaries(new ListPolicySummariesRequest
    {
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type ListPolicySummariesResponse
}
catch (ApiException<ListPolicySummariesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicySummariesRequest](src/AmazonBedrock/Requests/Operations/ListPolicySummariesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicySummariesResponse](src/AmazonBedrock/Models/ListPolicySummariesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPolicySummariesError](src/AmazonBedrock/Errors/ListPolicySummariesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the tags associated with the specified resource. For more information, see Tagging resources in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListTagsForResource(new ListTagsForResourceOperationRequest());
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonBedrock/Requests/Operations/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonBedrock/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonBedrock/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BedrockAgentListTagsForResourceResponse&gt; ListTagsForResourceAmazonBedrockOperationsApi(ListTagsForResourceAmazonBedrockOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the tags for the resource you specify.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListTagsForResourceAmazonBedrockOperationsApi(
        new ListTagsForResourceAmazonBedrockOperationsApiRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type BedrockAgentListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceAmazonBedrockOperationsApiError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceAmazonBedrockOperationsApiRequest](src/AmazonBedrock/Requests/Operations/ListTagsForResourceAmazonBedrockOperationsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BedrockAgentListTagsForResourceResponse](src/AmazonBedrock/Models/BedrockAgentListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceAmazonBedrockOperationsApiError](src/AmazonBedrock/Errors/ListTagsForResourceAmazonBedrockOperationsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResourceAmazonBedrockOperationsApiPost(ListTagsForResourceAmazonBedrockOperationsApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List tags for an Amazon Bedrock Data Automation resource

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsForResourceAmazonBedrockOperationsApiPost(
        new ListTagsForResourceAmazonBedrockOperationsApiPostRequest
        {
            XAmzTarget = XAmzTargetListTagsForResource.AmazonBedrockKeystoneRuntimeServiceListTagsForResource,
        });
}
catch (ApiException<ListTagsForResourceAmazonBedrockOperationsApiPostError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceAmazonBedrockOperationsApiPostRequest](src/AmazonBedrock/Requests/Operations/ListTagsForResourceAmazonBedrockOperationsApiPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceAmazonBedrockOperationsApiPostError](src/AmazonBedrock/Errors/ListTagsForResourceAmazonBedrockOperationsApiPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;OptimizePromptResponse&gt; OptimizePrompt(OptimizePromptOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Optimizes a prompt for the task that you specify. For more information, see Optimize a prompt in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.OptimizePrompt(new OptimizePromptOperationRequest());
    // TODO: Handle 'response' of type OptimizePromptResponse
}
catch (ApiException<OptimizePromptError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OptimizePromptOperationRequest](src/AmazonBedrock/Requests/Operations/OptimizePromptOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[OptimizePromptResponse](src/AmazonBedrock/Models/OptimizePromptResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[OptimizePromptError](src/AmazonBedrock/Errors/OptimizePromptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutAccountDataRetentionResponse&gt; PutAccountDataRetention(PutAccountDataRetentionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the account-wide data retention mode for Amazon Bedrock.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutAccountDataRetention(new PutAccountDataRetentionRequest());
    // TODO: Handle 'response' of type PutAccountDataRetentionResponse
}
catch (ApiException<PutAccountDataRetentionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAccountDataRetentionRequest](src/AmazonBedrock/Requests/Operations/PutAccountDataRetentionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutAccountDataRetentionResponse](src/AmazonBedrock/Models/PutAccountDataRetentionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[PutAccountDataRetentionError](src/AmazonBedrock/Errors/PutAccountDataRetentionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutUseCaseForModelAccess(PutUseCaseForModelAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Put usecase for model access.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutUseCaseForModelAccess(new PutUseCaseForModelAccessRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutUseCaseForModelAccessError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutUseCaseForModelAccessRequest](src/AmazonBedrock/Requests/Operations/PutUseCaseForModelAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[PutUseCaseForModelAccessError](src/AmazonBedrock/Errors/PutUseCaseForModelAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterMarketplaceModelEndpointResponse&gt; RegisterMarketplaceModelEndpoint(RegisterMarketplaceModelEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers an existing Amazon SageMaker endpoint with Amazon Bedrock Marketplace, allowing it to be used with Amazon Bedrock APIs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RegisterMarketplaceModelEndpoint(new RegisterMarketplaceModelEndpointRequest
    {
        EndpointIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type RegisterMarketplaceModelEndpointResponse
}
catch (ApiException<RegisterMarketplaceModelEndpointError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterMarketplaceModelEndpointRequest](src/AmazonBedrock/Requests/Operations/RegisterMarketplaceModelEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterMarketplaceModelEndpointResponse](src/AmazonBedrock/Models/RegisterMarketplaceModelEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[RegisterMarketplaceModelEndpointError](src/AmazonBedrock/Errors/RegisterMarketplaceModelEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RerankResponse&gt; Rerank(RerankOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reranks the relevance of sources based on queries. For more information, see Improve the relevance of query responses with a reranker model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.Rerank(new RerankOperationRequest());
    // TODO: Handle 'response' of type RerankResponse
}
catch (ApiException<RerankError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RerankOperationRequest](src/AmazonBedrock/Requests/Operations/RerankOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RerankResponse](src/AmazonBedrock/Models/RerankResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[RerankError](src/AmazonBedrock/Errors/RerankError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RetrieveResponse&gt; Retrieve(RetrieveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queries a knowledge base and retrieves information from it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.Retrieve(new RetrieveRequest { KnowledgeBaseId = "some example string" });
    // TODO: Handle 'response' of type RetrieveResponse
}
catch (ApiException<RetrieveError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveRequest](src/AmazonBedrock/Requests/Operations/RetrieveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RetrieveResponse](src/AmazonBedrock/Models/RetrieveResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[RetrieveError](src/AmazonBedrock/Errors/RetrieveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RetrieveAndGenerateResponse&gt; RetrieveAndGenerate(RetrieveAndGenerateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queries a knowledge base and generates responses based on the retrieved results and using the specified foundation model or inference profile. The response only cites sources that are relevant to the query. This API cannot be used with managed knowledge bases. Use AgenticRetrieveStream or Retrieve with managed knowledge bases.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RetrieveAndGenerate(new RetrieveAndGenerateOperationRequest());
    // TODO: Handle 'response' of type RetrieveAndGenerateResponse
}
catch (ApiException<RetrieveAndGenerateError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAndGenerateOperationRequest](src/AmazonBedrock/Requests/Operations/RetrieveAndGenerateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RetrieveAndGenerateResponse](src/AmazonBedrock/Models/RetrieveAndGenerateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[RetrieveAndGenerateError](src/AmazonBedrock/Errors/RetrieveAndGenerateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RetrieveAndGenerateStreamResponse&gt; RetrieveAndGenerateStream(RetrieveAndGenerateStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queries a knowledge base and generates responses based on the retrieved results, with output in streaming format. This API cannot be used with managed knowledge bases. Use AgenticRetrieveStream or Retrieve with managed knowledge bases. The CLI doesn't support streaming operations in Amazon Bedrock, including InvokeModelWithResponseStream. This operation requires permission for the bedrock:RetrieveAndGenerate action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RetrieveAndGenerateStream(new RetrieveAndGenerateStreamOperationRequest());
    // TODO: Handle 'response' of type RetrieveAndGenerateStreamResponse
}
catch (ApiException<RetrieveAndGenerateStreamError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveAndGenerateStreamOperationRequest](src/AmazonBedrock/Requests/Operations/RetrieveAndGenerateStreamOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RetrieveAndGenerateStreamResponse](src/AmazonBedrock/Models/RetrieveAndGenerateStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[RetrieveAndGenerateStreamError](src/AmazonBedrock/Errors/RetrieveAndGenerateStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RetrieveMemoryRecordsOutput&gt; RetrieveMemoryRecords(RetrieveMemoryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches for and retrieves memory records from an AgentCore Memory resource based on specified search criteria. We recommend using pagination to ensure that the operation returns quickly and successfully. To use this operation, you must have the bedrock-agentcore:RetrieveMemoryRecords permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RetrieveMemoryRecords(new RetrieveMemoryRecordsRequest
    {
        MemoryId = "some example string",
    });
    // TODO: Handle 'response' of type RetrieveMemoryRecordsOutput
}
catch (ApiException<RetrieveMemoryRecordsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveMemoryRecordsRequest](src/AmazonBedrock/Requests/Operations/RetrieveMemoryRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RetrieveMemoryRecordsOutput](src/AmazonBedrock/Models/RetrieveMemoryRecordsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[RetrieveMemoryRecordsError](src/AmazonBedrock/Errors/RetrieveMemoryRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RotatePaymentConnectorCredentialsResponse&gt; RotatePaymentConnectorCredentials(RotatePaymentConnectorCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replaces the service-managed credentials of a payment connector with newly issued credentials. Use this operation only for payment connectors with a provisionMode of QUICK_CREATE. For payment connectors with a provisionMode of MANUAL, call UpdatePaymentCredentialProvider instead after rotating credentials with the payment provider directly. The rotation finishes before the response is returned, and only one rotation runs at a time for a given payment connector. When it succeeds, the new credential is in effect and the payment connector stays in the READY state. When it fails, an error is returned, the payment connector and its existing credential are left unchanged, and you can retry the request. Rotation replaces the credential on the connector's credential provider, so every payment connector that uses that provider is affected. Replace any copy of the previous credential that you use outside AgentCore.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RotatePaymentConnectorCredentials(
        new RotatePaymentConnectorCredentialsRequest
        {
            PaymentManagerId = "some example string",
            PaymentConnectorId = "some example string",
        });
    // TODO: Handle 'response' of type RotatePaymentConnectorCredentialsResponse
}
catch (ApiException<RotatePaymentConnectorCredentialsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RotatePaymentConnectorCredentialsRequest](src/AmazonBedrock/Requests/Operations/RotatePaymentConnectorCredentialsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RotatePaymentConnectorCredentialsResponse](src/AmazonBedrock/Models/RotatePaymentConnectorCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[RotatePaymentConnectorCredentialsError](src/AmazonBedrock/Errors/RotatePaymentConnectorCredentialsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SaveBrowserSessionProfileResponse&gt; SaveBrowserSessionProfile(SaveBrowserSessionProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Saves the current state of a browser session as a reusable profile in Amazon Bedrock AgentCore. A browser profile captures persistent browser data such as cookies and local storage from an active session, enabling you to reuse this data in future browser sessions. To save a browser session profile, you must specify the profile identifier, browser identifier, and session ID. The session must be active when saving the profile. Once saved, the profile can be used with the StartBrowserSession operation to initialize new sessions with the stored browser state. Browser profiles are useful for scenarios that require persistent authentication, maintaining user preferences across sessions, or continuing tasks that depend on previously stored browser data. The following operations are related to SaveBrowserSessionProfile: StartBrowserSession GetBrowserSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SaveBrowserSessionProfile(new SaveBrowserSessionProfileRequest
    {
        ProfileIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type SaveBrowserSessionProfileResponse
}
catch (ApiException<SaveBrowserSessionProfileError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SaveBrowserSessionProfileRequest](src/AmazonBedrock/Requests/Operations/SaveBrowserSessionProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SaveBrowserSessionProfileResponse](src/AmazonBedrock/Models/SaveBrowserSessionProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[SaveBrowserSessionProfileError](src/AmazonBedrock/Errors/SaveBrowserSessionProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchRegistryRecordsResponse&gt; SearchRegistryRecords(SearchRegistryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches for registry records using semantic, lexical, or hybrid queries. Returns metadata for matching records ordered by relevance within the specified registry.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SearchRegistryRecords(new SearchRegistryRecordsRequest());
    // TODO: Handle 'response' of type SearchRegistryRecordsResponse
}
catch (ApiException<SearchRegistryRecordsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchRegistryRecordsRequest](src/AmazonBedrock/Requests/Operations/SearchRegistryRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchRegistryRecordsResponse](src/AmazonBedrock/Models/SearchRegistryRecordsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[SearchRegistryRecordsError](src/AmazonBedrock/Errors/SearchRegistryRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartAutomatedReasoningPolicyBuildWorkflowResponse&gt; StartAutomatedReasoningPolicyBuildWorkflow(StartAutomatedReasoningPolicyBuildWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a new build workflow for an Automated Reasoning policy. This initiates the process of analyzing source documents and generating policy rules, variables, and types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartAutomatedReasoningPolicyBuildWorkflow(
        new StartAutomatedReasoningPolicyBuildWorkflowRequest
        {
            PolicyArn = "some example string",
            BuildWorkflowType = BuildWorkflowTypeAmazonBedrockOperationsApi.IngestContent,
        });
    // TODO: Handle 'response' of type StartAutomatedReasoningPolicyBuildWorkflowResponse
}
catch (ApiException<StartAutomatedReasoningPolicyBuildWorkflowError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartAutomatedReasoningPolicyBuildWorkflowRequest](src/AmazonBedrock/Requests/Operations/StartAutomatedReasoningPolicyBuildWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartAutomatedReasoningPolicyBuildWorkflowResponse](src/AmazonBedrock/Models/StartAutomatedReasoningPolicyBuildWorkflowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StartAutomatedReasoningPolicyBuildWorkflowError](src/AmazonBedrock/Errors/StartAutomatedReasoningPolicyBuildWorkflowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartAutomatedReasoningPolicyTestWorkflowResponse&gt; StartAutomatedReasoningPolicyTestWorkflow(StartAutomatedReasoningPolicyTestWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates a test workflow to validate Automated Reasoning policy tests. The workflow executes the specified tests against the policy and generates validation results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartAutomatedReasoningPolicyTestWorkflow(
        new StartAutomatedReasoningPolicyTestWorkflowRequest
        {
            PolicyArn = "some example string",
            BuildWorkflowId = "some example string",
        });
    // TODO: Handle 'response' of type StartAutomatedReasoningPolicyTestWorkflowResponse
}
catch (ApiException<StartAutomatedReasoningPolicyTestWorkflowError> ex)
{
    if (ex.Error.TryGetResourceInUseException(out var error))
    {
        // TODO: Handle 'error' of type ResourceInUseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartAutomatedReasoningPolicyTestWorkflowRequest](src/AmazonBedrock/Requests/Operations/StartAutomatedReasoningPolicyTestWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartAutomatedReasoningPolicyTestWorkflowResponse](src/AmazonBedrock/Models/StartAutomatedReasoningPolicyTestWorkflowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StartAutomatedReasoningPolicyTestWorkflowError](src/AmazonBedrock/Errors/StartAutomatedReasoningPolicyTestWorkflowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartMemoryExtractionJobOutput&gt; StartMemoryExtractionJob(StartMemoryExtractionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a memory extraction job that processes events that failed extraction previously in an AgentCore Memory resource and produces structured memory records. When earlier extraction attempts have left events unprocessed, this job will pick up and extract those as well. To use this operation, you must have the bedrock-agentcore:StartMemoryExtractionJob permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartMemoryExtractionJob(new StartMemoryExtractionJobRequest
    {
        MemoryId = "some example string",
    });
    // TODO: Handle 'response' of type StartMemoryExtractionJobOutput
}
catch (ApiException<StartMemoryExtractionJobError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMemoryExtractionJobRequest](src/AmazonBedrock/Requests/Operations/StartMemoryExtractionJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartMemoryExtractionJobOutput](src/AmazonBedrock/Models/StartMemoryExtractionJobOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StartMemoryExtractionJobError](src/AmazonBedrock/Errors/StartMemoryExtractionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopRuntimeSessionResponse&gt; StopRuntimeSession(StopRuntimeSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a session that is running in an running AgentCore Runtime agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopRuntimeSession(new StopRuntimeSessionRequest
    {
        AgentRuntimeArn = "some example string",
        XAmznBedrockAgentCoreRuntimeSessionId = "some example string",
    });
    // TODO: Handle 'response' of type StopRuntimeSessionResponse
}
catch (ApiException<StopRuntimeSessionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopRuntimeSessionRequest](src/AmazonBedrock/Requests/Operations/StopRuntimeSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopRuntimeSessionResponse](src/AmazonBedrock/Models/StopRuntimeSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StopRuntimeSessionError](src/AmazonBedrock/Errors/StopRuntimeSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SubmitRegistryRecordForApprovalResponse&gt; SubmitRegistryRecordForApproval(SubmitRegistryRecordForApprovalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a registry record for approval. This transitions the record from DRAFT status to PENDING_APPROVAL status. If the registry has auto-approval enabled, the record is automatically approved.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SubmitRegistryRecordForApproval(new SubmitRegistryRecordForApprovalRequest
    {
        RegistryId = "some example string",
        RecordId = "some example string",
    });
    // TODO: Handle 'response' of type SubmitRegistryRecordForApprovalResponse
}
catch (ApiException<SubmitRegistryRecordForApprovalError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitRegistryRecordForApprovalRequest](src/AmazonBedrock/Requests/Operations/SubmitRegistryRecordForApprovalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SubmitRegistryRecordForApprovalResponse](src/AmazonBedrock/Models/SubmitRegistryRecordForApprovalResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[SubmitRegistryRecordForApprovalError](src/AmazonBedrock/Errors/SubmitRegistryRecordForApprovalError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SynchronizeGatewayTargetsResponse&gt; SynchronizeGatewayTargets(SynchronizeGatewayTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Synchronizes the gateway targets by fetching the latest tool definitions from the target endpoints. You cannot synchronize a target that is in a pending authorization state (CREATE_PENDING_AUTH, UPDATE_PENDING_AUTH, or SYNCHRONIZE_PENDING_AUTH). Wait for the authorization to complete or fail before synchronizing. You cannot synchronize a target that has a static tool schema (mcpToolSchema) configured. Remove the static schema through an UpdateGatewayTarget call to enable dynamic tool synchronization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SynchronizeGatewayTargets(new SynchronizeGatewayTargetsRequest
    {
        GatewayIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type SynchronizeGatewayTargetsResponse
}
catch (ApiException<SynchronizeGatewayTargetsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SynchronizeGatewayTargetsRequest](src/AmazonBedrock/Requests/Operations/SynchronizeGatewayTargetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SynchronizeGatewayTargetsResponse](src/AmazonBedrock/Models/SynchronizeGatewayTargetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[SynchronizeGatewayTargetsError](src/AmazonBedrock/Errors/SynchronizeGatewayTargetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associate tags with a resource. For more information, see Tagging resources in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.TagResource(new TagResourceOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetTooManyTagsException(out var error))
    {
        // TODO: Handle 'error' of type TooManyTagsException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonBedrock/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonBedrock/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResourceAmazonBedrockOperationsApi(TagResourceAmazonBedrockOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associate tags with a resource. For more information, see Tagging resources in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.TagResourceAmazonBedrockOperationsApi(
        new TagResourceAmazonBedrockOperationsApiRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceAmazonBedrockOperationsApiError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceAmazonBedrockOperationsApiRequest](src/AmazonBedrock/Requests/Operations/TagResourceAmazonBedrockOperationsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[TagResourceAmazonBedrockOperationsApiError](src/AmazonBedrock/Errors/TagResourceAmazonBedrockOperationsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResourceAmazonBedrockOperationsApiVariantDygmkn(TagResourceAmazonBedrockOperationsApiVariantDygmknRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tag an Amazon Bedrock Data Automation resource

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResourceAmazonBedrockOperationsApiVariantDygmkn(
        new TagResourceAmazonBedrockOperationsApiVariantDygmknRequest
        {
            XAmzTarget = XAmzTargetTagResource.AmazonBedrockKeystoneRuntimeServiceTagResource,
        });
}
catch (ApiException<TagResourceAmazonBedrockOperationsApiVariantDygmknError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceAmazonBedrockOperationsApiVariantDygmknRequest](src/AmazonBedrock/Requests/Operations/TagResourceAmazonBedrockOperationsApiVariantDygmknRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[TagResourceAmazonBedrockOperationsApiVariantDygmknError](src/AmazonBedrock/Errors/TagResourceAmazonBedrockOperationsApiVariantDygmknError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one or more tags from a resource. For more information, see Tagging resources in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UntagResource(new UntagResourceOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonBedrock/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonBedrock/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResourceAmazonBedrockOperationsApi(UntagResourceAmazonBedrockOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UntagResourceAmazonBedrockOperationsApi(
        new UntagResourceAmazonBedrockOperationsApiRequest
        {
            ResourceArn = "some example string",
            TagKeys = ["some example string"],
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceAmazonBedrockOperationsApiError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceAmazonBedrockOperationsApiRequest](src/AmazonBedrock/Requests/Operations/UntagResourceAmazonBedrockOperationsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UntagResourceAmazonBedrockOperationsApiError](src/AmazonBedrock/Errors/UntagResourceAmazonBedrockOperationsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResourceAmazonBedrockOperationsApiPost(UntagResourceAmazonBedrockOperationsApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Untag an Amazon Bedrock Data Automation resource

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResourceAmazonBedrockOperationsApiPost(
        new UntagResourceAmazonBedrockOperationsApiPostRequest
        {
            XAmzTarget = XAmzTargetUntagResource.AmazonBedrockKeystoneRuntimeServiceUntagResource,
        });
}
catch (ApiException<UntagResourceAmazonBedrockOperationsApiPostError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceAmazonBedrockOperationsApiPostRequest](src/AmazonBedrock/Requests/Operations/UntagResourceAmazonBedrockOperationsApiPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UntagResourceAmazonBedrockOperationsApiPostError](src/AmazonBedrock/Errors/UntagResourceAmazonBedrockOperationsApiPostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAutomatedReasoningPolicyAnnotationsResponse&gt; UpdateAutomatedReasoningPolicyAnnotations(UpdateAutomatedReasoningPolicyAnnotationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the annotations for an Automated Reasoning policy build workflow. This allows you to modify extracted rules, variables, and types before finalizing the policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateAutomatedReasoningPolicyAnnotations(
        new UpdateAutomatedReasoningPolicyAnnotationsRequest
        {
            PolicyArn = "some example string",
            BuildWorkflowId = "some example string",
        });
    // TODO: Handle 'response' of type UpdateAutomatedReasoningPolicyAnnotationsResponse
}
catch (ApiException<UpdateAutomatedReasoningPolicyAnnotationsError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAutomatedReasoningPolicyAnnotationsRequest](src/AmazonBedrock/Requests/Operations/UpdateAutomatedReasoningPolicyAnnotationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAutomatedReasoningPolicyAnnotationsResponse](src/AmazonBedrock/Models/UpdateAutomatedReasoningPolicyAnnotationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateAutomatedReasoningPolicyAnnotationsError](src/AmazonBedrock/Errors/UpdateAutomatedReasoningPolicyAnnotationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateMemoryOutput&gt; UpdateMemory(UpdateMemoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an Amazon Bedrock AgentCore Memory resource memory.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateMemory(new UpdateMemoryRequest { MemoryId = "some example string" });
    // TODO: Handle 'response' of type UpdateMemoryOutput
}
catch (ApiException<UpdateMemoryError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMemoryRequest](src/AmazonBedrock/Requests/Operations/UpdateMemoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateMemoryOutput](src/AmazonBedrock/Models/UpdateMemoryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateMemoryError](src/AmazonBedrock/Errors/UpdateMemoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRegistryRecordStatusResponse&gt; UpdateRegistryRecordStatus(UpdateRegistryRecordStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of a registry record. Use this operation to approve, reject, or deprecate a registry record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateRegistryRecordStatus(new UpdateRegistryRecordStatusRequest
    {
        RegistryId = "some example string",
        RecordId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateRegistryRecordStatusResponse
}
catch (ApiException<UpdateRegistryRecordStatusError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRegistryRecordStatusRequest](src/AmazonBedrock/Requests/Operations/UpdateRegistryRecordStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRegistryRecordStatusResponse](src/AmazonBedrock/Models/UpdateRegistryRecordStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateRegistryRecordStatusError](src/AmazonBedrock/Errors/UpdateRegistryRecordStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Payments

> Source: [Payments](src/AmazonBedrock/Api/Payments.cs)

<details>
<summary><code>Task&lt;CreatePaymentInstrumentResponse&gt; CreatePaymentInstrument(CreatePaymentInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new payment instrument for a connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.CreatePaymentInstrument(new CreatePaymentInstrumentRequest());
    // TODO: Handle 'response' of type CreatePaymentInstrumentResponse
}
catch (ApiException<CreatePaymentInstrumentError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePaymentInstrumentRequest](src/AmazonBedrock/Requests/Payments/CreatePaymentInstrumentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePaymentInstrumentResponse](src/AmazonBedrock/Models/CreatePaymentInstrumentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreatePaymentInstrumentError](src/AmazonBedrock/Errors/CreatePaymentInstrumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePaymentManagerResponse&gt; CreatePaymentManager(CreatePaymentManagerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new payment manager in your Amazon Web Services account. A payment manager serves as the top-level resource for managing payment processing capabilities, including payment connectors that integrate with supported payment providers. If you specify CUSTOM_JWT as the authorizerType, you must provide an authorizerConfiguration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.CreatePaymentManager(new CreatePaymentManagerRequest());
    // TODO: Handle 'response' of type CreatePaymentManagerResponse
}
catch (ApiException<CreatePaymentManagerError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePaymentManagerRequest](src/AmazonBedrock/Requests/Payments/CreatePaymentManagerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePaymentManagerResponse](src/AmazonBedrock/Models/CreatePaymentManagerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreatePaymentManagerError](src/AmazonBedrock/Errors/CreatePaymentManagerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePaymentSessionResponse&gt; CreatePaymentSession(CreatePaymentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new payment session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.CreatePaymentSession(new CreatePaymentSessionRequest());
    // TODO: Handle 'response' of type CreatePaymentSessionResponse
}
catch (ApiException<CreatePaymentSessionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePaymentSessionRequest](src/AmazonBedrock/Requests/Payments/CreatePaymentSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePaymentSessionResponse](src/AmazonBedrock/Models/CreatePaymentSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreatePaymentSessionError](src/AmazonBedrock/Errors/CreatePaymentSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePaymentInstrumentResponse&gt; DeletePaymentInstrument(DeletePaymentInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a payment instrument. This is a soft delete operation that preserves the record for audit and compliance purposes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.DeletePaymentInstrument(new DeletePaymentInstrumentRequest());
    // TODO: Handle 'response' of type DeletePaymentInstrumentResponse
}
catch (ApiException<DeletePaymentInstrumentError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePaymentInstrumentRequest](src/AmazonBedrock/Requests/Payments/DeletePaymentInstrumentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePaymentInstrumentResponse](src/AmazonBedrock/Models/DeletePaymentInstrumentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeletePaymentInstrumentError](src/AmazonBedrock/Errors/DeletePaymentInstrumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePaymentManagerResponse&gt; DeletePaymentManager(DeletePaymentManagerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a payment manager. All payment connectors associated with the payment manager must be deleted before the payment manager can be deleted. This operation initiates the deletion process asynchronously.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.DeletePaymentManager(new DeletePaymentManagerRequest
    {
        PaymentManagerId = "some example string",
    });
    // TODO: Handle 'response' of type DeletePaymentManagerResponse
}
catch (ApiException<DeletePaymentManagerError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePaymentManagerRequest](src/AmazonBedrock/Requests/Payments/DeletePaymentManagerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePaymentManagerResponse](src/AmazonBedrock/Models/DeletePaymentManagerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeletePaymentManagerError](src/AmazonBedrock/Errors/DeletePaymentManagerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePaymentSessionResponse&gt; DeletePaymentSession(DeletePaymentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a payment session. This permanently removes the payment session record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.DeletePaymentSession(new DeletePaymentSessionRequest());
    // TODO: Handle 'response' of type DeletePaymentSessionResponse
}
catch (ApiException<DeletePaymentSessionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePaymentSessionRequest](src/AmazonBedrock/Requests/Payments/DeletePaymentSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePaymentSessionResponse](src/AmazonBedrock/Models/DeletePaymentSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeletePaymentSessionError](src/AmazonBedrock/Errors/DeletePaymentSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPaymentInstrumentResponse&gt; GetPaymentInstrument(GetPaymentInstrumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a payment instrument by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.GetPaymentInstrument(new GetPaymentInstrumentRequest());
    // TODO: Handle 'response' of type GetPaymentInstrumentResponse
}
catch (ApiException<GetPaymentInstrumentError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentInstrumentRequest](src/AmazonBedrock/Requests/Payments/GetPaymentInstrumentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPaymentInstrumentResponse](src/AmazonBedrock/Models/GetPaymentInstrumentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPaymentInstrumentError](src/AmazonBedrock/Errors/GetPaymentInstrumentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPaymentInstrumentBalanceResponse&gt; GetPaymentInstrumentBalance(GetPaymentInstrumentBalanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the balance of a payment instrument.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.GetPaymentInstrumentBalance(new GetPaymentInstrumentBalanceRequest());
    // TODO: Handle 'response' of type GetPaymentInstrumentBalanceResponse
}
catch (ApiException<GetPaymentInstrumentBalanceError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentInstrumentBalanceRequest](src/AmazonBedrock/Requests/Payments/GetPaymentInstrumentBalanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPaymentInstrumentBalanceResponse](src/AmazonBedrock/Models/GetPaymentInstrumentBalanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPaymentInstrumentBalanceError](src/AmazonBedrock/Errors/GetPaymentInstrumentBalanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPaymentManagerResponse&gt; GetPaymentManager(GetPaymentManagerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific payment manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.GetPaymentManager(new GetPaymentManagerRequest
    {
        PaymentManagerId = "some example string",
    });
    // TODO: Handle 'response' of type GetPaymentManagerResponse
}
catch (ApiException<GetPaymentManagerError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentManagerRequest](src/AmazonBedrock/Requests/Payments/GetPaymentManagerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPaymentManagerResponse](src/AmazonBedrock/Models/GetPaymentManagerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPaymentManagerError](src/AmazonBedrock/Errors/GetPaymentManagerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPaymentSessionResponse&gt; GetPaymentSession(GetPaymentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a payment session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.GetPaymentSession(new GetPaymentSessionRequest());
    // TODO: Handle 'response' of type GetPaymentSessionResponse
}
catch (ApiException<GetPaymentSessionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentSessionRequest](src/AmazonBedrock/Requests/Payments/GetPaymentSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPaymentSessionResponse](src/AmazonBedrock/Models/GetPaymentSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPaymentSessionError](src/AmazonBedrock/Errors/GetPaymentSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPaymentInstrumentsResponse&gt; ListPaymentInstruments(ListPaymentInstrumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List payment instruments for a manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.ListPaymentInstruments(new ListPaymentInstrumentsRequest());
    // TODO: Handle 'response' of type ListPaymentInstrumentsResponse
}
catch (ApiException<ListPaymentInstrumentsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPaymentInstrumentsRequest](src/AmazonBedrock/Requests/Payments/ListPaymentInstrumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPaymentInstrumentsResponse](src/AmazonBedrock/Models/ListPaymentInstrumentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPaymentInstrumentsError](src/AmazonBedrock/Errors/ListPaymentInstrumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPaymentManagersResponse&gt; ListPaymentManagers(ListPaymentManagersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all payment managers in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.ListPaymentManagers(new ListPaymentManagersRequest());
    // TODO: Handle 'response' of type ListPaymentManagersResponse
}
catch (ApiException<ListPaymentManagersError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPaymentManagersRequest](src/AmazonBedrock/Requests/Payments/ListPaymentManagersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPaymentManagersResponse](src/AmazonBedrock/Models/ListPaymentManagersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPaymentManagersError](src/AmazonBedrock/Errors/ListPaymentManagersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPaymentSessionsResponse&gt; ListPaymentSessions(ListPaymentSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List payment sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.ListPaymentSessions(new ListPaymentSessionsRequest());
    // TODO: Handle 'response' of type ListPaymentSessionsResponse
}
catch (ApiException<ListPaymentSessionsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPaymentSessionsRequest](src/AmazonBedrock/Requests/Payments/ListPaymentSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPaymentSessionsResponse](src/AmazonBedrock/Models/ListPaymentSessionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPaymentSessionsError](src/AmazonBedrock/Errors/ListPaymentSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProcessPaymentResponse&gt; ProcessPayment(ProcessPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Processes a payment using a payment instrument within a payment session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.ProcessPayment(new ProcessPaymentRequest());
    // TODO: Handle 'response' of type ProcessPaymentResponse
}
catch (ApiException<ProcessPaymentError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProcessPaymentRequest](src/AmazonBedrock/Requests/Payments/ProcessPaymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProcessPaymentResponse](src/AmazonBedrock/Models/ProcessPaymentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ProcessPaymentError](src/AmazonBedrock/Errors/ProcessPaymentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePaymentManagerResponse&gt; UpdatePaymentManager(UpdatePaymentManagerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing payment manager. This operation uses PATCH semantics, so you only need to specify the fields you want to change.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.UpdatePaymentManager(new UpdatePaymentManagerRequest
    {
        PaymentManagerId = "some example string",
    });
    // TODO: Handle 'response' of type UpdatePaymentManagerResponse
}
catch (ApiException<UpdatePaymentManagerError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePaymentManagerRequest](src/AmazonBedrock/Requests/Payments/UpdatePaymentManagerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePaymentManagerResponse](src/AmazonBedrock/Models/UpdatePaymentManagerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdatePaymentManagerError](src/AmazonBedrock/Errors/UpdatePaymentManagerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policies

> Source: [Policies](src/AmazonBedrock/Api/Policies.cs)

<details>
<summary><code>Task&lt;CreatePolicyResponse&gt; CreatePolicy(CreatePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a policy within the AgentCore Policy system. Policies provide real-time, deterministic control over agentic interactions with AgentCore Gateway. Using Cedar or Dogwood, you can define fine-grained policies that specify which interactions with Gateway tools are permitted based on input parameters and OAuth claims, ensuring agents operate within defined boundaries and business rules. The policy is validated during creation against the Cedar schema generated from the Gateway's tools' input schemas, which defines the available tools, their parameters, and expected data types. This is an asynchronous operation. Use the GetPolicy operation to poll the status field to track completion. If the new policy is a temporal policy, creating it invalidates the policy engine's active temporal sessions. For more information about temporal policy sessions, see session-based temporal policies. The policy engine returns an HTTP 409 ConflictException to in-flight sessions. To resume, you must start a new session with a new session ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.CreatePolicy(new CreatePolicyRequest
    {
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type CreatePolicyResponse
}
catch (ApiException<CreatePolicyError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePolicyRequest](src/AmazonBedrock/Requests/Policies/CreatePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePolicyResponse](src/AmazonBedrock/Models/CreatePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreatePolicyError](src/AmazonBedrock/Errors/CreatePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePolicyResponse&gt; DeletePolicy(DeletePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing policy from the AgentCore Policy system. Once deleted, the policy can no longer be used for agent behavior control and all references to it become invalid. This is an asynchronous operation. Use the GetPolicy operation to poll the status field to track completion.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.DeletePolicy(new DeletePolicyRequest
    {
        PolicyEngineId = "some example string",
        PolicyId = "some example string",
    });
    // TODO: Handle 'response' of type DeletePolicyResponse
}
catch (ApiException<DeletePolicyError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyRequest](src/AmazonBedrock/Requests/Policies/DeletePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePolicyResponse](src/AmazonBedrock/Models/DeletePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyError](src/AmazonBedrock/Errors/DeletePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyResponse&gt; GetPolicy(GetPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific policy within the AgentCore Policy system. This operation returns the complete policy definition, metadata, and current status, allowing administrators to review and manage policy configurations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.GetPolicy(new GetPolicyRequest
    {
        PolicyEngineId = "some example string",
        PolicyId = "some example string",
    });
    // TODO: Handle 'response' of type GetPolicyResponse
}
catch (ApiException<GetPolicyError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyRequest](src/AmazonBedrock/Requests/Policies/GetPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyResponse](src/AmazonBedrock/Models/GetPolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPolicyError](src/AmazonBedrock/Errors/GetPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPoliciesResponse&gt; ListPolicies(ListPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of policies within the AgentCore Policy engine. This operation supports pagination and filtering to help administrators manage and discover policies across policy engines. Results can be filtered by policy engine or resource associations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.ListPolicies(new ListPoliciesRequest
    {
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type ListPoliciesResponse
}
catch (ApiException<ListPoliciesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPoliciesRequest](src/AmazonBedrock/Requests/Policies/ListPoliciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPoliciesResponse](src/AmazonBedrock/Models/ListPoliciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPoliciesError](src/AmazonBedrock/Errors/ListPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePolicyResponse&gt; UpdatePolicy(UpdatePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing policy within the AgentCore Policy system. This operation allows modification of the policy description and definition while maintaining the policy's identity. The updated policy is validated against the Cedar schema before being applied. This is an asynchronous operation. Use the GetPolicy operation to poll the status field to track completion. If the updated policy is a temporal policy, the policy engine invalidates all active temporal sessions. If the update adds or removes temporal operators, the policy engine also invalidates active temporal sessions. For more information about temporal policy sessions, see session-based temporal policies. The policy engine returns an HTTP 409 ConflictException to in-flight sessions. To resume, you must start a new session with a new session ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policies.UpdatePolicy(new UpdatePolicyRequest
    {
        PolicyEngineId = "some example string",
        PolicyId = "some example string",
    });
    // TODO: Handle 'response' of type UpdatePolicyResponse
}
catch (ApiException<UpdatePolicyError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePolicyRequest](src/AmazonBedrock/Requests/Policies/UpdatePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePolicyResponse](src/AmazonBedrock/Models/UpdatePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdatePolicyError](src/AmazonBedrock/Errors/UpdatePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PolicyEngines

> Source: [PolicyEngines](src/AmazonBedrock/Api/PolicyEngines.cs)

<details>
<summary><code>Task&lt;CreatePolicyEngineResponse&gt; CreatePolicyEngine(CreatePolicyEngineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new policy engine within the AgentCore Policy system. A policy engine is a collection of policies that evaluates and authorizes agent tool calls. When associated with Gateways (each Gateway can be associated with at most one policy engine, but multiple Gateways can be associated with the same engine), the policy engine intercepts all agent requests and determines whether to allow or deny each action based on the defined policies. This is an asynchronous operation. Use the GetPolicyEngine operation to poll the status field to track completion.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyEngines.CreatePolicyEngine(new CreatePolicyEngineRequest());
    // TODO: Handle 'response' of type CreatePolicyEngineResponse
}
catch (ApiException<CreatePolicyEngineError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePolicyEngineRequest](src/AmazonBedrock/Requests/PolicyEngines/CreatePolicyEngineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePolicyEngineResponse](src/AmazonBedrock/Models/CreatePolicyEngineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreatePolicyEngineError](src/AmazonBedrock/Errors/CreatePolicyEngineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePolicyEngineResponse&gt; DeletePolicyEngine(DeletePolicyEngineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing policy engine from the AgentCore Policy system. The policy engine must not have any associated policies before deletion. Once deleted, the policy engine and all its configurations become unavailable for policy management and evaluation. This is an asynchronous operation. Use the GetPolicyEngine operation to poll the status field to track completion.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyEngines.DeletePolicyEngine(new DeletePolicyEngineRequest
    {
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type DeletePolicyEngineResponse
}
catch (ApiException<DeletePolicyEngineError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyEngineRequest](src/AmazonBedrock/Requests/PolicyEngines/DeletePolicyEngineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePolicyEngineResponse](src/AmazonBedrock/Models/DeletePolicyEngineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyEngineError](src/AmazonBedrock/Errors/DeletePolicyEngineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPolicyEngineResponse&gt; GetPolicyEngine(GetPolicyEngineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific policy engine within the AgentCore Policy system. This operation returns the complete policy engine configuration, metadata, and current status, allowing administrators to review and manage policy engine settings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyEngines.GetPolicyEngine(new GetPolicyEngineRequest
    {
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type GetPolicyEngineResponse
}
catch (ApiException<GetPolicyEngineError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyEngineRequest](src/AmazonBedrock/Requests/PolicyEngines/GetPolicyEngineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyEngineResponse](src/AmazonBedrock/Models/GetPolicyEngineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPolicyEngineError](src/AmazonBedrock/Errors/GetPolicyEngineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPolicyEnginesResponse&gt; ListPolicyEngines(ListPolicyEnginesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of policy engines within the AgentCore Policy system. This operation supports pagination to help administrators discover and manage policy engines across their account. Each policy engine serves as a container for related policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyEngines.ListPolicyEngines(new ListPolicyEnginesRequest());
    // TODO: Handle 'response' of type ListPolicyEnginesResponse
}
catch (ApiException<ListPolicyEnginesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyEnginesRequest](src/AmazonBedrock/Requests/PolicyEngines/ListPolicyEnginesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyEnginesResponse](src/AmazonBedrock/Models/ListPolicyEnginesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPolicyEnginesError](src/AmazonBedrock/Errors/ListPolicyEnginesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePolicyEngineResponse&gt; UpdatePolicyEngine(UpdatePolicyEngineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing policy engine within the AgentCore Policy system. This operation allows modification of the policy engine description while maintaining its identity. This is an asynchronous operation. Use the GetPolicyEngine operation to poll the status field to track completion.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyEngines.UpdatePolicyEngine(new UpdatePolicyEngineRequest
    {
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type UpdatePolicyEngineResponse
}
catch (ApiException<UpdatePolicyEngineError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePolicyEngineRequest](src/AmazonBedrock/Requests/PolicyEngines/UpdatePolicyEngineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePolicyEngineResponse](src/AmazonBedrock/Models/UpdatePolicyEngineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdatePolicyEngineError](src/AmazonBedrock/Errors/UpdatePolicyEngineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PolicyGenerations

> Source: [PolicyGenerations](src/AmazonBedrock/Api/PolicyGenerations.cs)

<details>
<summary><code>Task&lt;GetPolicyGenerationResponse&gt; GetPolicyGeneration(GetPolicyGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a policy generation request within the AgentCore Policy system. Policy generation converts natural language descriptions into Dogwood policy statements using AI-powered translation, enabling non-technical users to create policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyGenerations.GetPolicyGeneration(new GetPolicyGenerationRequest
    {
        PolicyGenerationId = "some example string",
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type GetPolicyGenerationResponse
}
catch (ApiException<GetPolicyGenerationError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyGenerationRequest](src/AmazonBedrock/Requests/PolicyGenerations/GetPolicyGenerationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPolicyGenerationResponse](src/AmazonBedrock/Models/GetPolicyGenerationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPolicyGenerationError](src/AmazonBedrock/Errors/GetPolicyGenerationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPolicyGenerationsResponse&gt; ListPolicyGenerations(ListPolicyGenerationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of policy generation requests within the AgentCore Policy system. This operation supports pagination and filtering to help track and manage AI-powered policy generation operations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyGenerations.ListPolicyGenerations(new ListPolicyGenerationsRequest
    {
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type ListPolicyGenerationsResponse
}
catch (ApiException<ListPolicyGenerationsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPolicyGenerationsRequest](src/AmazonBedrock/Requests/PolicyGenerations/ListPolicyGenerationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPolicyGenerationsResponse](src/AmazonBedrock/Models/ListPolicyGenerationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPolicyGenerationsError](src/AmazonBedrock/Errors/ListPolicyGenerationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartPolicyGenerationResponse&gt; StartPolicyGeneration(StartPolicyGenerationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates the AI-powered generation of Dogwood policies from natural language descriptions within the AgentCore Policy system. This feature enables both technical and non-technical users to create policies by describing their authorization requirements in plain English, which is then automatically translated into formal Dogwood policy statements. The generation process analyzes the natural language input along with the Gateway's tool context to produce validated policy options. Generated policy assets are automatically deleted after 7 days, so you should review and create policies from the generated assets within this timeframe. Once created, policies are permanent and not subject to this expiration. Generated policies should be reviewed and tested in log-only mode before deploying to production. Use this when you want to describe policy intent naturally rather than learning Dogwood syntax, though generated policies may require refinement for complex scenarios.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyGenerations.StartPolicyGeneration(new StartPolicyGenerationRequest
    {
        PolicyEngineId = "some example string",
    });
    // TODO: Handle 'response' of type StartPolicyGenerationResponse
}
catch (ApiException<StartPolicyGenerationError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartPolicyGenerationRequest](src/AmazonBedrock/Requests/PolicyGenerations/StartPolicyGenerationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartPolicyGenerationResponse](src/AmazonBedrock/Models/StartPolicyGenerationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StartPolicyGenerationError](src/AmazonBedrock/Errors/StartPolicyGenerationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PromptRouters

> Source: [PromptRouters](src/AmazonBedrock/Api/PromptRouters.cs)

<details>
<summary><code>Task&lt;CreatePromptRouterResponse&gt; CreatePromptRouter(CreatePromptRouterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a prompt router that manages the routing of requests between multiple foundation models based on the routing criteria.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PromptRouters.CreatePromptRouter(new CreatePromptRouterRequest());
    // TODO: Handle 'response' of type CreatePromptRouterResponse
}
catch (ApiException<CreatePromptRouterError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePromptRouterRequest](src/AmazonBedrock/Requests/PromptRouters/CreatePromptRouterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePromptRouterResponse](src/AmazonBedrock/Models/CreatePromptRouterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreatePromptRouterError](src/AmazonBedrock/Errors/CreatePromptRouterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePromptRouter(DeletePromptRouterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified prompt router. This action cannot be undone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PromptRouters.DeletePromptRouter(new DeletePromptRouterRequest
    {
        PromptRouterArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePromptRouterError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePromptRouterRequest](src/AmazonBedrock/Requests/PromptRouters/DeletePromptRouterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeletePromptRouterError](src/AmazonBedrock/Errors/DeletePromptRouterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPromptRouterResponse&gt; GetPromptRouter(GetPromptRouterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a prompt router.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PromptRouters.GetPromptRouter(new GetPromptRouterRequest
    {
        PromptRouterArn = "some example string",
    });
    // TODO: Handle 'response' of type GetPromptRouterResponse
}
catch (ApiException<GetPromptRouterError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPromptRouterRequest](src/AmazonBedrock/Requests/PromptRouters/GetPromptRouterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPromptRouterResponse](src/AmazonBedrock/Models/GetPromptRouterResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPromptRouterError](src/AmazonBedrock/Errors/GetPromptRouterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPromptRoutersResponse&gt; ListPromptRouters(ListPromptRoutersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of prompt routers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PromptRouters.ListPromptRouters(new ListPromptRoutersRequest());
    // TODO: Handle 'response' of type ListPromptRoutersResponse
}
catch (ApiException<ListPromptRoutersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPromptRoutersRequest](src/AmazonBedrock/Requests/PromptRouters/ListPromptRoutersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPromptRoutersResponse](src/AmazonBedrock/Models/ListPromptRoutersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPromptRoutersError](src/AmazonBedrock/Errors/ListPromptRoutersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Prompts

> Source: [Prompts](src/AmazonBedrock/Api/Prompts.cs)

<details>
<summary><code>Task&lt;CreatePromptResponse&gt; CreatePrompt(CreatePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a prompt in your prompt library that you can add to a flow. For more information, see Prompt management in Amazon Bedrock, Create a prompt using Prompt management and Prompt flows in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Prompts.CreatePrompt(new CreatePromptRequest());
    // TODO: Handle 'response' of type CreatePromptResponse
}
catch (ApiException<CreatePromptError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePromptRequest](src/AmazonBedrock/Requests/Prompts/CreatePromptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePromptResponse](src/AmazonBedrock/Models/CreatePromptResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreatePromptError](src/AmazonBedrock/Errors/CreatePromptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePromptResponse&gt; DeletePrompt(DeletePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a prompt or a version of it, depending on whether you include the promptVersion field or not. For more information, see Delete prompts from the Prompt management tool and Delete a version of a prompt from the Prompt management tool in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Prompts.DeletePrompt(new DeletePromptRequest
    {
        PromptIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type DeletePromptResponse
}
catch (ApiException<DeletePromptError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePromptRequest](src/AmazonBedrock/Requests/Prompts/DeletePromptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePromptResponse](src/AmazonBedrock/Models/DeletePromptResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeletePromptError](src/AmazonBedrock/Errors/DeletePromptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPromptResponse&gt; GetPrompt(GetPromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the working draft (DRAFT version) of a prompt or a version of it, depending on whether you include the promptVersion field or not. For more information, see View information about prompts using Prompt management and View information about a version of your prompt in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Prompts.GetPrompt(new GetPromptRequest { PromptIdentifier = "some example string" });
    // TODO: Handle 'response' of type GetPromptResponse
}
catch (ApiException<GetPromptError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPromptRequest](src/AmazonBedrock/Requests/Prompts/GetPromptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPromptResponse](src/AmazonBedrock/Models/GetPromptResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetPromptError](src/AmazonBedrock/Errors/GetPromptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPromptsResponse&gt; ListPrompts(ListPromptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns either information about the working draft (DRAFT version) of each prompt in an account, or information about of all versions of a prompt, depending on whether you include the promptIdentifier field or not. For more information, see View information about prompts using Prompt management in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Prompts.ListPrompts(new ListPromptsRequest());
    // TODO: Handle 'response' of type ListPromptsResponse
}
catch (ApiException<ListPromptsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPromptsRequest](src/AmazonBedrock/Requests/Prompts/ListPromptsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPromptsResponse](src/AmazonBedrock/Models/ListPromptsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListPromptsError](src/AmazonBedrock/Errors/ListPromptsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePromptResponse&gt; UpdatePrompt(UpdatePromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies a prompt in your prompt library. Include both fields that you want to keep and fields that you want to replace. For more information, see Prompt management in Amazon Bedrock and Edit prompts in your prompt library in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Prompts.UpdatePrompt(new UpdatePromptRequest
    {
        PromptIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdatePromptResponse
}
catch (ApiException<UpdatePromptError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePromptRequest](src/AmazonBedrock/Requests/Prompts/UpdatePromptRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePromptResponse](src/AmazonBedrock/Models/UpdatePromptResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdatePromptError](src/AmazonBedrock/Errors/UpdatePromptError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ProvisionedModelThroughput

> Source: [ProvisionedModelThroughput](src/AmazonBedrock/Api/ProvisionedModelThroughput.cs)

<details>
<summary><code>Task&lt;CreateProvisionedModelThroughputResponse&gt; CreateProvisionedModelThroughput(CreateProvisionedModelThroughputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates dedicated throughput for a base or custom model with the model units and for the duration that you specify. For pricing details, see Amazon Bedrock Pricing. For more information, see Provisioned Throughput in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisionedModelThroughput.CreateProvisionedModelThroughput(
        new CreateProvisionedModelThroughputRequest());
    // TODO: Handle 'response' of type CreateProvisionedModelThroughputResponse
}
catch (ApiException<CreateProvisionedModelThroughputError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProvisionedModelThroughputRequest](src/AmazonBedrock/Requests/ProvisionedModelThroughput/CreateProvisionedModelThroughputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProvisionedModelThroughputResponse](src/AmazonBedrock/Models/CreateProvisionedModelThroughputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateProvisionedModelThroughputError](src/AmazonBedrock/Errors/CreateProvisionedModelThroughputError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteProvisionedModelThroughput(DeleteProvisionedModelThroughputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Provisioned Throughput. You can't delete a Provisioned Throughput before the commitment term is over. For more information, see Provisioned Throughput in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisionedModelThroughput.DeleteProvisionedModelThroughput(
        new DeleteProvisionedModelThroughputRequest { ProvisionedModelId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteProvisionedModelThroughputError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProvisionedModelThroughputRequest](src/AmazonBedrock/Requests/ProvisionedModelThroughput/DeleteProvisionedModelThroughputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteProvisionedModelThroughputError](src/AmazonBedrock/Errors/DeleteProvisionedModelThroughputError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProvisionedModelThroughputResponse&gt; GetProvisionedModelThroughput(GetProvisionedModelThroughputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details for a Provisioned Throughput. For more information, see Provisioned Throughput in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisionedModelThroughput.GetProvisionedModelThroughput(
        new GetProvisionedModelThroughputRequest { ProvisionedModelId = "some example string" });
    // TODO: Handle 'response' of type GetProvisionedModelThroughputResponse
}
catch (ApiException<GetProvisionedModelThroughputError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProvisionedModelThroughputRequest](src/AmazonBedrock/Requests/ProvisionedModelThroughput/GetProvisionedModelThroughputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProvisionedModelThroughputResponse](src/AmazonBedrock/Models/GetProvisionedModelThroughputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetProvisionedModelThroughputError](src/AmazonBedrock/Errors/GetProvisionedModelThroughputError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProvisionedModelThroughputsResponse&gt; ListProvisionedModelThroughputs(ListProvisionedModelThroughputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Provisioned Throughputs in the account. For more information, see Provisioned Throughput in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisionedModelThroughput.ListProvisionedModelThroughputs(
        new ListProvisionedModelThroughputsRequest());
    // TODO: Handle 'response' of type ListProvisionedModelThroughputsResponse
}
catch (ApiException<ListProvisionedModelThroughputsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProvisionedModelThroughputsRequest](src/AmazonBedrock/Requests/ProvisionedModelThroughput/ListProvisionedModelThroughputsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProvisionedModelThroughputsResponse](src/AmazonBedrock/Models/ListProvisionedModelThroughputsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListProvisionedModelThroughputsError](src/AmazonBedrock/Errors/ListProvisionedModelThroughputsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateProvisionedModelThroughput(UpdateProvisionedModelThroughputRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the name or associated model for a Provisioned Throughput. For more information, see Provisioned Throughput in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisionedModelThroughput.UpdateProvisionedModelThroughput(
        new UpdateProvisionedModelThroughputRequest { ProvisionedModelId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateProvisionedModelThroughputError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProvisionedModelThroughputRequest](src/AmazonBedrock/Requests/ProvisionedModelThroughput/UpdateProvisionedModelThroughputRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateProvisionedModelThroughputError](src/AmazonBedrock/Errors/UpdateProvisionedModelThroughputError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ProvisionedThroughput

> Source: [ProvisionedThroughput](src/AmazonBedrock/Api/ProvisionedThroughput.cs)

<details>
<summary><code>Task&lt;CreateProvisionedModelThroughputResponse&gt; CreateProvisionedModelThroughput2(CreateProvisionedModelThroughput2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates dedicated throughput for a base or custom model with the model units and for the duration that you specify. For pricing details, see Amazon Bedrock Pricing. For more information, see Provisioned Throughput in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisionedThroughput.CreateProvisionedModelThroughput2(
        new CreateProvisionedModelThroughput2Request());
    // TODO: Handle 'response' of type CreateProvisionedModelThroughputResponse
}
catch (ApiException<CreateProvisionedModelThroughput2Error> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProvisionedModelThroughput2Request](src/AmazonBedrock/Requests/ProvisionedThroughput/CreateProvisionedModelThroughput2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProvisionedModelThroughputResponse](src/AmazonBedrock/Models/CreateProvisionedModelThroughputResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateProvisionedModelThroughput2Error](src/AmazonBedrock/Errors/CreateProvisionedModelThroughput2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProvisionedModelThroughputsResponse&gt; ListProvisionedModelThroughputs2(ListProvisionedModelThroughputs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Provisioned Throughputs in the account. For more information, see Provisioned Throughput in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProvisionedThroughput.ListProvisionedModelThroughputs2(
        new ListProvisionedModelThroughputs2Request());
    // TODO: Handle 'response' of type ListProvisionedModelThroughputsResponse
}
catch (ApiException<ListProvisionedModelThroughputs2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProvisionedModelThroughputs2Request](src/AmazonBedrock/Requests/ProvisionedThroughput/ListProvisionedModelThroughputs2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProvisionedModelThroughputsResponse](src/AmazonBedrock/Models/ListProvisionedModelThroughputsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListProvisionedModelThroughputs2Error](src/AmazonBedrock/Errors/ListProvisionedModelThroughputs2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RateLimits

> Source: [RateLimits](src/AmazonBedrock/Api/RateLimits.cs)

<details>
<summary><code>Task&lt;BatchPutGatewayRateLimitsResponse&gt; BatchPutGatewayRateLimits(BatchPutGatewayRateLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Atomically creates or updates multiple rate limits for a gateway. The operation updates existing limits with matching keys and creates new limits for new keys. If the operation fails, the service applies no changes. Retry the request after resolving the issue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RateLimits.BatchPutGatewayRateLimits(new BatchPutGatewayRateLimitsRequest
    {
        GatewayIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type BatchPutGatewayRateLimitsResponse
}
catch (ApiException<BatchPutGatewayRateLimitsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchPutGatewayRateLimitsRequest](src/AmazonBedrock/Requests/RateLimits/BatchPutGatewayRateLimitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchPutGatewayRateLimitsResponse](src/AmazonBedrock/Models/BatchPutGatewayRateLimitsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[BatchPutGatewayRateLimitsError](src/AmazonBedrock/Errors/BatchPutGatewayRateLimitsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateGatewayRateLimitResponse&gt; CreateGatewayRateLimit(CreateGatewayRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a rate limit for a gateway. Rate limits define throttling rules for each dimension that control request rates, token consumption rates, and concurrent connections through the gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RateLimits.CreateGatewayRateLimit(new CreateGatewayRateLimitRequest
    {
        GatewayIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateGatewayRateLimitResponse
}
catch (ApiException<CreateGatewayRateLimitError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGatewayRateLimitRequest](src/AmazonBedrock/Requests/RateLimits/CreateGatewayRateLimitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGatewayRateLimitResponse](src/AmazonBedrock/Models/CreateGatewayRateLimitResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateGatewayRateLimitError](src/AmazonBedrock/Errors/CreateGatewayRateLimitError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteGatewayRateLimitResponse&gt; DeleteGatewayRateLimit(DeleteGatewayRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a gateway rate limit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RateLimits.DeleteGatewayRateLimit(new DeleteGatewayRateLimitRequest
    {
        GatewayIdentifier = "some example string",
        RateLimitId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteGatewayRateLimitResponse
}
catch (ApiException<DeleteGatewayRateLimitError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGatewayRateLimitRequest](src/AmazonBedrock/Requests/RateLimits/DeleteGatewayRateLimitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteGatewayRateLimitResponse](src/AmazonBedrock/Models/DeleteGatewayRateLimitResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteGatewayRateLimitError](src/AmazonBedrock/Errors/DeleteGatewayRateLimitError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGatewayRateLimitResponse&gt; GetGatewayRateLimit(GetGatewayRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a gateway rate limit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RateLimits.GetGatewayRateLimit(new GetGatewayRateLimitRequest
    {
        GatewayIdentifier = "some example string",
        RateLimitId = "some example string",
    });
    // TODO: Handle 'response' of type GetGatewayRateLimitResponse
}
catch (ApiException<GetGatewayRateLimitError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGatewayRateLimitRequest](src/AmazonBedrock/Requests/RateLimits/GetGatewayRateLimitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGatewayRateLimitResponse](src/AmazonBedrock/Models/GetGatewayRateLimitResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetGatewayRateLimitError](src/AmazonBedrock/Errors/GetGatewayRateLimitError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGatewayRateLimitsResponse&gt; ListGatewayRateLimits(ListGatewayRateLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all rate limits for a gateway. Results are paginated. Use the nextToken parameter to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RateLimits.ListGatewayRateLimits(new ListGatewayRateLimitsRequest
    {
        GatewayIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListGatewayRateLimitsResponse
}
catch (ApiException<ListGatewayRateLimitsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGatewayRateLimitsRequest](src/AmazonBedrock/Requests/RateLimits/ListGatewayRateLimitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGatewayRateLimitsResponse](src/AmazonBedrock/Models/ListGatewayRateLimitsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListGatewayRateLimitsError](src/AmazonBedrock/Errors/ListGatewayRateLimitsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGatewayRateLimitResponse&gt; UpdateGatewayRateLimit(UpdateGatewayRateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the entries of a gateway rate limit. The dimension keys are immutable after creation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RateLimits.UpdateGatewayRateLimit(new UpdateGatewayRateLimitRequest
    {
        GatewayIdentifier = "some example string",
        RateLimitId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateGatewayRateLimitResponse
}
catch (ApiException<UpdateGatewayRateLimitError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGatewayRateLimitRequest](src/AmazonBedrock/Requests/RateLimits/UpdateGatewayRateLimitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGatewayRateLimitResponse](src/AmazonBedrock/Models/UpdateGatewayRateLimitResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateGatewayRateLimitError](src/AmazonBedrock/Errors/UpdateGatewayRateLimitError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Recommendations

> Source: [Recommendations](src/AmazonBedrock/Api/Recommendations.cs)

<details>
<summary><code>Task&lt;DeleteRecommendationResponse&gt; DeleteRecommendation(DeleteRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a recommendation and its associated results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recommendations.DeleteRecommendation(new DeleteRecommendationRequest
    {
        RecommendationId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteRecommendationResponse
}
catch (ApiException<DeleteRecommendationError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRecommendationRequest](src/AmazonBedrock/Requests/Recommendations/DeleteRecommendationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteRecommendationResponse](src/AmazonBedrock/Models/DeleteRecommendationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteRecommendationError](src/AmazonBedrock/Errors/DeleteRecommendationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRecommendationResponse&gt; GetRecommendation(GetRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a recommendation, including its configuration, status, and results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recommendations.GetRecommendation(new GetRecommendationRequest
    {
        RecommendationId = "some example string",
    });
    // TODO: Handle 'response' of type GetRecommendationResponse
}
catch (ApiException<GetRecommendationError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecommendationRequest](src/AmazonBedrock/Requests/Recommendations/GetRecommendationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRecommendationResponse](src/AmazonBedrock/Models/GetRecommendationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetRecommendationError](src/AmazonBedrock/Errors/GetRecommendationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRecommendationsResponse&gt; ListRecommendations(ListRecommendationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all recommendations in the account, with optional filtering by status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recommendations.ListRecommendations(new ListRecommendationsRequest());
    // TODO: Handle 'response' of type ListRecommendationsResponse
}
catch (ApiException<ListRecommendationsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRecommendationsRequest](src/AmazonBedrock/Requests/Recommendations/ListRecommendationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRecommendationsResponse](src/AmazonBedrock/Models/ListRecommendationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListRecommendationsError](src/AmazonBedrock/Errors/ListRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartRecommendationResponse&gt; StartRecommendation(StartRecommendationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a recommendation job that analyzes agent traces and generates optimization suggestions for system prompts or tool descriptions to improve agent performance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recommendations.StartRecommendation(new StartRecommendationRequest());
    // TODO: Handle 'response' of type StartRecommendationResponse
}
catch (ApiException<StartRecommendationError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartRecommendationRequest](src/AmazonBedrock/Requests/Recommendations/StartRecommendationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartRecommendationResponse](src/AmazonBedrock/Models/StartRecommendationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StartRecommendationError](src/AmazonBedrock/Errors/StartRecommendationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Records

> Source: [Records](src/AmazonBedrock/Api/Records.cs)

<details>
<summary><code>Task&lt;CreateRegistryRecordResponse&gt; CreateRegistryRecord(CreateRegistryRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new registry record within the specified registry. A registry record represents an individual AI resource's metadata in the registry. This could be an MCP server (and associated tools), A2A agent, agent skill, or a custom resource with a custom schema. The record is processed asynchronously and returns HTTP 202 Accepted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.CreateRegistryRecord(new CreateRegistryRecordRequest
    {
        RegistryId = "some example string",
    });
    // TODO: Handle 'response' of type CreateRegistryRecordResponse
}
catch (ApiException<CreateRegistryRecordError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRegistryRecordRequest](src/AmazonBedrock/Requests/Records/CreateRegistryRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRegistryRecordResponse](src/AmazonBedrock/Models/CreateRegistryRecordResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateRegistryRecordError](src/AmazonBedrock/Errors/CreateRegistryRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteRegistryRecord(DeleteRegistryRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a registry record. The record's status transitions to DELETING and the record is removed asynchronously.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.DeleteRegistryRecord(new DeleteRegistryRecordRequest
    {
        RegistryId = "some example string",
        RecordId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteRegistryRecordError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRegistryRecordRequest](src/AmazonBedrock/Requests/Records/DeleteRegistryRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteRegistryRecordError](src/AmazonBedrock/Errors/DeleteRegistryRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRegistryRecordResponse&gt; GetRegistryRecord(GetRegistryRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific registry record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.GetRegistryRecord(new GetRegistryRecordRequest
    {
        RegistryId = "some example string",
        RecordId = "some example string",
    });
    // TODO: Handle 'response' of type GetRegistryRecordResponse
}
catch (ApiException<GetRegistryRecordError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRegistryRecordRequest](src/AmazonBedrock/Requests/Records/GetRegistryRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRegistryRecordResponse](src/AmazonBedrock/Models/GetRegistryRecordResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetRegistryRecordError](src/AmazonBedrock/Errors/GetRegistryRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRegistryRecordsResponse&gt; ListRegistryRecords(ListRegistryRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists registry records within a registry. You can optionally filter results using the name, status, and descriptorType parameters. When multiple filters are specified, they are combined using AND logic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.ListRegistryRecords(new ListRegistryRecordsRequest
    {
        RegistryId = "some example string",
    });
    // TODO: Handle 'response' of type ListRegistryRecordsResponse
}
catch (ApiException<ListRegistryRecordsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRegistryRecordsRequest](src/AmazonBedrock/Requests/Records/ListRegistryRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRegistryRecordsResponse](src/AmazonBedrock/Models/ListRegistryRecordsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListRegistryRecordsError](src/AmazonBedrock/Errors/ListRegistryRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRegistryRecordResponse&gt; UpdateRegistryRecord(UpdateRegistryRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing registry record. This operation uses PATCH semantics, so you only need to specify the fields you want to change. The update is processed asynchronously and returns HTTP 202 Accepted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Records.UpdateRegistryRecord(new UpdateRegistryRecordRequest
    {
        RegistryId = "some example string",
        RecordId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateRegistryRecordResponse
}
catch (ApiException<UpdateRegistryRecordError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRegistryRecordRequest](src/AmazonBedrock/Requests/Records/UpdateRegistryRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRegistryRecordResponse](src/AmazonBedrock/Models/UpdateRegistryRecordResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateRegistryRecordError](src/AmazonBedrock/Errors/UpdateRegistryRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Registries

> Source: [Registries](src/AmazonBedrock/Api/Registries.cs)

<details>
<summary><code>Task&lt;CreateRegistryResponse&gt; CreateRegistry(CreateRegistryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new registry in your Amazon Web Services account. A registry serves as a centralized catalog for organizing and managing registry records, including MCP servers, A2A agents, agent skills, and custom resource types. If you specify CUSTOM_JWT as the authorizerType, you must provide an authorizerConfiguration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Registries.CreateRegistry(new CreateRegistryRequest());
    // TODO: Handle 'response' of type CreateRegistryResponse
}
catch (ApiException<CreateRegistryError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRegistryRequest](src/AmazonBedrock/Requests/Registries/CreateRegistryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRegistryResponse](src/AmazonBedrock/Models/CreateRegistryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateRegistryError](src/AmazonBedrock/Errors/CreateRegistryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteRegistryResponse&gt; DeleteRegistry(DeleteRegistryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a registry. The registry must contain zero records before it can be deleted. This operation initiates the deletion process asynchronously.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Registries.DeleteRegistry(new DeleteRegistryRequest
    {
        RegistryId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteRegistryResponse
}
catch (ApiException<DeleteRegistryError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRegistryRequest](src/AmazonBedrock/Requests/Registries/DeleteRegistryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteRegistryResponse](src/AmazonBedrock/Models/DeleteRegistryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteRegistryError](src/AmazonBedrock/Errors/DeleteRegistryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRegistryResponse&gt; GetRegistry(GetRegistryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific registry.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Registries.GetRegistry(new GetRegistryRequest { RegistryId = "some example string" });
    // TODO: Handle 'response' of type GetRegistryResponse
}
catch (ApiException<GetRegistryError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRegistryRequest](src/AmazonBedrock/Requests/Registries/GetRegistryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRegistryResponse](src/AmazonBedrock/Models/GetRegistryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetRegistryError](src/AmazonBedrock/Errors/GetRegistryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRegistriesResponse&gt; ListRegistries(ListRegistriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all registries in the account. You can optionally filter results by status using the status parameter, or by authorizer type using the authorizerType parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Registries.ListRegistries(new ListRegistriesRequest());
    // TODO: Handle 'response' of type ListRegistriesResponse
}
catch (ApiException<ListRegistriesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRegistriesRequest](src/AmazonBedrock/Requests/Registries/ListRegistriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRegistriesResponse](src/AmazonBedrock/Models/ListRegistriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListRegistriesError](src/AmazonBedrock/Errors/ListRegistriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRegistryResponse&gt; UpdateRegistry(UpdateRegistryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing registry. This operation uses PATCH semantics, so you only need to specify the fields you want to change.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Registries.UpdateRegistry(new UpdateRegistryRequest
    {
        RegistryId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateRegistryResponse
}
catch (ApiException<UpdateRegistryError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRegistryRequest](src/AmazonBedrock/Requests/Registries/UpdateRegistryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRegistryResponse](src/AmazonBedrock/Models/UpdateRegistryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateRegistryError](src/AmazonBedrock/Errors/UpdateRegistryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResourcePolicy

> Source: [ResourcePolicy](src/AmazonBedrock/Api/ResourcePolicy.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteResourcePolicy(DeleteResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a previously created Bedrock resource policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourcePolicy.DeleteResourcePolicy(new DeleteResourcePolicyRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteResourcePolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcePolicyRequest](src/AmazonBedrock/Requests/ResourcePolicy/DeleteResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteResourcePolicyError](src/AmazonBedrock/Errors/DeleteResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BedrockAgentDeleteResourcePolicyResponse&gt; DeleteResourcePolicyAmazonBedrockResourcePolicyApi(DeleteResourcePolicyAmazonBedrockResourcePolicyApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the resource policy associated with a knowledge base. After deletion, other AWS accounts can no longer access the knowledge base using cross-account permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourcePolicy.DeleteResourcePolicyAmazonBedrockResourcePolicyApi(
        new DeleteResourcePolicyAmazonBedrockResourcePolicyApiRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type BedrockAgentDeleteResourcePolicyResponse
}
catch (ApiException<DeleteResourcePolicyAmazonBedrockResourcePolicyApiError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcePolicyAmazonBedrockResourcePolicyApiRequest](src/AmazonBedrock/Requests/ResourcePolicy/DeleteResourcePolicyAmazonBedrockResourcePolicyApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BedrockAgentDeleteResourcePolicyResponse](src/AmazonBedrock/Models/BedrockAgentDeleteResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteResourcePolicyAmazonBedrockResourcePolicyApiError](src/AmazonBedrock/Errors/DeleteResourcePolicyAmazonBedrockResourcePolicyApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourcePolicyResponse&gt; GetResourcePolicy(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the resource policy document for a Bedrock resource

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourcePolicy.GetResourcePolicy(new GetResourcePolicyRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type GetResourcePolicyResponse
}
catch (ApiException<GetResourcePolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcePolicyRequest](src/AmazonBedrock/Requests/ResourcePolicy/GetResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourcePolicyResponse](src/AmazonBedrock/Models/GetResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetResourcePolicyError](src/AmazonBedrock/Errors/GetResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BedrockAgentGetResourcePolicyResponse&gt; GetResourcePolicy1(GetResourcePolicy1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the resource policy associated with a knowledge base.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourcePolicy.GetResourcePolicy1(new GetResourcePolicy1Request
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type BedrockAgentGetResourcePolicyResponse
}
catch (ApiException<GetResourcePolicy1Error> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcePolicy1Request](src/AmazonBedrock/Requests/ResourcePolicy/GetResourcePolicy1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BedrockAgentGetResourcePolicyResponse](src/AmazonBedrock/Models/BedrockAgentGetResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetResourcePolicy1Error](src/AmazonBedrock/Errors/GetResourcePolicy1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutResourcePolicyResponse&gt; PutResourcePolicy(PutResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a resource policy for a Bedrock resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourcePolicy.PutResourcePolicy(new PutResourcePolicyRequest());
    // TODO: Handle 'response' of type PutResourcePolicyResponse
}
catch (ApiException<PutResourcePolicyError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourcePolicyRequest](src/AmazonBedrock/Requests/ResourcePolicy/PutResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutResourcePolicyResponse](src/AmazonBedrock/Models/PutResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[PutResourcePolicyError](src/AmazonBedrock/Errors/PutResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BedrockAgentPutResourcePolicyResponse&gt; PutResourcePolicyAmazonBedrockResourcePolicyApi(PutResourcePolicyAmazonBedrockResourcePolicyApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a resource policy with a knowledge base. A resource policy allows other AWS accounts to access the knowledge base. For more information, see Cross-account access for knowledge bases.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourcePolicy.PutResourcePolicyAmazonBedrockResourcePolicyApi(
        new PutResourcePolicyAmazonBedrockResourcePolicyApiRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type BedrockAgentPutResourcePolicyResponse
}
catch (ApiException<PutResourcePolicyAmazonBedrockResourcePolicyApiError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourcePolicyAmazonBedrockResourcePolicyApiRequest](src/AmazonBedrock/Requests/ResourcePolicy/PutResourcePolicyAmazonBedrockResourcePolicyApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BedrockAgentPutResourcePolicyResponse](src/AmazonBedrock/Models/BedrockAgentPutResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[PutResourcePolicyAmazonBedrockResourcePolicyApiError](src/AmazonBedrock/Errors/PutResourcePolicyAmazonBedrockResourcePolicyApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Retrievalinstructions

> Source: [Retrievalinstructions](src/AmazonBedrock/Api/Retrievalinstructions.cs)

<details>
<summary><code>Task&lt;CreateRetrievalInstructionResponse&gt; CreateRetrievalInstruction(CreateRetrievalInstructionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new retrieval instruction. The retrieval instruction is usable once its status becomes ACTIVE. Use GetRetrievalInstruction to check whether it is ready.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Retrievalinstructions.CreateRetrievalInstruction(
        new CreateRetrievalInstructionRequest());
    // TODO: Handle 'response' of type CreateRetrievalInstructionResponse
}
catch (ApiException<CreateRetrievalInstructionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRetrievalInstructionRequest](src/AmazonBedrock/Requests/Retrievalinstructions/CreateRetrievalInstructionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRetrievalInstructionResponse](src/AmazonBedrock/Models/CreateRetrievalInstructionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateRetrievalInstructionError](src/AmazonBedrock/Errors/CreateRetrievalInstructionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteRetrievalInstructionResponse&gt; DeleteRetrievalInstruction(DeleteRetrievalInstructionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a retrieval instruction or a single version of it. Omit retrievalInstructionVersion to delete the retrieval instruction itself; the service rejects that request with ConflictException while the retrieval instruction has versions or while lastTransitionStatus is CREATING or UPDATING. Specify retrievalInstructionVersion to delete only that version; the retrieval instruction and its other versions are unaffected.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Retrievalinstructions.DeleteRetrievalInstruction(new DeleteRetrievalInstructionRequest
    {
        RetrievalInstructionId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteRetrievalInstructionResponse
}
catch (ApiException<DeleteRetrievalInstructionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRetrievalInstructionRequest](src/AmazonBedrock/Requests/Retrievalinstructions/DeleteRetrievalInstructionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteRetrievalInstructionResponse](src/AmazonBedrock/Models/DeleteRetrievalInstructionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteRetrievalInstructionError](src/AmazonBedrock/Errors/DeleteRetrievalInstructionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRetrievalInstructionResponse&gt; GetRetrievalInstruction(GetRetrievalInstructionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a retrieval instruction. Also used to poll the terminal reporting of an asynchronous create or update.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Retrievalinstructions.GetRetrievalInstruction(new GetRetrievalInstructionRequest
    {
        RetrievalInstructionId = "some example string",
    });
    // TODO: Handle 'response' of type GetRetrievalInstructionResponse
}
catch (ApiException<GetRetrievalInstructionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRetrievalInstructionRequest](src/AmazonBedrock/Requests/Retrievalinstructions/GetRetrievalInstructionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRetrievalInstructionResponse](src/AmazonBedrock/Models/GetRetrievalInstructionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetRetrievalInstructionError](src/AmazonBedrock/Errors/GetRetrievalInstructionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRetrievalInstructionsResponse&gt; ListRetrievalInstructions(ListRetrievalInstructionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the retrieval instructions in the caller's account. Results are paginated. Use the nextToken parameter to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Retrievalinstructions.ListRetrievalInstructions(new ListRetrievalInstructionsRequest());
    // TODO: Handle 'response' of type ListRetrievalInstructionsResponse
}
catch (ApiException<ListRetrievalInstructionsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRetrievalInstructionsRequest](src/AmazonBedrock/Requests/Retrievalinstructions/ListRetrievalInstructionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRetrievalInstructionsResponse](src/AmazonBedrock/Models/ListRetrievalInstructionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListRetrievalInstructionsError](src/AmazonBedrock/Errors/ListRetrievalInstructionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRetrievalInstructionResponse&gt; UpdateRetrievalInstruction(UpdateRetrievalInstructionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the content of a retrieval instruction. The update is processed asynchronously; the stored content is a candidate until content review passes, and the served content does not change while the update is in flight. The service rejects the request with ConflictException while lastTransitionStatus is CREATING or UPDATING.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Retrievalinstructions.UpdateRetrievalInstruction(new UpdateRetrievalInstructionRequest
    {
        RetrievalInstructionId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateRetrievalInstructionResponse
}
catch (ApiException<UpdateRetrievalInstructionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRetrievalInstructionRequest](src/AmazonBedrock/Requests/Retrievalinstructions/UpdateRetrievalInstructionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRetrievalInstructionResponse](src/AmazonBedrock/Models/UpdateRetrievalInstructionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateRetrievalInstructionError](src/AmazonBedrock/Errors/UpdateRetrievalInstructionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Rules

> Source: [Rules](src/AmazonBedrock/Api/Rules.cs)

<details>
<summary><code>Task&lt;CreateGatewayRuleResponse&gt; CreateGatewayRule(CreateGatewayRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a rule for a gateway. Rules define conditions and actions that control how requests are routed and processed through the gateway, including principal-based access control and path-based routing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.CreateGatewayRule(new CreateGatewayRuleRequest
    {
        GatewayIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateGatewayRuleResponse
}
catch (ApiException<CreateGatewayRuleError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGatewayRuleRequest](src/AmazonBedrock/Requests/Rules/CreateGatewayRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGatewayRuleResponse](src/AmazonBedrock/Models/CreateGatewayRuleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateGatewayRuleError](src/AmazonBedrock/Errors/CreateGatewayRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteGatewayRuleResponse&gt; DeleteGatewayRule(DeleteGatewayRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a gateway rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.DeleteGatewayRule(new DeleteGatewayRuleRequest
    {
        GatewayIdentifier = "some example string",
        RuleId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteGatewayRuleResponse
}
catch (ApiException<DeleteGatewayRuleError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGatewayRuleRequest](src/AmazonBedrock/Requests/Rules/DeleteGatewayRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteGatewayRuleResponse](src/AmazonBedrock/Models/DeleteGatewayRuleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteGatewayRuleError](src/AmazonBedrock/Errors/DeleteGatewayRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGatewayRuleResponse&gt; GetGatewayRule(GetGatewayRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific gateway rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.GetGatewayRule(new GetGatewayRuleRequest
    {
        GatewayIdentifier = "some example string",
        RuleId = "some example string",
    });
    // TODO: Handle 'response' of type GetGatewayRuleResponse
}
catch (ApiException<GetGatewayRuleError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGatewayRuleRequest](src/AmazonBedrock/Requests/Rules/GetGatewayRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGatewayRuleResponse](src/AmazonBedrock/Models/GetGatewayRuleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetGatewayRuleError](src/AmazonBedrock/Errors/GetGatewayRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGatewayRulesResponse&gt; ListGatewayRules(ListGatewayRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all rules for a gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.ListGatewayRules(new ListGatewayRulesRequest
    {
        GatewayIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListGatewayRulesResponse
}
catch (ApiException<ListGatewayRulesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGatewayRulesRequest](src/AmazonBedrock/Requests/Rules/ListGatewayRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGatewayRulesResponse](src/AmazonBedrock/Models/ListGatewayRulesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListGatewayRulesError](src/AmazonBedrock/Errors/ListGatewayRulesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGatewayRuleResponse&gt; UpdateGatewayRule(UpdateGatewayRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a gateway rule's priority, conditions, actions, or description.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rules.UpdateGatewayRule(new UpdateGatewayRuleRequest
    {
        GatewayIdentifier = "some example string",
        RuleId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateGatewayRuleResponse
}
catch (ApiException<UpdateGatewayRuleError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGatewayRuleRequest](src/AmazonBedrock/Requests/Rules/UpdateGatewayRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGatewayRuleResponse](src/AmazonBedrock/Models/UpdateGatewayRuleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateGatewayRuleError](src/AmazonBedrock/Errors/UpdateGatewayRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RuntimeEndpoints

> Source: [RuntimeEndpoints](src/AmazonBedrock/Api/RuntimeEndpoints.cs)

<details>
<summary><code>Task&lt;CreateAgentRuntimeEndpointResponse&gt; CreateAgentRuntimeEndpoint(CreateAgentRuntimeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an AgentCore Runtime endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RuntimeEndpoints.CreateAgentRuntimeEndpoint(new CreateAgentRuntimeEndpointRequest
    {
        AgentRuntimeId = "some example string",
    });
    // TODO: Handle 'response' of type CreateAgentRuntimeEndpointResponse
}
catch (ApiException<CreateAgentRuntimeEndpointError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAgentRuntimeEndpointRequest](src/AmazonBedrock/Requests/RuntimeEndpoints/CreateAgentRuntimeEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAgentRuntimeEndpointResponse](src/AmazonBedrock/Models/CreateAgentRuntimeEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateAgentRuntimeEndpointError](src/AmazonBedrock/Errors/CreateAgentRuntimeEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAgentRuntimeEndpointResponse&gt; DeleteAgentRuntimeEndpoint(DeleteAgentRuntimeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an AgentCore Runtime endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RuntimeEndpoints.DeleteAgentRuntimeEndpoint(new DeleteAgentRuntimeEndpointRequest
    {
        AgentRuntimeId = "some example string",
        EndpointName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAgentRuntimeEndpointResponse
}
catch (ApiException<DeleteAgentRuntimeEndpointError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAgentRuntimeEndpointRequest](src/AmazonBedrock/Requests/RuntimeEndpoints/DeleteAgentRuntimeEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAgentRuntimeEndpointResponse](src/AmazonBedrock/Models/DeleteAgentRuntimeEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteAgentRuntimeEndpointError](src/AmazonBedrock/Errors/DeleteAgentRuntimeEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAgentRuntimeEndpointResponse&gt; GetAgentRuntimeEndpoint(GetAgentRuntimeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an Amazon Secure AgentEndpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RuntimeEndpoints.GetAgentRuntimeEndpoint(new GetAgentRuntimeEndpointRequest
    {
        AgentRuntimeId = "some example string",
        EndpointName = "some example string",
    });
    // TODO: Handle 'response' of type GetAgentRuntimeEndpointResponse
}
catch (ApiException<GetAgentRuntimeEndpointError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentRuntimeEndpointRequest](src/AmazonBedrock/Requests/RuntimeEndpoints/GetAgentRuntimeEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentRuntimeEndpointResponse](src/AmazonBedrock/Models/GetAgentRuntimeEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAgentRuntimeEndpointError](src/AmazonBedrock/Errors/GetAgentRuntimeEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAgentRuntimeEndpointsResponse&gt; ListAgentRuntimeEndpoints(ListAgentRuntimeEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all endpoints for a specific Amazon Secure Agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RuntimeEndpoints.ListAgentRuntimeEndpoints(new ListAgentRuntimeEndpointsRequest
    {
        AgentRuntimeId = "some example string",
    });
    // TODO: Handle 'response' of type ListAgentRuntimeEndpointsResponse
}
catch (ApiException<ListAgentRuntimeEndpointsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAgentRuntimeEndpointsRequest](src/AmazonBedrock/Requests/RuntimeEndpoints/ListAgentRuntimeEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAgentRuntimeEndpointsResponse](src/AmazonBedrock/Models/ListAgentRuntimeEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAgentRuntimeEndpointsError](src/AmazonBedrock/Errors/ListAgentRuntimeEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAgentRuntimeEndpointResponse&gt; UpdateAgentRuntimeEndpoint(UpdateAgentRuntimeEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Amazon Bedrock AgentCore Runtime endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RuntimeEndpoints.UpdateAgentRuntimeEndpoint(new UpdateAgentRuntimeEndpointRequest
    {
        AgentRuntimeId = "some example string",
        EndpointName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAgentRuntimeEndpointResponse
}
catch (ApiException<UpdateAgentRuntimeEndpointError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAgentRuntimeEndpointRequest](src/AmazonBedrock/Requests/RuntimeEndpoints/UpdateAgentRuntimeEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAgentRuntimeEndpointResponse](src/AmazonBedrock/Models/UpdateAgentRuntimeEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateAgentRuntimeEndpointError](src/AmazonBedrock/Errors/UpdateAgentRuntimeEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Runtimes

> Source: [Runtimes](src/AmazonBedrock/Api/Runtimes.cs)

<details>
<summary><code>Task&lt;CreateAgentRuntimeResponse&gt; CreateAgentRuntime(CreateAgentRuntimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon Bedrock AgentCore Runtime.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runtimes.CreateAgentRuntime(new CreateAgentRuntimeRequest());
    // TODO: Handle 'response' of type CreateAgentRuntimeResponse
}
catch (ApiException<CreateAgentRuntimeError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAgentRuntimeRequest](src/AmazonBedrock/Requests/Runtimes/CreateAgentRuntimeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAgentRuntimeResponse](src/AmazonBedrock/Models/CreateAgentRuntimeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateAgentRuntimeError](src/AmazonBedrock/Errors/CreateAgentRuntimeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteAgentRuntimeResponse&gt; DeleteAgentRuntime(DeleteAgentRuntimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon Bedrock AgentCore Runtime, or a single version of an AgentCore Runtime when you provide the version qualifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runtimes.DeleteAgentRuntime(new DeleteAgentRuntimeRequest
    {
        AgentRuntimeId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteAgentRuntimeResponse
}
catch (ApiException<DeleteAgentRuntimeError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAgentRuntimeRequest](src/AmazonBedrock/Requests/Runtimes/DeleteAgentRuntimeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteAgentRuntimeResponse](src/AmazonBedrock/Models/DeleteAgentRuntimeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteAgentRuntimeError](src/AmazonBedrock/Errors/DeleteAgentRuntimeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAgentRuntimeResponse&gt; GetAgentRuntime(GetAgentRuntimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an Amazon Bedrock AgentCore Runtime.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runtimes.GetAgentRuntime(new GetAgentRuntimeRequest
    {
        AgentRuntimeId = "some example string",
    });
    // TODO: Handle 'response' of type GetAgentRuntimeResponse
}
catch (ApiException<GetAgentRuntimeError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAgentRuntimeRequest](src/AmazonBedrock/Requests/Runtimes/GetAgentRuntimeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAgentRuntimeResponse](src/AmazonBedrock/Models/GetAgentRuntimeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAgentRuntimeError](src/AmazonBedrock/Errors/GetAgentRuntimeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAgentRuntimesResponse&gt; ListAgentRuntimes(ListAgentRuntimesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all Amazon Secure Agents in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runtimes.ListAgentRuntimes(new ListAgentRuntimesRequest());
    // TODO: Handle 'response' of type ListAgentRuntimesResponse
}
catch (ApiException<ListAgentRuntimesError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAgentRuntimesRequest](src/AmazonBedrock/Requests/Runtimes/ListAgentRuntimesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAgentRuntimesResponse](src/AmazonBedrock/Models/ListAgentRuntimesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAgentRuntimesError](src/AmazonBedrock/Errors/ListAgentRuntimesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAgentRuntimeResponse&gt; UpdateAgentRuntime(UpdateAgentRuntimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Amazon Secure Agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Runtimes.UpdateAgentRuntime(new UpdateAgentRuntimeRequest
    {
        AgentRuntimeId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAgentRuntimeResponse
}
catch (ApiException<UpdateAgentRuntimeError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAgentRuntimeRequest](src/AmazonBedrock/Requests/Runtimes/UpdateAgentRuntimeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAgentRuntimeResponse](src/AmazonBedrock/Models/UpdateAgentRuntimeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateAgentRuntimeError](src/AmazonBedrock/Errors/UpdateAgentRuntimeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Sessions

> Source: [Sessions](src/AmazonBedrock/Api/Sessions.cs)

<details>
<summary><code>Task&lt;CreateSessionResponse&gt; CreateSession(CreateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a session to temporarily store conversations for generative AI (GenAI) applications built with open-source frameworks such as LangGraph and LlamaIndex. Sessions enable you to save the state of conversations at checkpoints, with the added security and infrastructure of Amazon Web Services. For more information, see Store and retrieve conversation history and context with Amazon Bedrock sessions. By default, Amazon Bedrock uses Amazon Web Services-managed keys for session encryption, including session metadata, or you can use your own KMS key. For more information, see Amazon Bedrock session encryption. You use a session to store state and conversation history for generative AI applications built with open-source frameworks. For Amazon Bedrock Agents, the service automatically manages conversation context and associates them with the agent-specific sessionId you specify in the InvokeAgent API operation. Related APIs: ListSessions GetSession EndSession DeleteSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.CreateSession(new CreateSessionRequest());
    // TODO: Handle 'response' of type CreateSessionResponse
}
catch (ApiException<CreateSessionError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSessionRequest](src/AmazonBedrock/Requests/Sessions/CreateSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSessionResponse](src/AmazonBedrock/Models/CreateSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateSessionError](src/AmazonBedrock/Errors/CreateSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteCapacityProviderSessionResponse&gt; DeleteCapacityProviderSession(DeleteCapacityProviderSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a session associated with a capacity provider in Amazon Bedrock AgentCore and makes the session unavailable for further use. To delete a capacity provider session, specify both the capacity provider identifier and the session ID. After you delete a session, you cannot restart it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.DeleteCapacityProviderSession(new DeleteCapacityProviderSessionRequest
    {
        CapacityProviderId = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteCapacityProviderSessionResponse
}
catch (ApiException<DeleteCapacityProviderSessionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCapacityProviderSessionRequest](src/AmazonBedrock/Requests/Sessions/DeleteCapacityProviderSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteCapacityProviderSessionResponse](src/AmazonBedrock/Models/DeleteCapacityProviderSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteCapacityProviderSessionError](src/AmazonBedrock/Errors/DeleteCapacityProviderSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSession(DeleteSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a session that you ended. You can't delete a session with an ACTIVE status. To delete an active session, you must first end it with the EndSession API operation. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.DeleteSession(new DeleteSessionRequest
    {
        SessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSessionRequest](src/AmazonBedrock/Requests/Sessions/DeleteSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteSessionError](src/AmazonBedrock/Errors/DeleteSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EndSessionResponse&gt; EndSession(EndSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Ends the session. After you end a session, you can still access its content but you can’t add to it. To delete the session and it's content, you use the DeleteSession API operation. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.EndSession(new EndSessionRequest
    {
        SessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type EndSessionResponse
}
catch (ApiException<EndSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EndSessionRequest](src/AmazonBedrock/Requests/Sessions/EndSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EndSessionResponse](src/AmazonBedrock/Models/EndSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[EndSessionError](src/AmazonBedrock/Errors/EndSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBrowserSessionResponse&gt; GetBrowserSession(GetBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific browser session in Amazon Bedrock AgentCore. This operation returns the session's configuration, current status, associated streams, and metadata. To get a browser session, you must specify both the browser identifier and the session ID. The response includes information about the session's viewport configuration, timeout settings, and stream endpoints. The following operations are related to GetBrowserSession: StartBrowserSession ListBrowserSessions StopBrowserSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.GetBrowserSession(new GetBrowserSessionRequest
    {
        BrowserIdentifier = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type GetBrowserSessionResponse
}
catch (ApiException<GetBrowserSessionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBrowserSessionRequest](src/AmazonBedrock/Requests/Sessions/GetBrowserSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBrowserSessionResponse](src/AmazonBedrock/Models/GetBrowserSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetBrowserSessionError](src/AmazonBedrock/Errors/GetBrowserSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCodeInterpreterSessionResponse&gt; GetCodeInterpreterSession(GetCodeInterpreterSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about a specific code interpreter session in Amazon Bedrock AgentCore. This operation returns the session's configuration, current status, and metadata. To get a code interpreter session, you must specify both the code interpreter identifier and the session ID. The response includes information about the session's timeout settings and current status. The following operations are related to GetCodeInterpreterSession: StartCodeInterpreterSession ListCodeInterpreterSessions StopCodeInterpreterSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.GetCodeInterpreterSession(new GetCodeInterpreterSessionRequest
    {
        CodeInterpreterIdentifier = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type GetCodeInterpreterSessionResponse
}
catch (ApiException<GetCodeInterpreterSessionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCodeInterpreterSessionRequest](src/AmazonBedrock/Requests/Sessions/GetCodeInterpreterSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCodeInterpreterSessionResponse](src/AmazonBedrock/Models/GetCodeInterpreterSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetCodeInterpreterSessionError](src/AmazonBedrock/Errors/GetCodeInterpreterSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSessionResponse&gt; GetSession(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a specific session. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.GetSession(new GetSessionRequest
    {
        SessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetSessionResponse
}
catch (ApiException<GetSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionRequest](src/AmazonBedrock/Requests/Sessions/GetSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSessionResponse](src/AmazonBedrock/Models/GetSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetSessionError](src/AmazonBedrock/Errors/GetSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvokeBrowserResponse&gt; InvokeBrowser(InvokeBrowserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invokes an operating system-level action on a browser session in Amazon Bedrock AgentCore. This operation provides direct OS-level control over browser sessions, enabling mouse actions, keyboard input, and screenshots that the WebSocket-based Chrome DevTools Protocol (CDP) cannot handle — such as interacting with print dialogs, context menus, and JavaScript alerts. You send a request with exactly one action in the BrowserAction union, and receive a corresponding result in the BrowserActionResult union. The following operations are related to InvokeBrowser: StartBrowserSession GetBrowserSession StopBrowserSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.InvokeBrowser(new InvokeBrowserRequest
    {
        BrowserIdentifier = "some example string",
        XAmznBrowserSessionId = "some example string",
    });
    // TODO: Handle 'response' of type InvokeBrowserResponse
}
catch (ApiException<InvokeBrowserError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InvokeBrowserRequest](src/AmazonBedrock/Requests/Sessions/InvokeBrowserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvokeBrowserResponse](src/AmazonBedrock/Models/InvokeBrowserResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[InvokeBrowserError](src/AmazonBedrock/Errors/InvokeBrowserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBrowserSessionsResponse&gt; ListBrowserSessions(ListBrowserSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of browser sessions in Amazon Bedrock AgentCore that match the specified criteria. This operation returns summary information about each session, including identifiers, status, and timestamps. You can filter the results by browser identifier and session status. The operation supports pagination to handle large result sets efficiently. We recommend using pagination to ensure that the operation returns quickly and successfully when retrieving large numbers of sessions. The following operations are related to ListBrowserSessions: StartBrowserSession GetBrowserSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.ListBrowserSessions(new ListBrowserSessionsRequest
    {
        BrowserIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListBrowserSessionsResponse
}
catch (ApiException<ListBrowserSessionsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBrowserSessionsRequest](src/AmazonBedrock/Requests/Sessions/ListBrowserSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBrowserSessionsResponse](src/AmazonBedrock/Models/ListBrowserSessionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListBrowserSessionsError](src/AmazonBedrock/Errors/ListBrowserSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListCodeInterpreterSessionsResponse&gt; ListCodeInterpreterSessions(ListCodeInterpreterSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of code interpreter sessions in Amazon Bedrock AgentCore that match the specified criteria. This operation returns summary information about each session, including identifiers, status, and timestamps. You can filter the results by code interpreter identifier and session status. The operation supports pagination to handle large result sets efficiently. We recommend using pagination to ensure that the operation returns quickly and successfully when retrieving large numbers of sessions. The following operations are related to ListCodeInterpreterSessions: StartCodeInterpreterSession GetCodeInterpreterSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.ListCodeInterpreterSessions(new ListCodeInterpreterSessionsRequest
    {
        CodeInterpreterIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListCodeInterpreterSessionsResponse
}
catch (ApiException<ListCodeInterpreterSessionsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCodeInterpreterSessionsRequest](src/AmazonBedrock/Requests/Sessions/ListCodeInterpreterSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListCodeInterpreterSessionsResponse](src/AmazonBedrock/Models/ListCodeInterpreterSessionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListCodeInterpreterSessionsError](src/AmazonBedrock/Errors/ListCodeInterpreterSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEventsOutput&gt; ListEvents(ListEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists events in an AgentCore Memory resource based on specified criteria. We recommend using pagination to ensure that the operation returns quickly and successfully. To use this operation, you must have the bedrock-agentcore:ListEvents permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.ListEvents(new ListEventsRequest
    {
        MemoryId = "some example string",
        SessionId = "some example string",
        ActorId = "some example string",
    });
    // TODO: Handle 'response' of type ListEventsOutput
}
catch (ApiException<ListEventsError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEventsRequest](src/AmazonBedrock/Requests/Sessions/ListEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEventsOutput](src/AmazonBedrock/Models/ListEventsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListEventsError](src/AmazonBedrock/Errors/ListEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSessionsResponse&gt; ListSessions(ListSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all sessions in your Amazon Web Services account. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.ListSessions(new ListSessionsRequest());
    // TODO: Handle 'response' of type ListSessionsResponse
}
catch (ApiException<ListSessionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSessionsRequest](src/AmazonBedrock/Requests/Sessions/ListSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSessionsResponse](src/AmazonBedrock/Models/ListSessionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListSessionsError](src/AmazonBedrock/Errors/ListSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSessionsOutput&gt; ListSessionsAmazonBedrockSessionsApi(ListSessionsAmazonBedrockSessionsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists sessions in an AgentCore Memory resource based on specified criteria. We recommend using pagination to ensure that the operation returns quickly and successfully. Empty sessions are automatically deleted after one day. To use this operation, you must have the bedrock-agentcore:ListSessions permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.ListSessionsAmazonBedrockSessionsApi(
        new ListSessionsAmazonBedrockSessionsApiRequest
        {
            MemoryId = "some example string",
            ActorId = "some example string",
        });
    // TODO: Handle 'response' of type ListSessionsOutput
}
catch (ApiException<ListSessionsAmazonBedrockSessionsApiError> ex)
{
    if (ex.Error.TryGetInvalidInputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidInputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSessionsAmazonBedrockSessionsApiRequest](src/AmazonBedrock/Requests/Sessions/ListSessionsAmazonBedrockSessionsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSessionsOutput](src/AmazonBedrock/Models/ListSessionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListSessionsAmazonBedrockSessionsApiError](src/AmazonBedrock/Errors/ListSessionsAmazonBedrockSessionsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartBrowserSessionResponse&gt; StartBrowserSession(StartBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and initializes a browser session in Amazon Bedrock AgentCore. The session enables agents to navigate and interact with web content, extract information from websites, and perform web-based tasks as part of their response generation. To create a session, you must specify a browser identifier and a name. You can also configure the viewport dimensions to control the visible area of web content. The session remains active until it times out or you explicitly stop it using the StopBrowserSession operation. The following operations are related to StartBrowserSession: GetBrowserSession UpdateBrowserStream SaveBrowserSessionProfile StopBrowserSession InvokeBrowser

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.StartBrowserSession(new StartBrowserSessionRequest
    {
        BrowserIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartBrowserSessionResponse
}
catch (ApiException<StartBrowserSessionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartBrowserSessionRequest](src/AmazonBedrock/Requests/Sessions/StartBrowserSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartBrowserSessionResponse](src/AmazonBedrock/Models/StartBrowserSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StartBrowserSessionError](src/AmazonBedrock/Errors/StartBrowserSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartCodeInterpreterSessionResponse&gt; StartCodeInterpreterSession(StartCodeInterpreterSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and initializes a code interpreter session in Amazon Bedrock AgentCore. The session enables agents to execute code as part of their response generation, supporting programming languages such as Python for data analysis, visualization, and computation tasks. To create a session, you must specify a code interpreter identifier and a name. The session remains active until it times out or you explicitly stop it using the StopCodeInterpreterSession operation. The following operations are related to StartCodeInterpreterSession: InvokeCodeInterpreter GetCodeInterpreterSession StopCodeInterpreterSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.StartCodeInterpreterSession(new StartCodeInterpreterSessionRequest
    {
        CodeInterpreterIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StartCodeInterpreterSessionResponse
}
catch (ApiException<StartCodeInterpreterSessionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartCodeInterpreterSessionRequest](src/AmazonBedrock/Requests/Sessions/StartCodeInterpreterSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartCodeInterpreterSessionResponse](src/AmazonBedrock/Models/StartCodeInterpreterSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StartCodeInterpreterSessionError](src/AmazonBedrock/Errors/StartCodeInterpreterSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopBrowserSessionResponse&gt; StopBrowserSession(StopBrowserSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Terminates an active browser session in Amazon Bedrock AgentCore. This operation stops the session, releases associated resources, and makes the session unavailable for further use. To stop a browser session, you must specify both the browser identifier and the session ID. Once stopped, a session cannot be restarted; you must create a new session using StartBrowserSession. The following operations are related to StopBrowserSession: StartBrowserSession GetBrowserSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.StopBrowserSession(new StopBrowserSessionRequest
    {
        BrowserIdentifier = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type StopBrowserSessionResponse
}
catch (ApiException<StopBrowserSessionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopBrowserSessionRequest](src/AmazonBedrock/Requests/Sessions/StopBrowserSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopBrowserSessionResponse](src/AmazonBedrock/Models/StopBrowserSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StopBrowserSessionError](src/AmazonBedrock/Errors/StopBrowserSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopCodeInterpreterSessionResponse&gt; StopCodeInterpreterSession(StopCodeInterpreterSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Terminates an active code interpreter session in Amazon Bedrock AgentCore. This operation stops the session, releases associated resources, and makes the session unavailable for further use. To stop a code interpreter session, you must specify both the code interpreter identifier and the session ID. Once stopped, a session cannot be restarted; you must create a new session using StartCodeInterpreterSession. The following operations are related to StopCodeInterpreterSession: StartCodeInterpreterSession GetCodeInterpreterSession

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.StopCodeInterpreterSession(new StopCodeInterpreterSessionRequest
    {
        CodeInterpreterIdentifier = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type StopCodeInterpreterSessionResponse
}
catch (ApiException<StopCodeInterpreterSessionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopCodeInterpreterSessionRequest](src/AmazonBedrock/Requests/Sessions/StopCodeInterpreterSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopCodeInterpreterSessionResponse](src/AmazonBedrock/Models/StopCodeInterpreterSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StopCodeInterpreterSessionError](src/AmazonBedrock/Errors/StopCodeInterpreterSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateBrowserStreamResponse&gt; UpdateBrowserStream(UpdateBrowserStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a browser stream. To use this operation, you must have permissions to perform the bedrock:UpdateBrowserStream action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.UpdateBrowserStream(new UpdateBrowserStreamRequest
    {
        BrowserIdentifier = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateBrowserStreamResponse
}
catch (ApiException<UpdateBrowserStreamError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBrowserStreamRequest](src/AmazonBedrock/Requests/Sessions/UpdateBrowserStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateBrowserStreamResponse](src/AmazonBedrock/Models/UpdateBrowserStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateBrowserStreamError](src/AmazonBedrock/Errors/UpdateBrowserStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSessionResponse&gt; UpdateSession(UpdateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the metadata or encryption settings of a session. For more information about sessions, see Store and retrieve conversation history and context with Amazon Bedrock sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.UpdateSession(new UpdateSessionRequest
    {
        SessionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type UpdateSessionResponse
}
catch (ApiException<UpdateSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSessionRequest](src/AmazonBedrock/Requests/Sessions/UpdateSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSessionResponse](src/AmazonBedrock/Models/UpdateSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateSessionError](src/AmazonBedrock/Errors/UpdateSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Stop

> Source: [Stop](src/AmazonBedrock/Api/Stop.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopAdvancedPromptOptimizationJob(StopAdvancedPromptOptimizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops an advanced prompt optimization job that is in progress.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stop.StopAdvancedPromptOptimizationJob(new StopAdvancedPromptOptimizationJobRequest
    {
        JobIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopAdvancedPromptOptimizationJobError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopAdvancedPromptOptimizationJobRequest](src/AmazonBedrock/Requests/Stop/StopAdvancedPromptOptimizationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StopAdvancedPromptOptimizationJobError](src/AmazonBedrock/Errors/StopAdvancedPromptOptimizationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopBatchEvaluationResponse&gt; StopBatchEvaluation(StopBatchEvaluationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a running batch evaluation. Sessions that have already been evaluated retain their results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stop.StopBatchEvaluation(new StopBatchEvaluationRequest
    {
        BatchEvaluationId = "some example string",
    });
    // TODO: Handle 'response' of type StopBatchEvaluationResponse
}
catch (ApiException<StopBatchEvaluationError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopBatchEvaluationRequest](src/AmazonBedrock/Requests/Stop/StopBatchEvaluationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopBatchEvaluationResponse](src/AmazonBedrock/Models/StopBatchEvaluationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StopBatchEvaluationError](src/AmazonBedrock/Errors/StopBatchEvaluationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopEvaluationJob(StopEvaluationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops an evaluation job that is current being created or running.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stop.StopEvaluationJob(new StopEvaluationJobRequest
    {
        JobIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopEvaluationJobError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopEvaluationJobRequest](src/AmazonBedrock/Requests/Stop/StopEvaluationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StopEvaluationJobError](src/AmazonBedrock/Errors/StopEvaluationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopFlowExecutionResponse&gt; StopFlowExecution(StopFlowExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops an Amazon Bedrock flow's execution. This operation prevents further processing of the flow and changes the execution status to Aborted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stop.StopFlowExecution(new StopFlowExecutionRequest
    {
        FlowIdentifier = "some example string",
        FlowAliasIdentifier = "some example string",
        ExecutionIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type StopFlowExecutionResponse
}
catch (ApiException<StopFlowExecutionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopFlowExecutionRequest](src/AmazonBedrock/Requests/Stop/StopFlowExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopFlowExecutionResponse](src/AmazonBedrock/Models/StopFlowExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StopFlowExecutionError](src/AmazonBedrock/Errors/StopFlowExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopIngestionJobResponse&gt; StopIngestionJob(StopIngestionJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a currently running data ingestion job. You can send a StartIngestionJob request again to ingest the rest of your data when you are ready.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stop.StopIngestionJob(new StopIngestionJobRequest
    {
        KnowledgeBaseId = "some example string",
        DataSourceId = "some example string",
        IngestionJobId = "some example string",
    });
    // TODO: Handle 'response' of type StopIngestionJobResponse
}
catch (ApiException<StopIngestionJobError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopIngestionJobRequest](src/AmazonBedrock/Requests/Stop/StopIngestionJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopIngestionJobResponse](src/AmazonBedrock/Models/StopIngestionJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StopIngestionJobError](src/AmazonBedrock/Errors/StopIngestionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopModelCustomizationJob(StopModelCustomizationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops an active model customization job. For more information, see Custom models in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stop.StopModelCustomizationJob(new StopModelCustomizationJobRequest
    {
        JobIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopModelCustomizationJobError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopModelCustomizationJobRequest](src/AmazonBedrock/Requests/Stop/StopModelCustomizationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StopModelCustomizationJobError](src/AmazonBedrock/Errors/StopModelCustomizationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopModelInvocationJob(StopModelInvocationJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a batch inference job. You're only charged for tokens that were already processed. For more information, see Stop a batch inference job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stop.StopModelInvocationJob(new StopModelInvocationJobRequest
    {
        JobIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopModelInvocationJobError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopModelInvocationJobRequest](src/AmazonBedrock/Requests/Stop/StopModelInvocationJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[StopModelInvocationJobError](src/AmazonBedrock/Errors/StopModelInvocationJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Targets

> Source: [Targets](src/AmazonBedrock/Api/Targets.cs)

<details>
<summary><code>Task&lt;CreateGatewayTargetResponse&gt; CreateGatewayTarget(CreateGatewayTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a target for a gateway. A target defines an endpoint that the gateway can connect to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Targets.CreateGatewayTarget(new CreateGatewayTargetRequest
    {
        GatewayIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateGatewayTargetResponse
}
catch (ApiException<CreateGatewayTargetError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGatewayTargetRequest](src/AmazonBedrock/Requests/Targets/CreateGatewayTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGatewayTargetResponse](src/AmazonBedrock/Models/CreateGatewayTargetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateGatewayTargetError](src/AmazonBedrock/Errors/CreateGatewayTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteGatewayTargetResponse&gt; DeleteGatewayTarget(DeleteGatewayTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a gateway target. You cannot delete a target that is in a pending authorization state (CREATE_PENDING_AUTH, UPDATE_PENDING_AUTH, or SYNCHRONIZE_PENDING_AUTH). Wait for the authorization to complete or fail before deleting the target.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Targets.DeleteGatewayTarget(new DeleteGatewayTargetRequest
    {
        GatewayIdentifier = "some example string",
        TargetId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteGatewayTargetResponse
}
catch (ApiException<DeleteGatewayTargetError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGatewayTargetRequest](src/AmazonBedrock/Requests/Targets/DeleteGatewayTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteGatewayTargetResponse](src/AmazonBedrock/Models/DeleteGatewayTargetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteGatewayTargetError](src/AmazonBedrock/Errors/DeleteGatewayTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGatewayTargetResponse&gt; GetGatewayTarget(GetGatewayTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific gateway target.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Targets.GetGatewayTarget(new GetGatewayTargetRequest
    {
        GatewayIdentifier = "some example string",
        TargetId = "some example string",
    });
    // TODO: Handle 'response' of type GetGatewayTargetResponse
}
catch (ApiException<GetGatewayTargetError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGatewayTargetRequest](src/AmazonBedrock/Requests/Targets/GetGatewayTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGatewayTargetResponse](src/AmazonBedrock/Models/GetGatewayTargetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetGatewayTargetError](src/AmazonBedrock/Errors/GetGatewayTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGatewayTargetsResponse&gt; ListGatewayTargets(ListGatewayTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all targets for a specific gateway.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Targets.ListGatewayTargets(new ListGatewayTargetsRequest
    {
        GatewayIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListGatewayTargetsResponse
}
catch (ApiException<ListGatewayTargetsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGatewayTargetsRequest](src/AmazonBedrock/Requests/Targets/ListGatewayTargetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGatewayTargetsResponse](src/AmazonBedrock/Models/ListGatewayTargetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListGatewayTargetsError](src/AmazonBedrock/Errors/ListGatewayTargetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateGatewayTargetResponse&gt; UpdateGatewayTarget(UpdateGatewayTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing gateway target. You cannot update a target that is in a pending authorization state (CREATE_PENDING_AUTH, UPDATE_PENDING_AUTH, or SYNCHRONIZE_PENDING_AUTH). Wait for the authorization to complete or fail before updating the target.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Targets.UpdateGatewayTarget(new UpdateGatewayTargetRequest
    {
        GatewayIdentifier = "some example string",
        TargetId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateGatewayTargetResponse
}
catch (ApiException<UpdateGatewayTargetError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGatewayTargetRequest](src/AmazonBedrock/Requests/Targets/UpdateGatewayTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateGatewayTargetResponse](src/AmazonBedrock/Models/UpdateGatewayTargetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateGatewayTargetError](src/AmazonBedrock/Errors/UpdateGatewayTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TestCases

> Source: [TestCases](src/AmazonBedrock/Api/TestCases.cs)

<details>
<summary><code>Task&lt;CreateAutomatedReasoningPolicyTestCaseResponse&gt; CreateAutomatedReasoningPolicyTestCase(CreateAutomatedReasoningPolicyTestCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a test for an Automated Reasoning policy. Tests validate that your policy works as expected by providing sample inputs and expected outcomes. Use tests to verify policy behavior before deploying to production.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TestCases.CreateAutomatedReasoningPolicyTestCase(
        new CreateAutomatedReasoningPolicyTestCaseRequest { PolicyArn = "some example string" });
    // TODO: Handle 'response' of type CreateAutomatedReasoningPolicyTestCaseResponse
}
catch (ApiException<CreateAutomatedReasoningPolicyTestCaseError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAutomatedReasoningPolicyTestCaseRequest](src/AmazonBedrock/Requests/TestCases/CreateAutomatedReasoningPolicyTestCaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAutomatedReasoningPolicyTestCaseResponse](src/AmazonBedrock/Models/CreateAutomatedReasoningPolicyTestCaseResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateAutomatedReasoningPolicyTestCaseError](src/AmazonBedrock/Errors/CreateAutomatedReasoningPolicyTestCaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAutomatedReasoningPolicyTestCase(DeleteAutomatedReasoningPolicyTestCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Automated Reasoning policy test. This operation is idempotent; if you delete a test more than once, each call succeeds.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TestCases.DeleteAutomatedReasoningPolicyTestCase(
        new DeleteAutomatedReasoningPolicyTestCaseRequest
        {
            PolicyArn = "some example string",
            TestCaseId = "some example string",
            UpdatedAt = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAutomatedReasoningPolicyTestCaseError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAutomatedReasoningPolicyTestCaseRequest](src/AmazonBedrock/Requests/TestCases/DeleteAutomatedReasoningPolicyTestCaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteAutomatedReasoningPolicyTestCaseError](src/AmazonBedrock/Errors/DeleteAutomatedReasoningPolicyTestCaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAutomatedReasoningPolicyTestCaseResponse&gt; GetAutomatedReasoningPolicyTestCase(GetAutomatedReasoningPolicyTestCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a specific Automated Reasoning policy test.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TestCases.GetAutomatedReasoningPolicyTestCase(
        new GetAutomatedReasoningPolicyTestCaseRequest
        {
            PolicyArn = "some example string",
            TestCaseId = "some example string",
        });
    // TODO: Handle 'response' of type GetAutomatedReasoningPolicyTestCaseResponse
}
catch (ApiException<GetAutomatedReasoningPolicyTestCaseError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAutomatedReasoningPolicyTestCaseRequest](src/AmazonBedrock/Requests/TestCases/GetAutomatedReasoningPolicyTestCaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAutomatedReasoningPolicyTestCaseResponse](src/AmazonBedrock/Models/GetAutomatedReasoningPolicyTestCaseResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetAutomatedReasoningPolicyTestCaseError](src/AmazonBedrock/Errors/GetAutomatedReasoningPolicyTestCaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAutomatedReasoningPolicyTestCasesResponse&gt; ListAutomatedReasoningPolicyTestCases(ListAutomatedReasoningPolicyTestCasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists tests for an Automated Reasoning policy. We recommend using pagination to ensure that the operation returns quickly and successfully.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TestCases.ListAutomatedReasoningPolicyTestCases(
        new ListAutomatedReasoningPolicyTestCasesRequest { PolicyArn = "some example string" });
    // TODO: Handle 'response' of type ListAutomatedReasoningPolicyTestCasesResponse
}
catch (ApiException<ListAutomatedReasoningPolicyTestCasesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAutomatedReasoningPolicyTestCasesRequest](src/AmazonBedrock/Requests/TestCases/ListAutomatedReasoningPolicyTestCasesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAutomatedReasoningPolicyTestCasesResponse](src/AmazonBedrock/Models/ListAutomatedReasoningPolicyTestCasesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAutomatedReasoningPolicyTestCasesError](src/AmazonBedrock/Errors/ListAutomatedReasoningPolicyTestCasesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAutomatedReasoningPolicyTestCaseResponse&gt; UpdateAutomatedReasoningPolicyTestCase(UpdateAutomatedReasoningPolicyTestCaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Automated Reasoning policy test. You can modify the content, query, expected result, and confidence threshold.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TestCases.UpdateAutomatedReasoningPolicyTestCase(
        new UpdateAutomatedReasoningPolicyTestCaseRequest
        {
            PolicyArn = "some example string",
            TestCaseId = "some example string",
        });
    // TODO: Handle 'response' of type UpdateAutomatedReasoningPolicyTestCaseResponse
}
catch (ApiException<UpdateAutomatedReasoningPolicyTestCaseError> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAutomatedReasoningPolicyTestCaseRequest](src/AmazonBedrock/Requests/TestCases/UpdateAutomatedReasoningPolicyTestCaseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAutomatedReasoningPolicyTestCaseResponse](src/AmazonBedrock/Models/UpdateAutomatedReasoningPolicyTestCaseResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[UpdateAutomatedReasoningPolicyTestCaseError](src/AmazonBedrock/Errors/UpdateAutomatedReasoningPolicyTestCaseError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Versions

> Source: [Versions](src/AmazonBedrock/Api/Versions.cs)

<details>
<summary><code>Task&lt;CreateAutomatedReasoningPolicyVersionResponse&gt; CreateAutomatedReasoningPolicyVersion2(CreateAutomatedReasoningPolicyVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version of an existing Automated Reasoning policy. This allows you to iterate on your policy rules while maintaining previous versions for rollback or comparison purposes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateAutomatedReasoningPolicyVersion2(
        new CreateAutomatedReasoningPolicyVersion2Request { PolicyArn = "some example string" });
    // TODO: Handle 'response' of type CreateAutomatedReasoningPolicyVersionResponse
}
catch (ApiException<CreateAutomatedReasoningPolicyVersion2Error> ex)
{
    if (ex.Error.TryGetConflictException(out var error))
    {
        // TODO: Handle 'error' of type ConflictException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAutomatedReasoningPolicyVersion2Request](src/AmazonBedrock/Requests/Versions/CreateAutomatedReasoningPolicyVersion2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAutomatedReasoningPolicyVersionResponse](src/AmazonBedrock/Models/CreateAutomatedReasoningPolicyVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateAutomatedReasoningPolicyVersion2Error](src/AmazonBedrock/Errors/CreateAutomatedReasoningPolicyVersion2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateBlueprintVersionResponse&gt; CreateBlueprintVersion(CreateBlueprintVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new version of an existing Amazon Bedrock Data Automation Blueprint

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateBlueprintVersion(new CreateBlueprintVersionRequest
    {
        BlueprintArn = "some example string",
    });
    // TODO: Handle 'response' of type CreateBlueprintVersionResponse
}
catch (ApiException<CreateBlueprintVersionError> ex)
{
    if (ex.Error.TryGetBedrockDataAutomationValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockDataAutomationValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBlueprintVersionRequest](src/AmazonBedrock/Requests/Versions/CreateBlueprintVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBlueprintVersionResponse](src/AmazonBedrock/Models/CreateBlueprintVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateBlueprintVersionError](src/AmazonBedrock/Errors/CreateBlueprintVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateDatasetVersionResponse&gt; CreateDatasetVersion(CreateDatasetVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Publishes the current DRAFT as a new numbered version. The DRAFT is preserved and remains editable after publishing. Returns immediately with status UPDATING. Poll GetDataset until status transitions to ACTIVE or UPDATE_FAILED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateDatasetVersion(new CreateDatasetVersionRequest
    {
        DatasetId = "some example string",
    });
    // TODO: Handle 'response' of type CreateDatasetVersionResponse
}
catch (ApiException<CreateDatasetVersionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDatasetVersionRequest](src/AmazonBedrock/Requests/Versions/CreateDatasetVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDatasetVersionResponse](src/AmazonBedrock/Models/CreateDatasetVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateDatasetVersionError](src/AmazonBedrock/Errors/CreateDatasetVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateFlowVersionResponse&gt; CreateFlowVersion(CreateFlowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a version of the flow that you can deploy. For more information, see Deploy a flow in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateFlowVersion(new CreateFlowVersionRequest
    {
        FlowIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateFlowVersionResponse
}
catch (ApiException<CreateFlowVersionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFlowVersionRequest](src/AmazonBedrock/Requests/Versions/CreateFlowVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFlowVersionResponse](src/AmazonBedrock/Models/CreateFlowVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateFlowVersionError](src/AmazonBedrock/Errors/CreateFlowVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePromptVersionResponse&gt; CreatePromptVersion(CreatePromptVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a static snapshot of your prompt that can be deployed to production. For more information, see Deploy prompts using Prompt management by creating versions in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreatePromptVersion(new CreatePromptVersionRequest
    {
        PromptIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreatePromptVersionResponse
}
catch (ApiException<CreatePromptVersionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePromptVersionRequest](src/AmazonBedrock/Requests/Versions/CreatePromptVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePromptVersionResponse](src/AmazonBedrock/Models/CreatePromptVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreatePromptVersionError](src/AmazonBedrock/Errors/CreatePromptVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateRetrievalInstructionVersionResponse&gt; CreateRetrievalInstructionVersion(CreateRetrievalInstructionVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an immutable numbered version from the retrieval instruction's current reviewed content. The service creates the version synchronously. The service numbers versions from 1 and assigns them in order, never reusing a number.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.CreateRetrievalInstructionVersion(new CreateRetrievalInstructionVersionRequest
    {
        RetrievalInstructionId = "some example string",
    });
    // TODO: Handle 'response' of type CreateRetrievalInstructionVersionResponse
}
catch (ApiException<CreateRetrievalInstructionVersionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRetrievalInstructionVersionRequest](src/AmazonBedrock/Requests/Versions/CreateRetrievalInstructionVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRetrievalInstructionVersionResponse](src/AmazonBedrock/Models/CreateRetrievalInstructionVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateRetrievalInstructionVersionError](src/AmazonBedrock/Errors/CreateRetrievalInstructionVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteFlowVersionResponse&gt; DeleteFlowVersion(DeleteFlowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a version of a flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.DeleteFlowVersion(new DeleteFlowVersionRequest
    {
        FlowIdentifier = "some example string",
        FlowVersion = "some example string",
    });
    // TODO: Handle 'response' of type DeleteFlowVersionResponse
}
catch (ApiException<DeleteFlowVersionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFlowVersionRequest](src/AmazonBedrock/Requests/Versions/DeleteFlowVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteFlowVersionResponse](src/AmazonBedrock/Models/DeleteFlowVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteFlowVersionError](src/AmazonBedrock/Errors/DeleteFlowVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetConfigurationBundleVersionResponse&gt; GetConfigurationBundleVersion(GetConfigurationBundleVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a specific version of a configuration bundle by its version identifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetConfigurationBundleVersion(new GetConfigurationBundleVersionRequest
    {
        BundleId = "some example string",
        VersionId = "some example string",
    });
    // TODO: Handle 'response' of type GetConfigurationBundleVersionResponse
}
catch (ApiException<GetConfigurationBundleVersionError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetConfigurationBundleVersionRequest](src/AmazonBedrock/Requests/Versions/GetConfigurationBundleVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetConfigurationBundleVersionResponse](src/AmazonBedrock/Models/GetConfigurationBundleVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetConfigurationBundleVersionError](src/AmazonBedrock/Errors/GetConfigurationBundleVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFlowVersionResponse&gt; GetFlowVersion(GetFlowVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a version of a flow. For more information, see Deploy a flow in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.GetFlowVersion(new GetFlowVersionRequest
    {
        FlowIdentifier = "some example string",
        FlowVersion = "some example string",
    });
    // TODO: Handle 'response' of type GetFlowVersionResponse
}
catch (ApiException<GetFlowVersionError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFlowVersionRequest](src/AmazonBedrock/Requests/Versions/GetFlowVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFlowVersionResponse](src/AmazonBedrock/Models/GetFlowVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetFlowVersionError](src/AmazonBedrock/Errors/GetFlowVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAgentRuntimeVersionsResponse&gt; ListAgentRuntimeVersions(ListAgentRuntimeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all versions of a specific Amazon Secure Agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListAgentRuntimeVersions(new ListAgentRuntimeVersionsRequest
    {
        AgentRuntimeId = "some example string",
    });
    // TODO: Handle 'response' of type ListAgentRuntimeVersionsResponse
}
catch (ApiException<ListAgentRuntimeVersionsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAgentRuntimeVersionsRequest](src/AmazonBedrock/Requests/Versions/ListAgentRuntimeVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAgentRuntimeVersionsResponse](src/AmazonBedrock/Models/ListAgentRuntimeVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListAgentRuntimeVersionsError](src/AmazonBedrock/Errors/ListAgentRuntimeVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConfigurationBundleVersionsResponse&gt; ListConfigurationBundleVersions(ListConfigurationBundleVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all versions of a configuration bundle, with optional filtering by branch name or creation source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListConfigurationBundleVersions(new ListConfigurationBundleVersionsRequest
    {
        BundleId = "some example string",
    });
    // TODO: Handle 'response' of type ListConfigurationBundleVersionsResponse
}
catch (ApiException<ListConfigurationBundleVersionsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConfigurationBundleVersionsRequest](src/AmazonBedrock/Requests/Versions/ListConfigurationBundleVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConfigurationBundleVersionsResponse](src/AmazonBedrock/Models/ListConfigurationBundleVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListConfigurationBundleVersionsError](src/AmazonBedrock/Errors/ListConfigurationBundleVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatasetVersionsResponse&gt; ListDatasetVersions(ListDatasetVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all published versions of a dataset, sorted by version number descending (newest first). Does not include the DRAFT working copy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListDatasetVersions(new ListDatasetVersionsRequest
    {
        DatasetId = "some example string",
    });
    // TODO: Handle 'response' of type ListDatasetVersionsResponse
}
catch (ApiException<ListDatasetVersionsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasetVersionsRequest](src/AmazonBedrock/Requests/Versions/ListDatasetVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatasetVersionsResponse](src/AmazonBedrock/Models/ListDatasetVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListDatasetVersionsError](src/AmazonBedrock/Errors/ListDatasetVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFlowVersionsResponse&gt; ListFlowVersions(ListFlowVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of information about each flow. For more information, see Deploy a flow in Amazon Bedrock in the Amazon Bedrock User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListFlowVersions(new ListFlowVersionsRequest
    {
        FlowIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListFlowVersionsResponse
}
catch (ApiException<ListFlowVersionsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFlowVersionsRequest](src/AmazonBedrock/Requests/Versions/ListFlowVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFlowVersionsResponse](src/AmazonBedrock/Models/ListFlowVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListFlowVersionsError](src/AmazonBedrock/Errors/ListFlowVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListHarnessVersionsResponse&gt; ListHarnessVersions(ListHarnessVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation to list the versions of a Harness.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListHarnessVersions(new ListHarnessVersionsRequest
    {
        HarnessId = "some example string",
    });
    // TODO: Handle 'response' of type ListHarnessVersionsResponse
}
catch (ApiException<ListHarnessVersionsError> ex)
{
    if (ex.Error.TryGetBedrockAgentcoreControlValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentcoreControlValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHarnessVersionsRequest](src/AmazonBedrock/Requests/Versions/ListHarnessVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListHarnessVersionsResponse](src/AmazonBedrock/Models/ListHarnessVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListHarnessVersionsError](src/AmazonBedrock/Errors/ListHarnessVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRetrievalInstructionVersionsResponse&gt; ListRetrievalInstructionVersions(ListRetrievalInstructionVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the numbered versions of a retrieval instruction, newest first. DRAFT is not listed; read it with GetRetrievalInstruction without retrievalInstructionVersion. Results are paginated. Use the nextToken parameter to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Versions.ListRetrievalInstructionVersions(new ListRetrievalInstructionVersionsRequest
    {
        RetrievalInstructionId = "some example string",
    });
    // TODO: Handle 'response' of type ListRetrievalInstructionVersionsResponse
}
catch (ApiException<ListRetrievalInstructionVersionsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRetrievalInstructionVersionsRequest](src/AmazonBedrock/Requests/Versions/ListRetrievalInstructionVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRetrievalInstructionVersionsResponse](src/AmazonBedrock/Models/ListRetrievalInstructionVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListRetrievalInstructionVersionsError](src/AmazonBedrock/Errors/ListRetrievalInstructionVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Vpcconfigurations

> Source: [Vpcconfigurations](src/AmazonBedrock/Api/Vpcconfigurations.cs)

<details>
<summary><code>Task&lt;CreateVpcConfigurationResponse&gt; CreateVpcConfiguration(CreateVpcConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a VPC configuration that lets a knowledge base connect to a resource in your private VPC. This operation is asynchronous: it returns a vpcConfigurationId with status CREATING. Poll GetVpcConfiguration until the status becomes CREATED or CREATE_FAILED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Vpcconfigurations.CreateVpcConfiguration(new CreateVpcConfigurationRequest
    {
        KnowledgeBaseId = "some example string",
    });
    // TODO: Handle 'response' of type CreateVpcConfigurationResponse
}
catch (ApiException<CreateVpcConfigurationError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVpcConfigurationRequest](src/AmazonBedrock/Requests/Vpcconfigurations/CreateVpcConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateVpcConfigurationResponse](src/AmazonBedrock/Models/CreateVpcConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[CreateVpcConfigurationError](src/AmazonBedrock/Errors/CreateVpcConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteVpcConfigurationResponse&gt; DeleteVpcConfiguration(DeleteVpcConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a VPC configuration. This operation is asynchronous: it returns status DELETING. Poll GetVpcConfiguration until it returns a ResourceNotFoundException, indicating the configuration is deleted. Delete requests are idempotent and safe to retry.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Vpcconfigurations.DeleteVpcConfiguration(new DeleteVpcConfigurationRequest
    {
        KnowledgeBaseId = "some example string",
        VpcConfigurationId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteVpcConfigurationResponse
}
catch (ApiException<DeleteVpcConfigurationError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVpcConfigurationRequest](src/AmazonBedrock/Requests/Vpcconfigurations/DeleteVpcConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteVpcConfigurationResponse](src/AmazonBedrock/Models/DeleteVpcConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[DeleteVpcConfigurationError](src/AmazonBedrock/Errors/DeleteVpcConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetVpcConfigurationResponse&gt; GetVpcConfiguration(GetVpcConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details and current status of a single VPC configuration. Use this operation to poll for the outcome of an asynchronous create or delete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Vpcconfigurations.GetVpcConfiguration(new GetVpcConfigurationRequest
    {
        KnowledgeBaseId = "some example string",
        VpcConfigurationId = "some example string",
    });
    // TODO: Handle 'response' of type GetVpcConfigurationResponse
}
catch (ApiException<GetVpcConfigurationError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVpcConfigurationRequest](src/AmazonBedrock/Requests/Vpcconfigurations/GetVpcConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetVpcConfigurationResponse](src/AmazonBedrock/Models/GetVpcConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[GetVpcConfigurationError](src/AmazonBedrock/Errors/GetVpcConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVpcConfigurationsResponse&gt; ListVpcConfigurations(ListVpcConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of the VPC configurations for a knowledge base. You can optionally filter by status. Use the nextToken parameter to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Vpcconfigurations.ListVpcConfigurations(new ListVpcConfigurationsRequest
    {
        KnowledgeBaseId = "some example string",
    });
    // TODO: Handle 'response' of type ListVpcConfigurationsResponse
}
catch (ApiException<ListVpcConfigurationsError> ex)
{
    if (ex.Error.TryGetBedrockAgentValidationException(out var error))
    {
        // TODO: Handle 'error' of type BedrockAgentValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVpcConfigurationsRequest](src/AmazonBedrock/Requests/Vpcconfigurations/ListVpcConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVpcConfigurationsResponse](src/AmazonBedrock/Models/ListVpcConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonBedrock/Core/Exceptions/ApiException.cs)&lt;[ListVpcConfigurationsError](src/AmazonBedrock/Errors/ListVpcConfigurationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

