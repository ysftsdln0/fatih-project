namespace fatih_project.Models
{
    public sealed class PriceImpact
    {
        public required string Description { get; init; }
        public required decimal Delta { get; init; }
    }
}
