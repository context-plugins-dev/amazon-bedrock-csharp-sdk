using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The runtime environment for executing the agent code. Specify the programming language and version to use for the agent runtime. For valid values, see the list of supported runtimes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuntimeAmazonBedrockRuntimesApi>))]
public sealed class RuntimeAmazonBedrockRuntimesApi : OpenStringEnum<RuntimeAmazonBedrockRuntimesApi>
{
    private RuntimeAmazonBedrockRuntimesApi(string value) : base(value)
    {
    }

    public static readonly RuntimeAmazonBedrockRuntimesApi Python310 = new("PYTHON_3_10");

    public static readonly RuntimeAmazonBedrockRuntimesApi Python311 = new("PYTHON_3_11");

    public static readonly RuntimeAmazonBedrockRuntimesApi Python312 = new("PYTHON_3_12");

    public static readonly RuntimeAmazonBedrockRuntimesApi Python313 = new("PYTHON_3_13");

    public static readonly RuntimeAmazonBedrockRuntimesApi Python314 = new("PYTHON_3_14");

    public static readonly RuntimeAmazonBedrockRuntimesApi Node22 = new("NODE_22");

    public TResult Match<TResult>(Func<TResult> onPython310,
        Func<TResult> onPython311,
        Func<TResult> onPython312,
        Func<TResult> onPython313,
        Func<TResult> onPython314,
        Func<TResult> onNode22,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Python310 => onPython310(),
            _ when this == Python311 => onPython311(),
            _ when this == Python312 => onPython312(),
            _ when this == Python313 => onPython313(),
            _ when this == Python314 => onPython314(),
            _ when this == Node22 => onNode22(),
            _ => otherwise(Value)
        };

    public void Match(Action onPython310,
        Action onPython311,
        Action onPython312,
        Action onPython313,
        Action onPython314,
        Action onNode22,
        Action<string> otherwise)
    {
        if (this == Python310) onPython310();
        else if (this == Python311) onPython311();
        else if (this == Python312) onPython312();
        else if (this == Python313) onPython313();
        else if (this == Python314) onPython314();
        else if (this == Node22) onNode22();
        else otherwise(Value);
    }
}
