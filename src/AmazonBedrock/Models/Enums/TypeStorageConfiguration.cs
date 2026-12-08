using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The vector store service in which the knowledge base is stored.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeStorageConfiguration>))]
public sealed class TypeStorageConfiguration : OpenStringEnum<TypeStorageConfiguration>
{
    private TypeStorageConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeStorageConfiguration OpensearchServerless = new("OPENSEARCH_SERVERLESS");

    public static readonly TypeStorageConfiguration Pinecone = new("PINECONE");

    public static readonly TypeStorageConfiguration RedisEnterpriseCloud = new("REDIS_ENTERPRISE_CLOUD");

    public static readonly TypeStorageConfiguration Rds = new("RDS");

    public static readonly TypeStorageConfiguration MongoDbAtlas = new("MONGO_DB_ATLAS");

    public static readonly TypeStorageConfiguration NeptuneAnalytics = new("NEPTUNE_ANALYTICS");

    public static readonly TypeStorageConfiguration OpensearchManagedCluster = new("OPENSEARCH_MANAGED_CLUSTER");

    public static readonly TypeStorageConfiguration S3Vectors = new("S3_VECTORS");

    public TResult Match<TResult>(Func<TResult> onOpensearchServerless,
        Func<TResult> onPinecone,
        Func<TResult> onRedisEnterpriseCloud,
        Func<TResult> onRds,
        Func<TResult> onMongoDbAtlas,
        Func<TResult> onNeptuneAnalytics,
        Func<TResult> onOpensearchManagedCluster,
        Func<TResult> onS3Vectors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpensearchServerless => onOpensearchServerless(),
            _ when this == Pinecone => onPinecone(),
            _ when this == RedisEnterpriseCloud => onRedisEnterpriseCloud(),
            _ when this == Rds => onRds(),
            _ when this == MongoDbAtlas => onMongoDbAtlas(),
            _ when this == NeptuneAnalytics => onNeptuneAnalytics(),
            _ when this == OpensearchManagedCluster => onOpensearchManagedCluster(),
            _ when this == S3Vectors => onS3Vectors(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpensearchServerless,
        Action onPinecone,
        Action onRedisEnterpriseCloud,
        Action onRds,
        Action onMongoDbAtlas,
        Action onNeptuneAnalytics,
        Action onOpensearchManagedCluster,
        Action onS3Vectors,
        Action<string> otherwise)
    {
        if (this == OpensearchServerless) onOpensearchServerless();
        else if (this == Pinecone) onPinecone();
        else if (this == RedisEnterpriseCloud) onRedisEnterpriseCloud();
        else if (this == Rds) onRds();
        else if (this == MongoDbAtlas) onMongoDbAtlas();
        else if (this == NeptuneAnalytics) onNeptuneAnalytics();
        else if (this == OpensearchManagedCluster) onOpensearchManagedCluster();
        else if (this == S3Vectors) onS3Vectors();
        else otherwise(Value);
    }
}
