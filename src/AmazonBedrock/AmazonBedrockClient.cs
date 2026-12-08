using System.Net.Http;
using AmazonBedrock.Api;
using AmazonBedrock.Core;
using AmazonBedrock.Core.Configuration;
using AmazonBedrock.Core.Logging;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Bedrock. 5 operation(s).
/// </summary>
public sealed class AmazonBedrockClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonBedrockClient(HttpClient httpClient, AmazonBedrockClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonBedrockClient/2023-04-20 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2023-04-20"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_BEDROCK_LOG"),
            "AmazonBedrockClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AbTests AbTests => field ??= new AbTests(_rawClient, _server, _auth);

    public Actiongroups Actiongroups => field ??= new Actiongroups(_rawClient, _server, _auth);

    public AdvancedPromptOptimizationJobs AdvancedPromptOptimizationJobs =>
        field ??= new AdvancedPromptOptimizationJobs(_rawClient, _server, _auth);

    public Agentaliases Agentaliases => field ??= new Agentaliases(_rawClient, _server, _auth);

    public Agentcollaborators Agentcollaborators => field ??= new Agentcollaborators(_rawClient, _server, _auth);

    public Agents Agents => field ??= new Agents(_rawClient, _server, _auth);

    public Agentversions Agentversions => field ??= new Agentversions(_rawClient, _server, _auth);

    public Aliases Aliases => field ??= new Aliases(_rawClient, _server, _auth);

    public AsyncInvoke AsyncInvoke => field ??= new AsyncInvoke(_rawClient, _server, _auth);

    public AutomatedReasoningPolicies AutomatedReasoningPolicies =>
        field ??= new AutomatedReasoningPolicies(_rawClient, _server, _auth);

    public Blueprints Blueprints => field ??= new Blueprints(_rawClient, _server, _auth);

    public BrowserProfiles BrowserProfiles => field ??= new BrowserProfiles(_rawClient, _server, _auth);

    public Browsers Browsers => field ??= new Browsers(_rawClient, _server, _auth);

    public BuildWorkflows BuildWorkflows => field ??= new BuildWorkflows(_rawClient, _server, _auth);

    public CapacityProviders CapacityProviders => field ??= new CapacityProviders(_rawClient, _server, _auth);

    public CodeInterpreters CodeInterpreters => field ??= new CodeInterpreters(_rawClient, _server, _auth);

    public ConfigurationBundles ConfigurationBundles => field ??= new ConfigurationBundles(_rawClient, _server, _auth);

    public Connectors Connectors => field ??= new Connectors(_rawClient, _server, _auth);

    public Converse Converse => field ??= new Converse(_rawClient, _server, _auth);

    public CustomModels CustomModels => field ??= new CustomModels(_rawClient, _server, _auth);

    public DataAutomationLibraries DataAutomationLibraries =>
        field ??= new DataAutomationLibraries(_rawClient, _server, _auth);

    public DataAutomationProjects DataAutomationProjects =>
        field ??= new DataAutomationProjects(_rawClient, _server, _auth);

    public DataSources DataSources => field ??= new DataSources(_rawClient, _server, _auth);

    public Datasets Datasets => field ??= new Datasets(_rawClient, _server, _auth);

    public Documents Documents => field ??= new Documents(_rawClient, _server, _auth);

    public Endpoints Endpoints => field ??= new Endpoints(_rawClient, _server, _auth);

    public Enforcedguardrailsconfiguration Enforcedguardrailsconfiguration =>
        field ??= new Enforcedguardrailsconfiguration(_rawClient, _server, _auth);

    public EvaluationJobs EvaluationJobs => field ??= new EvaluationJobs(_rawClient, _server, _auth);

    public Evaluations Evaluations => field ??= new Evaluations(_rawClient, _server, _auth);

    public Evaluators Evaluators => field ??= new Evaluators(_rawClient, _server, _auth);

    public Events Events => field ??= new Events(_rawClient, _server, _auth);

    public Examples Examples => field ??= new Examples(_rawClient, _server, _auth);

    public Executions Executions => field ??= new Executions(_rawClient, _server, _auth);

    public Flows Flows => field ??= new Flows(_rawClient, _server, _auth);

    public FoundationModels FoundationModels => field ??= new FoundationModels(_rawClient, _server, _auth);

    public Gateways Gateways => field ??= new Gateways(_rawClient, _server, _auth);

    public Guardrails Guardrails => field ??= new Guardrails(_rawClient, _server, _auth);

    public Harnesses Harnesses => field ??= new Harnesses(_rawClient, _server, _auth);

    public Identities Identities => field ??= new Identities(_rawClient, _server, _auth);

    public ImportedModels ImportedModels => field ??= new ImportedModels(_rawClient, _server, _auth);

    public Inference Inference => field ??= new Inference(_rawClient, _server, _auth);

    public InferenceProfiles InferenceProfiles => field ??= new InferenceProfiles(_rawClient, _server, _auth);

    public Ingestionjobs Ingestionjobs => field ??= new Ingestionjobs(_rawClient, _server, _auth);

    public Invocations Invocations => field ??= new Invocations(_rawClient, _server, _auth);

    public Invocationsteps Invocationsteps => field ??= new Invocationsteps(_rawClient, _server, _auth);

    public KnowledgeBases KnowledgeBases => field ??= new KnowledgeBases(_rawClient, _server, _auth);

    public LibraryIngestionJobs LibraryIngestionJobs => field ??= new LibraryIngestionJobs(_rawClient, _server, _auth);

    public LoggingApi LoggingApi => field ??= new LoggingApi(_rawClient, _server, _auth);

    public MarketplaceModel MarketplaceModel => field ??= new MarketplaceModel(_rawClient, _server, _auth);

    public Memories Memories => field ??= new Memories(_rawClient, _server, _auth);

    public Memoryrecords Memoryrecords => field ??= new Memoryrecords(_rawClient, _server, _auth);

    public ModelCopyJobs ModelCopyJobs => field ??= new ModelCopyJobs(_rawClient, _server, _auth);

    public ModelCustomization ModelCustomization => field ??= new ModelCustomization(_rawClient, _server, _auth);

    public ModelImportJobs ModelImportJobs => field ??= new ModelImportJobs(_rawClient, _server, _auth);

    public OnlineEvaluationConfigs OnlineEvaluationConfigs =>
        field ??= new OnlineEvaluationConfigs(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Payments Payments => field ??= new Payments(_rawClient, _server, _auth);

    public Policies Policies => field ??= new Policies(_rawClient, _server, _auth);

    public PolicyEngines PolicyEngines => field ??= new PolicyEngines(_rawClient, _server, _auth);

    public PolicyGenerations PolicyGenerations => field ??= new PolicyGenerations(_rawClient, _server, _auth);

    public PromptRouters PromptRouters => field ??= new PromptRouters(_rawClient, _server, _auth);

    public Prompts Prompts => field ??= new Prompts(_rawClient, _server, _auth);

    public ProvisionedModelThroughput ProvisionedModelThroughput =>
        field ??= new ProvisionedModelThroughput(_rawClient, _server, _auth);

    public ProvisionedThroughput ProvisionedThroughput =>
        field ??= new ProvisionedThroughput(_rawClient, _server, _auth);

    public RateLimits RateLimits => field ??= new RateLimits(_rawClient, _server, _auth);

    public Recommendations Recommendations => field ??= new Recommendations(_rawClient, _server, _auth);

    public Records Records => field ??= new Records(_rawClient, _server, _auth);

    public Registries Registries => field ??= new Registries(_rawClient, _server, _auth);

    public ResourcePolicy ResourcePolicy => field ??= new ResourcePolicy(_rawClient, _server, _auth);

    public Retrievalinstructions Retrievalinstructions =>
        field ??= new Retrievalinstructions(_rawClient, _server, _auth);

    public Rules Rules => field ??= new Rules(_rawClient, _server, _auth);

    public RuntimeEndpoints RuntimeEndpoints => field ??= new RuntimeEndpoints(_rawClient, _server, _auth);

    public Runtimes Runtimes => field ??= new Runtimes(_rawClient, _server, _auth);

    public Sessions Sessions => field ??= new Sessions(_rawClient, _server, _auth);

    public Stop Stop => field ??= new Stop(_rawClient, _server, _auth);

    public Targets Targets => field ??= new Targets(_rawClient, _server, _auth);

    public TestCases TestCases => field ??= new TestCases(_rawClient, _server, _auth);

    public Versions Versions => field ??= new Versions(_rawClient, _server, _auth);

    public Vpcconfigurations Vpcconfigurations => field ??= new Vpcconfigurations(_rawClient, _server, _auth);
}
