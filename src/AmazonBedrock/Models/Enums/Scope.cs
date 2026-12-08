using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The scope of what is crawled for your URLs. You can choose to crawl only web pages that belong to the same host or primary domain. For example, only web pages that contain the seed URL "https://docs.aws.amazon.com/bedrock/latest/userguide/" and no other domains. You can choose to include sub domains in addition to the host or primary domain. For example, web pages that contain "aws.amazon.com" can also include sub domain "docs.aws.amazon.com".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed class Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope HostOnly = new("HOST_ONLY");

    public static readonly Scope Subdomains = new("SUBDOMAINS");

    public TResult Match<TResult>(Func<TResult> onHostOnly,
        Func<TResult> onSubdomains,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HostOnly => onHostOnly(),
            _ when this == Subdomains => onSubdomains(),
            _ => otherwise(Value)
        };

    public void Match(Action onHostOnly, Action onSubdomains, Action<string> otherwise)
    {
        if (this == HostOnly) onHostOnly();
        else if (this == Subdomains) onSubdomains();
        else otherwise(Value);
    }
}
