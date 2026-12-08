using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RetrievalResultLocation
{
    /// <summary>
    /// The type of data source location.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeRetrievalResultLocation Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Location")]
    public RetrievalResultS3Location? S3Location { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webLocation")]
    public RetrievalResultWebLocation? WebLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confluenceLocation")]
    public RetrievalResultConfluenceLocation? ConfluenceLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("salesforceLocation")]
    public RetrievalResultSalesforceLocation? SalesforceLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sharePointLocation")]
    public RetrievalResultSharePointLocation? SharePointLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customDocumentLocation")]
    public RetrievalResultCustomDocumentLocation? CustomDocumentLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kendraDocumentLocation")]
    public RetrievalResultKendraDocumentLocation? KendraDocumentLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sqlLocation")]
    public RetrievalResultSqlLocation? SqlLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oneDriveLocation")]
    public RetrievalResultOneDriveLocation? OneDriveLocation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("googleDriveLocation")]
    public RetrievalResultGoogleDriveLocation? GoogleDriveLocation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
