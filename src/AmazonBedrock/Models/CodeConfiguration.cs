using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record CodeConfiguration
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("code")]
    public required CodeAmazonBedrockRuntimesApi Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The runtime environment for executing the agent code. Specify the programming language and version to use for the agent runtime. For valid values, see the list of supported runtimes.
    /// </summary>
    [JsonPropertyName("runtime")]
    public required RuntimeAmazonBedrockRuntimesApi Runtime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The entry point for the code execution, specifying the function or method that should be invoked when the code runs.
    /// </summary>
    [JsonPropertyName("entryPoint")]
    public required IReadOnlyList<string> EntryPoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CodeConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Code.ValueEquals(other.Code)
            && Runtime.ValueEquals(other.Runtime)
            && EntryPoint.ValueEquals(other.EntryPoint)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Code);
        hash.AddValue(Runtime);
        hash.AddValue(EntryPoint);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
