namespace fatih_project.Models
{
    public sealed class PriceCalculationResult
    {
        public decimal EstimatedPrice { get; init; }
        public required string PriceBreakdown { get; init; }
        public required string BiggestDropReason { get; init; }
    }
}
