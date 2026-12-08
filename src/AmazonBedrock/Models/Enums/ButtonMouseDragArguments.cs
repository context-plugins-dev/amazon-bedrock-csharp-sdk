using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The mouse button to use for the drag. Defaults to LEFT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ButtonMouseDragArguments>))]
public sealed class ButtonMouseDragArguments : OpenStringEnum<ButtonMouseDragArguments>
{
    private ButtonMouseDragArguments(string value) : base(value)
    {
    }

    public static readonly ButtonMouseDragArguments Left = new("LEFT");

    public static readonly ButtonMouseDragArguments Right = new("RIGHT");

    public static readonly ButtonMouseDragArguments Middle = new("MIDDLE");

    public TResult Match<TResult>(Func<TResult> onLeft,
        Func<TResult> onRight,
        Func<TResult> onMiddle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Left => onLeft(),
            _ when this == Right => onRight(),
            _ when this == Middle => onMiddle(),
            _ => otherwise(Value)
        };

    public void Match(Action onLeft, Action onRight, Action onMiddle, Action<string> otherwise)
    {
        if (this == Left) onLeft();
        else if (this == Right) onRight();
        else if (this == Middle) onMiddle();
        else otherwise(Value);
    }
}
