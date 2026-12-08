using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ToolArguments
{
    /// <summary>
    /// The code to execute in a code interpreter session. This is the source code in the specified programming language that will be executed by the code interpreter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("code")]
    public string? Code { get; init; }

    /// <summary>
    /// The programming language of the code to execute. This tells the code interpreter which language runtime to use for execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("language")]
    public LanguageToolArguments? Language { get; init; }

    /// <summary>
    /// Whether to clear the context for the tool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clearContext")]
    public bool? ClearContext { get; init; }

    /// <summary>
    /// The command to execute with the tool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("command")]
    public string? Command { get; init; }

    /// <summary>
    /// The path for the tool operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>
    /// The paths for the tool operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paths")]
    public IReadOnlyList<string>? Paths { get; init; }

    /// <summary>
    /// The content for the tool operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public IReadOnlyList<InputContentBlock>? Content { get; init; }

    /// <summary>
    /// The directory path for the tool operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("directoryPath")]
    public string? DirectoryPath { get; init; }

    /// <summary>
    /// The identifier of the task for the tool operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskId")]
    public string? TaskId { get; init; }

    /// <summary>
    /// The runtime environment to use for code execution. If not specified, defaults to deno for JavaScript and TypeScript.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtime")]
    public Runtime? Runtime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ToolArguments? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Code.ValueEquals(other.Code)
            && Language.ValueEquals(other.Language)
            && ClearContext.ValueEquals(other.ClearContext)
            && Command.ValueEquals(other.Command)
            && Path.ValueEquals(other.Path)
            && Paths.ValueEquals(other.Paths)
            && Content.ValueEquals(other.Content)
            && DirectoryPath.ValueEquals(other.DirectoryPath)
            && TaskId.ValueEquals(other.TaskId)
            && Runtime.ValueEquals(other.Runtime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Code);
        hash.AddValue(Language);
        hash.AddValue(ClearContext);
        hash.AddValue(Command);
        hash.AddValue(Path);
        hash.AddValue(Paths);
        hash.AddValue(Content);
        hash.AddValue(DirectoryPath);
        hash.AddValue(TaskId);
        hash.AddValue(Runtime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
