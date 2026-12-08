using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LexFlowNodeConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Lex bot alias to invoke.
    /// </summary>
    [JsonPropertyName("botAliasArn")]
    public required string BotAliasArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Region to invoke the Amazon Lex bot in.
    /// </summary>
    [JsonPropertyName("localeId")]
    public required string LocaleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
