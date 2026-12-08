using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ModelInvocationJobSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the batch inference job.
    /// </summary>
    [JsonPropertyName("jobArn")]
    public required string JobArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the batch inference job.
    /// </summary>
    [JsonPropertyName("jobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the foundation model used for model inference.
    /// </summary>
    [JsonPropertyName("modelId")]
    public required string ModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If this token matches a previous request, Amazon Bedrock ignores the request, but does not return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the service role with permissions to carry out and manage batch inference. You can use the console to create a default service role or follow the steps at Create a service role for batch inference.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the batch inference job. The following statuses are possible: Submitted – This job has been submitted to a queue for validation. Validating – This job is being validated for the requirements described in Format and upload your batch inference data. The criteria include the following: Your IAM service role has access to the Amazon S3 buckets containing your files. Your files are .jsonl files and each individual record is a JSON object in the correct format. Note that validation doesn't check if the modelInput value matches the request body for the model. Your files fulfill the req
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusSubmitted? Status { get; init; }

    /// <summary>
    /// If the batch inference job failed, this field contains a message describing why the job failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// The time at which the batch inference job was submitted.
    /// </summary>
    [JsonPropertyName("submitTime")]
    public required DateTimeOffset SubmitTime { get; init; }

    /// <summary>
    /// The time at which the batch inference job was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The time at which the batch inference job ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("inputDataConfig")]
    public required ModelInvocationJobInputDataConfig InputDataConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("outputDataConfig")]
    public required ModelInvocationJobOutputDataConfig OutputDataConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcConfig")]
    public VpcConfig? VpcConfig { get; init; }

    /// <summary>
    /// The number of hours after which the batch inference job was set to time out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutDurationInHours")]
    public int? TimeoutDurationInHours { get; init; }

    /// <summary>
    /// The time at which the batch inference job times or timed out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobExpirationTime")]
    public DateTimeOffset? JobExpirationTime { get; init; }

    /// <summary>
    /// The invocation endpoint for ModelInvocationJob
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelInvocationType")]
    public ModelInvocationType? ModelInvocationType { get; init; }

    /// <summary>
    /// The total number of records in the batch inference job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalRecordCount")]
    public int? TotalRecordCount { get; init; }

    /// <summary>
    /// The number of records that have been processed in the batch inference job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processedRecordCount")]
    public int? ProcessedRecordCount { get; init; }

    /// <summary>
    /// The number of records that were successfully processed in the batch inference job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successRecordCount")]
    public int? SuccessRecordCount { get; init; }

    /// <summary>
    /// The number of records that failed to process in the batch inference job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorRecordCount")]
    public int? ErrorRecordCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
