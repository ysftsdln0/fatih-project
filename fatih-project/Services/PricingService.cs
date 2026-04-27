using fatih_project.Models;

namespace fatih_project.Services
{
    public sealed class PricingService
    {
        public PriceCalculationResult Calculate(CarValuationInput input)
        {
            var currentYear = DateTime.Now.Year;
            var age = Math.Max(0, currentYear - input.ModelYear);
            var impacts = new List<PriceImpact>();

            decimal price = 1000000m;
            impacts.Add(new PriceImpact { Description = "Baslangic degeri", Delta = 1000000m });

            var powerBoost = input.Power * 1200m;
            price += powerBoost;
            impacts.Add(new PriceImpact { Description = "Motor gucu etkisi", Delta = powerBoost });

            var kmDrop = -(input.Km * 2.4m);
            price += kmDrop;
            impacts.Add(new PriceImpact { Description = "KM dususu", Delta = kmDrop });

            var ageDrop = -(age * 40000m);
            price += ageDrop;
            impacts.Add(new PriceImpact { Description = "Yas etkisi", Delta = ageDrop });

            var changedDrop = -(input.ChangedParts * 25000m);
            price += changedDrop;
            impacts.Add(new PriceImpact { Description = "Degisen parca etkisi", Delta = changedDrop });

            var paintedDrop = -(input.PaintedParts * 12000m);
            price += paintedDrop;
            impacts.Add(new PriceImpact { Description = "Boya parca etkisi", Delta = paintedDrop });

            var tramerDrop = -(input.Tramer * 1.2m);
            price += tramerDrop;
            impacts.Add(new PriceImpact { Description = "Tramer etkisi", Delta = tramerDrop });

            var bodyMultiplier = input.BodyType switch
            {
                "SUV" => 1.14m,
                "Pickup" => 1.08m,
                "Cabrio" => 1.10m,
                "Coupe" => 1.07m,
                "Minivan" => 0.96m,
                "Panelvan" => 0.93m,
                _ => 1m
            };

            var beforeBody = price;
            price *= bodyMultiplier;
            impacts.Add(new PriceImpact
            {
                Description = $"Kasa tipi carpani ({input.BodyType})",
                Delta = price - beforeBody
            });

            if (input.Transmission == "Otomatik")
            {
                var beforeTransmission = price;
                price *= 1.05m;
                impacts.Add(new PriceImpact
                {
                    Description = "Vites etkisi (Otomatik)",
                    Delta = price - beforeTransmission
                });
            }
            else if (input.Transmission == "Yari Otomatik")
            {
                var beforeTransmission = price;
                price *= 1.02m;
                impacts.Add(new PriceImpact
                {
                    Description = "Vites etkisi (Yari Otomatik)",
                    Delta = price - beforeTransmission
                });
            }

            var popularColors = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Beyaz", "Siyah", "Gri", "Lacivert"
            };
            if (popularColors.Contains(input.Color))
            {
                var beforeColor = price;
                price *= 1.01m;
                impacts.Add(new PriceImpact
                {
                    Description = $"Renk etkisi ({input.Color})",
                    Delta = price - beforeColor
                });
            }

            var clamped = Math.Max(150000m, decimal.Round(price, 2));
            if (clamped != price)
            {
                impacts.Add(new PriceImpact
                {
                    Description = "Minimum fiyat siniri uygulandi",
                    Delta = clamped - price
                });
            }

            var biggestDrop = impacts
                .Where(x => x.Delta < 0)
                .OrderBy(x => x.Delta)
                .FirstOrDefault();

            var biggestDropReason = biggestDrop is null
                ? "Fiyati dusuren belirgin bir kalem yok."
                : $"{biggestDrop.Description} fiyati en cok dusurdu ({biggestDrop.Delta:N2} TL).";

            var analysisLines = impacts
                .Where(x => x.Delta != 0)
                .Select(x => $"{(x.Delta >= 0 ? "+" : "-")} {x.Description}: {Math.Abs(x.Delta):N2} TL")
                .ToList();

            analysisLines.Add(string.Empty);
            analysisLines.Add($"Sonuc: {clamped:N2} TL");
            analysisLines.Add(biggestDropReason);

            return new PriceCalculationResult
            {
                EstimatedPrice = clamped,
                PriceBreakdown = string.Join(Environment.NewLine, analysisLines),
                BiggestDropReason = biggestDropReason
            };
        }
    }
}
