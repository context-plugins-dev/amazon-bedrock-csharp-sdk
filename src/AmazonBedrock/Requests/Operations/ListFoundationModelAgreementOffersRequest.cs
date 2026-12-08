using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListFoundationModelAgreementOffers operation.
/// </summary>
public sealed record ListFoundationModelAgreementOffersRequest
{
    /// <summary>
    /// Model Id of the foundation model.
    /// </summary>
    public required string ModelId { get; init; }

    /// <summary>
    /// Type of offer associated with the model.
    /// </summary>
    public OfferType? OfferType { get; init; }
}
