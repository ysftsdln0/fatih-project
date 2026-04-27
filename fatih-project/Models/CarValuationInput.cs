namespace fatih_project.Models
{
    public sealed class CarValuationInput
    {
        public int ModelYear { get; init; }
        public int Km { get; init; }
        public int Power { get; init; }
        public required string BodyType { get; init; }
        public required string Transmission { get; init; }
        public required string Color { get; init; }
        public int ChangedParts { get; init; }
        public int PaintedParts { get; init; }
        public int Tramer { get; init; }
    }
}
