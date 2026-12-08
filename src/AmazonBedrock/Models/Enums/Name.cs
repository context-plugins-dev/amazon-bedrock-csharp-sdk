using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The name of the code interpreter to invoke.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name ExecuteCode = new("executeCode");

    public static readonly Name ExecuteCommand = new("executeCommand");

    public static readonly Name ReadFiles = new("readFiles");

    public static readonly Name ListFiles = new("listFiles");

    public static readonly Name RemoveFiles = new("removeFiles");

    public static readonly Name WriteFiles = new("writeFiles");

    public static readonly Name StartCommandExecution = new("startCommandExecution");

    public static readonly Name GetTask = new("getTask");

    public static readonly Name StopTask = new("stopTask");

    public TResult Match<TResult>(Func<TResult> onExecuteCode,
        Func<TResult> onExecuteCommand,
        Func<TResult> onReadFiles,
        Func<TResult> onListFiles,
        Func<TResult> onRemoveFiles,
        Func<TResult> onWriteFiles,
        Func<TResult> onStartCommandExecution,
        Func<TResult> onGetTask,
        Func<TResult> onStopTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ExecuteCode => onExecuteCode(),
            _ when this == ExecuteCommand => onExecuteCommand(),
            _ when this == ReadFiles => onReadFiles(),
            _ when this == ListFiles => onListFiles(),
            _ when this == RemoveFiles => onRemoveFiles(),
            _ when this == WriteFiles => onWriteFiles(),
            _ when this == StartCommandExecution => onStartCommandExecution(),
            _ when this == GetTask => onGetTask(),
            _ when this == StopTask => onStopTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onExecuteCode,
        Action onExecuteCommand,
        Action onReadFiles,
        Action onListFiles,
        Action onRemoveFiles,
        Action onWriteFiles,
        Action onStartCommandExecution,
        Action onGetTask,
        Action onStopTask,
        Action<string> otherwise)
    {
        if (this == ExecuteCode) onExecuteCode();
        else if (this == ExecuteCommand) onExecuteCommand();
        else if (this == ReadFiles) onReadFiles();
        else if (this == ListFiles) onListFiles();
        else if (this == RemoveFiles) onRemoveFiles();
        else if (this == WriteFiles) onWriteFiles();
        else if (this == StartCommandExecution) onStartCommandExecution();
        else if (this == GetTask) onGetTask();
        else if (this == StopTask) onStopTask();
        else otherwise(Value);
    }
}
