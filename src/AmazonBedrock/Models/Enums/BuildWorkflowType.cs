using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of build workflow (e.g., DOCUMENT_INGESTION, POLICY_REPAIR).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BuildWorkflowType>))]
public sealed class BuildWorkflowType : OpenStringEnum<BuildWorkflowType>
{
    private BuildWorkflowType(string value) : base(value)
    {
    }

    public static readonly BuildWorkflowType IngestContent = new("INGEST_CONTENT");

    public static readonly BuildWorkflowType RefinePolicy = new("REFINE_POLICY");

    public static readonly BuildWorkflowType ImportPolicy = new("IMPORT_POLICY");

    public static readonly BuildWorkflowType GenerateFidelityReport = new("GENERATE_FIDELITY_REPORT");

    public static readonly BuildWorkflowType GeneratePolicyScenarios = new("GENERATE_POLICY_SCENARIOS");

    public static readonly BuildWorkflowType ResolvePolicyAmbiguities = new("RESOLVE_POLICY_AMBIGUITIES");

    public static readonly BuildWorkflowType IterativelyRefinePolicy = new("ITERATIVELY_REFINE_POLICY");

    public TResult Match<TResult>(Func<TResult> onIngestContent,
        Func<TResult> onRefinePolicy,
        Func<TResult> onImportPolicy,
        Func<TResult> onGenerateFidelityReport,
        Func<TResult> onGeneratePolicyScenarios,
        Func<TResult> onResolvePolicyAmbiguities,
        Func<TResult> onIterativelyRefinePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IngestContent => onIngestContent(),
            _ when this == RefinePolicy => onRefinePolicy(),
            _ when this == ImportPolicy => onImportPolicy(),
            _ when this == GenerateFidelityReport => onGenerateFidelityReport(),
            _ when this == GeneratePolicyScenarios => onGeneratePolicyScenarios(),
            _ when this == ResolvePolicyAmbiguities => onResolvePolicyAmbiguities(),
            _ when this == IterativelyRefinePolicy => onIterativelyRefinePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onIngestContent,
        Action onRefinePolicy,
        Action onImportPolicy,
        Action onGenerateFidelityReport,
        Action onGeneratePolicyScenarios,
        Action onResolvePolicyAmbiguities,
        Action onIterativelyRefinePolicy,
        Action<string> otherwise)
    {
        if (this == IngestContent) onIngestContent();
        else if (this == RefinePolicy) onRefinePolicy();
        else if (this == ImportPolicy) onImportPolicy();
        else if (this == GenerateFidelityReport) onGenerateFidelityReport();
        else if (this == GeneratePolicyScenarios) onGeneratePolicyScenarios();
        else if (this == ResolvePolicyAmbiguities) onResolvePolicyAmbiguities();
        else if (this == IterativelyRefinePolicy) onIterativelyRefinePolicy();
        else otherwise(Value);
    }
}
