namespace fatih_project.Models
{
    public sealed class CarValuationRecord
    {
        public long Id { get; init; }
        public required string CreatedAt { get; init; }
        public int ModelYear { get; init; }
        public int Km { get; init; }
        public int Power { get; init; }
        public required string BodyType { get; init; }
        public required string Transmission { get; init; }
        public required string Color { get; init; }
        public int ChangedParts { get; init; }
        public int PaintedParts { get; init; }
        public int Tramer { get; init; }
        public decimal EstimatedPrice { get; init; }
        public required string BiggestDropReason { get; init; }
        public required string PriceBreakdown { get; init; }
    }
}
