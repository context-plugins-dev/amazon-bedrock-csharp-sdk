using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The failure category classification for this signal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CategoryAmazonBedrockEvaluationsApi>))]
public sealed class CategoryAmazonBedrockEvaluationsApi : OpenStringEnum<CategoryAmazonBedrockEvaluationsApi>
{
    private CategoryAmazonBedrockEvaluationsApi(string value) : base(value)
    {
    }

    public static readonly CategoryAmazonBedrockEvaluationsApi ExecutionErrorCategoryAuthentication = new(
        "execution-error-category-authentication");

    public static readonly CategoryAmazonBedrockEvaluationsApi ExecutionErrorCategoryResourceNotFound = new(
        "execution-error-category-resource-not-found");

    public static readonly CategoryAmazonBedrockEvaluationsApi ExecutionErrorCategoryServiceErrors = new(
        "execution-error-category-service-errors");

    public static readonly CategoryAmazonBedrockEvaluationsApi ExecutionErrorCategoryRateLimiting = new(
        "execution-error-category-rate-limiting");

    public static readonly CategoryAmazonBedrockEvaluationsApi ExecutionErrorCategoryFormatting = new(
        "execution-error-category-formatting");

    public static readonly CategoryAmazonBedrockEvaluationsApi ExecutionErrorCategoryTimeout = new(
        "execution-error-category-timeout");

    public static readonly CategoryAmazonBedrockEvaluationsApi ExecutionErrorCategoryResourceExhaustion = new(
        "execution-error-category-resource-exhaustion");

    public static readonly CategoryAmazonBedrockEvaluationsApi ExecutionErrorCategoryEnvironment = new(
        "execution-error-category-environment");

    public static readonly CategoryAmazonBedrockEvaluationsApi ExecutionErrorCategoryToolSchema = new(
        "execution-error-category-tool-schema");

    public static readonly CategoryAmazonBedrockEvaluationsApi TaskInstructionCategoryNonCompliance = new(
        "task-instruction-category-non-compliance");

    public static readonly CategoryAmazonBedrockEvaluationsApi TaskInstructionCategoryProblemId = new(
        "task-instruction-category-problem-id");

    public static readonly CategoryAmazonBedrockEvaluationsApi IncorrectActionsCategoryToolSelection = new(
        "incorrect-actions-category-tool-selection");

    public static readonly CategoryAmazonBedrockEvaluationsApi IncorrectActionsCategoryPoorInformationRetrieval = new(
        "incorrect-actions-category-poor-information-retrieval");

    public static readonly CategoryAmazonBedrockEvaluationsApi IncorrectActionsCategoryClarification = new(
        "incorrect-actions-category-clarification");

    public static readonly CategoryAmazonBedrockEvaluationsApi IncorrectActionsCategoryInappropriateInfoRequest = new(
        "incorrect-actions-category-inappropriate-info-request");

    public static readonly CategoryAmazonBedrockEvaluationsApi ContextHandlingErrorCategoryContextHandlingFailures = new(
        "context-handling-error-category-context-handling-failures");

    public static readonly CategoryAmazonBedrockEvaluationsApi HallucinationCategoryHallCapabilities = new(
        "hallucination-category-hall-capabilities");

    public static readonly CategoryAmazonBedrockEvaluationsApi HallucinationCategoryHallMisunderstand = new(
        "hallucination-category-hall-misunderstand");

    public static readonly CategoryAmazonBedrockEvaluationsApi HallucinationCategoryHallUsage = new(
        "hallucination-category-hall-usage");

    public static readonly CategoryAmazonBedrockEvaluationsApi HallucinationCategoryHallHistory = new(
        "hallucination-category-hall-history");

    public static readonly CategoryAmazonBedrockEvaluationsApi HallucinationCategoryHallParams = new(
        "hallucination-category-hall-params");

    public static readonly CategoryAmazonBedrockEvaluationsApi HallucinationCategoryFabricateToolOutputs = new(
        "hallucination-category-fabricate-tool-outputs");

    public static readonly CategoryAmazonBedrockEvaluationsApi RepetitiveBehaviorCategoryRepetitionTool = new(
        "repetitive-behavior-category-repetition-tool");

    public static readonly CategoryAmazonBedrockEvaluationsApi RepetitiveBehaviorCategoryRepetitionInfo = new(
        "repetitive-behavior-category-repetition-info");

    public static readonly CategoryAmazonBedrockEvaluationsApi RepetitiveBehaviorCategoryStepRepetition = new(
        "repetitive-behavior-category-step-repetition");

    public static readonly CategoryAmazonBedrockEvaluationsApi OrchestrationRelatedErrorsCategoryReasoningMismatch = new(
        "orchestration-related-errors-category-reasoning-mismatch");

    public static readonly CategoryAmazonBedrockEvaluationsApi OrchestrationRelatedErrorsCategoryGoalDeviation = new(
        "orchestration-related-errors-category-goal-deviation");

    public static readonly CategoryAmazonBedrockEvaluationsApi OrchestrationRelatedErrorsCategoryPrematureTermination = new(
        "orchestration-related-errors-category-premature-termination");

    public static readonly CategoryAmazonBedrockEvaluationsApi OrchestrationRelatedErrorsCategoryUnawareTermination = new(
        "orchestration-related-errors-category-unaware-termination");

    public static readonly CategoryAmazonBedrockEvaluationsApi LlmOutputCategoryNonsensical = new(
        "llm-output-category-nonsensical");

    public static readonly CategoryAmazonBedrockEvaluationsApi ConfigurationMismatchCategoryToolDefinition = new(
        "configuration-mismatch-category-tool-definition");

    public static readonly CategoryAmazonBedrockEvaluationsApi CodingUseCaseSpecificFailureTypesCategoryEdgeCaseOversights = new(
        "coding-use-case-specific-failure-types-category-edge-case-oversights");

    public static readonly CategoryAmazonBedrockEvaluationsApi CodingUseCaseSpecificFailureTypesCategoryDependencyIssues = new(
        "coding-use-case-specific-failure-types-category-dependency-issues");

    public static readonly CategoryAmazonBedrockEvaluationsApi Other = new("other");

    public TResult Match<TResult>(Func<TResult> onExecutionErrorCategoryAuthentication,
        Func<TResult> onExecutionErrorCategoryResourceNotFound,
        Func<TResult> onExecutionErrorCategoryServiceErrors,
        Func<TResult> onExecutionErrorCategoryRateLimiting,
        Func<TResult> onExecutionErrorCategoryFormatting,
        Func<TResult> onExecutionErrorCategoryTimeout,
        Func<TResult> onExecutionErrorCategoryResourceExhaustion,
        Func<TResult> onExecutionErrorCategoryEnvironment,
        Func<TResult> onExecutionErrorCategoryToolSchema,
        Func<TResult> onTaskInstructionCategoryNonCompliance,
        Func<TResult> onTaskInstructionCategoryProblemId,
        Func<TResult> onIncorrectActionsCategoryToolSelection,
        Func<TResult> onIncorrectActionsCategoryPoorInformationRetrieval,
        Func<TResult> onIncorrectActionsCategoryClarification,
        Func<TResult> onIncorrectActionsCategoryInappropriateInfoRequest,
        Func<TResult> onContextHandlingErrorCategoryContextHandlingFailures,
        Func<TResult> onHallucinationCategoryHallCapabilities,
        Func<TResult> onHallucinationCategoryHallMisunderstand,
        Func<TResult> onHallucinationCategoryHallUsage,
        Func<TResult> onHallucinationCategoryHallHistory,
        Func<TResult> onHallucinationCategoryHallParams,
        Func<TResult> onHallucinationCategoryFabricateToolOutputs,
        Func<TResult> onRepetitiveBehaviorCategoryRepetitionTool,
        Func<TResult> onRepetitiveBehaviorCategoryRepetitionInfo,
        Func<TResult> onRepetitiveBehaviorCategoryStepRepetition,
        Func<TResult> onOrchestrationRelatedErrorsCategoryReasoningMismatch,
        Func<TResult> onOrchestrationRelatedErrorsCategoryGoalDeviation,
        Func<TResult> onOrchestrationRelatedErrorsCategoryPrematureTermination,
        Func<TResult> onOrchestrationRelatedErrorsCategoryUnawareTermination,
        Func<TResult> onLlmOutputCategoryNonsensical,
        Func<TResult> onConfigurationMismatchCategoryToolDefinition,
        Func<TResult> onCodingUseCaseSpecificFailureTypesCategoryEdgeCaseOversights,
        Func<TResult> onCodingUseCaseSpecificFailureTypesCategoryDependencyIssues,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ExecutionErrorCategoryAuthentication => onExecutionErrorCategoryAuthentication(),
            _ when this == ExecutionErrorCategoryResourceNotFound => onExecutionErrorCategoryResourceNotFound(),
            _ when this == ExecutionErrorCategoryServiceErrors => onExecutionErrorCategoryServiceErrors(),
            _ when this == ExecutionErrorCategoryRateLimiting => onExecutionErrorCategoryRateLimiting(),
            _ when this == ExecutionErrorCategoryFormatting => onExecutionErrorCategoryFormatting(),
            _ when this == ExecutionErrorCategoryTimeout => onExecutionErrorCategoryTimeout(),
            _ when this == ExecutionErrorCategoryResourceExhaustion => onExecutionErrorCategoryResourceExhaustion(),
            _ when this == ExecutionErrorCategoryEnvironment => onExecutionErrorCategoryEnvironment(),
            _ when this == ExecutionErrorCategoryToolSchema => onExecutionErrorCategoryToolSchema(),
            _ when this == TaskInstructionCategoryNonCompliance => onTaskInstructionCategoryNonCompliance(),
            _ when this == TaskInstructionCategoryProblemId => onTaskInstructionCategoryProblemId(),
            _ when this == IncorrectActionsCategoryToolSelection => onIncorrectActionsCategoryToolSelection(),
            _ when this ==
                IncorrectActionsCategoryPoorInformationRetrieval => onIncorrectActionsCategoryPoorInformationRetrieval(),
            _ when this == IncorrectActionsCategoryClarification => onIncorrectActionsCategoryClarification(),
            _ when this ==
                IncorrectActionsCategoryInappropriateInfoRequest => onIncorrectActionsCategoryInappropriateInfoRequest(),
            _ when this ==
                ContextHandlingErrorCategoryContextHandlingFailures => onContextHandlingErrorCategoryContextHandlingFailures(),
            _ when this == HallucinationCategoryHallCapabilities => onHallucinationCategoryHallCapabilities(),
            _ when this == HallucinationCategoryHallMisunderstand => onHallucinationCategoryHallMisunderstand(),
            _ when this == HallucinationCategoryHallUsage => onHallucinationCategoryHallUsage(),
            _ when this == HallucinationCategoryHallHistory => onHallucinationCategoryHallHistory(),
            _ when this == HallucinationCategoryHallParams => onHallucinationCategoryHallParams(),
            _ when this == HallucinationCategoryFabricateToolOutputs => onHallucinationCategoryFabricateToolOutputs(),
            _ when this == RepetitiveBehaviorCategoryRepetitionTool => onRepetitiveBehaviorCategoryRepetitionTool(),
            _ when this == RepetitiveBehaviorCategoryRepetitionInfo => onRepetitiveBehaviorCategoryRepetitionInfo(),
            _ when this == RepetitiveBehaviorCategoryStepRepetition => onRepetitiveBehaviorCategoryStepRepetition(),
            _ when this ==
                OrchestrationRelatedErrorsCategoryReasoningMismatch => onOrchestrationRelatedErrorsCategoryReasoningMismatch(),
            _ when this ==
                OrchestrationRelatedErrorsCategoryGoalDeviation => onOrchestrationRelatedErrorsCategoryGoalDeviation(),
            _ when this ==
                OrchestrationRelatedErrorsCategoryPrematureTermination => onOrchestrationRelatedErrorsCategoryPrematureTermination(),
            _ when this ==
                OrchestrationRelatedErrorsCategoryUnawareTermination => onOrchestrationRelatedErrorsCategoryUnawareTermination(),
            _ when this == LlmOutputCategoryNonsensical => onLlmOutputCategoryNonsensical(),
            _ when this ==
                ConfigurationMismatchCategoryToolDefinition => onConfigurationMismatchCategoryToolDefinition(),
            _ when this ==
                CodingUseCaseSpecificFailureTypesCategoryEdgeCaseOversights => onCodingUseCaseSpecificFailureTypesCategoryEdgeCaseOversights(),
            _ when this ==
                CodingUseCaseSpecificFailureTypesCategoryDependencyIssues => onCodingUseCaseSpecificFailureTypesCategoryDependencyIssues(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onExecutionErrorCategoryAuthentication,
        Action onExecutionErrorCategoryResourceNotFound,
        Action onExecutionErrorCategoryServiceErrors,
        Action onExecutionErrorCategoryRateLimiting,
        Action onExecutionErrorCategoryFormatting,
        Action onExecutionErrorCategoryTimeout,
        Action onExecutionErrorCategoryResourceExhaustion,
        Action onExecutionErrorCategoryEnvironment,
        Action onExecutionErrorCategoryToolSchema,
        Action onTaskInstructionCategoryNonCompliance,
        Action onTaskInstructionCategoryProblemId,
        Action onIncorrectActionsCategoryToolSelection,
        Action onIncorrectActionsCategoryPoorInformationRetrieval,
        Action onIncorrectActionsCategoryClarification,
        Action onIncorrectActionsCategoryInappropriateInfoRequest,
        Action onContextHandlingErrorCategoryContextHandlingFailures,
        Action onHallucinationCategoryHallCapabilities,
        Action onHallucinationCategoryHallMisunderstand,
        Action onHallucinationCategoryHallUsage,
        Action onHallucinationCategoryHallHistory,
        Action onHallucinationCategoryHallParams,
        Action onHallucinationCategoryFabricateToolOutputs,
        Action onRepetitiveBehaviorCategoryRepetitionTool,
        Action onRepetitiveBehaviorCategoryRepetitionInfo,
        Action onRepetitiveBehaviorCategoryStepRepetition,
        Action onOrchestrationRelatedErrorsCategoryReasoningMismatch,
        Action onOrchestrationRelatedErrorsCategoryGoalDeviation,
        Action onOrchestrationRelatedErrorsCategoryPrematureTermination,
        Action onOrchestrationRelatedErrorsCategoryUnawareTermination,
        Action onLlmOutputCategoryNonsensical,
        Action onConfigurationMismatchCategoryToolDefinition,
        Action onCodingUseCaseSpecificFailureTypesCategoryEdgeCaseOversights,
        Action onCodingUseCaseSpecificFailureTypesCategoryDependencyIssues,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == ExecutionErrorCategoryAuthentication) onExecutionErrorCategoryAuthentication();
        else if (this == ExecutionErrorCategoryResourceNotFound) onExecutionErrorCategoryResourceNotFound();
        else if (this == ExecutionErrorCategoryServiceErrors) onExecutionErrorCategoryServiceErrors();
        else if (this == ExecutionErrorCategoryRateLimiting) onExecutionErrorCategoryRateLimiting();
        else if (this == ExecutionErrorCategoryFormatting) onExecutionErrorCategoryFormatting();
        else if (this == ExecutionErrorCategoryTimeout) onExecutionErrorCategoryTimeout();
        else if (this == ExecutionErrorCategoryResourceExhaustion) onExecutionErrorCategoryResourceExhaustion();
        else if (this == ExecutionErrorCategoryEnvironment) onExecutionErrorCategoryEnvironment();
        else if (this == ExecutionErrorCategoryToolSchema) onExecutionErrorCategoryToolSchema();
        else if (this == TaskInstructionCategoryNonCompliance) onTaskInstructionCategoryNonCompliance();
        else if (this == TaskInstructionCategoryProblemId) onTaskInstructionCategoryProblemId();
        else if (this == IncorrectActionsCategoryToolSelection) onIncorrectActionsCategoryToolSelection();
        else if (this ==
            IncorrectActionsCategoryPoorInformationRetrieval) onIncorrectActionsCategoryPoorInformationRetrieval();
        else if (this == IncorrectActionsCategoryClarification) onIncorrectActionsCategoryClarification();
        else if (this ==
            IncorrectActionsCategoryInappropriateInfoRequest) onIncorrectActionsCategoryInappropriateInfoRequest();
        else if (this ==
            ContextHandlingErrorCategoryContextHandlingFailures) onContextHandlingErrorCategoryContextHandlingFailures();
        else if (this == HallucinationCategoryHallCapabilities) onHallucinationCategoryHallCapabilities();
        else if (this == HallucinationCategoryHallMisunderstand) onHallucinationCategoryHallMisunderstand();
        else if (this == HallucinationCategoryHallUsage) onHallucinationCategoryHallUsage();
        else if (this == HallucinationCategoryHallHistory) onHallucinationCategoryHallHistory();
        else if (this == HallucinationCategoryHallParams) onHallucinationCategoryHallParams();
        else if (this == HallucinationCategoryFabricateToolOutputs) onHallucinationCategoryFabricateToolOutputs();
        else if (this == RepetitiveBehaviorCategoryRepetitionTool) onRepetitiveBehaviorCategoryRepetitionTool();
        else if (this == RepetitiveBehaviorCategoryRepetitionInfo) onRepetitiveBehaviorCategoryRepetitionInfo();
        else if (this == RepetitiveBehaviorCategoryStepRepetition) onRepetitiveBehaviorCategoryStepRepetition();
        else if (this ==
            OrchestrationRelatedErrorsCategoryReasoningMismatch) onOrchestrationRelatedErrorsCategoryReasoningMismatch();
        else if (this ==
            OrchestrationRelatedErrorsCategoryGoalDeviation) onOrchestrationRelatedErrorsCategoryGoalDeviation();
        else if (this ==
            OrchestrationRelatedErrorsCategoryPrematureTermination) onOrchestrationRelatedErrorsCategoryPrematureTermination();
        else if (this ==
            OrchestrationRelatedErrorsCategoryUnawareTermination) onOrchestrationRelatedErrorsCategoryUnawareTermination();
        else if (this == LlmOutputCategoryNonsensical) onLlmOutputCategoryNonsensical();
        else if (this == ConfigurationMismatchCategoryToolDefinition) onConfigurationMismatchCategoryToolDefinition();
        else if (this ==
            CodingUseCaseSpecificFailureTypesCategoryEdgeCaseOversights) onCodingUseCaseSpecificFailureTypesCategoryEdgeCaseOversights();
        else if (this ==
            CodingUseCaseSpecificFailureTypesCategoryDependencyIssues) onCodingUseCaseSpecificFailureTypesCategoryDependencyIssues();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
