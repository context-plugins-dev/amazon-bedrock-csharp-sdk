using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The operating system and CPU architecture for the instances.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatingSystemEnum>))]
public sealed class OperatingSystemEnum : OpenStringEnum<OperatingSystemEnum>
{
    private OperatingSystemEnum(string value) : base(value)
    {
    }

    public static readonly OperatingSystemEnum LinuxX8664 = new("LINUX_X86_64");

    public static readonly OperatingSystemEnum LinuxArm64 = new("LINUX_ARM64");

    public TResult Match<TResult>(Func<TResult> onLinuxX8664,
        Func<TResult> onLinuxArm64,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LinuxX8664 => onLinuxX8664(),
            _ when this == LinuxArm64 => onLinuxArm64(),
            _ => otherwise(Value)
        };

    public void Match(Action onLinuxX8664, Action onLinuxArm64, Action<string> otherwise)
    {
        if (this == LinuxX8664) onLinuxX8664();
        else if (this == LinuxArm64) onLinuxArm64();
        else otherwise(Value);
    }
}
