using fatih_project.Data;
using fatih_project.Models;
using fatih_project.Services;

namespace fatih_project
{
    public partial class Form1 : Form
    {
        private readonly string _dbPath = Path.Combine(AppContext.BaseDirectory, "car_valuations.db");
        private readonly PricingService _pricingService;
        private readonly CarValuationRepository _repository;

        public Form1()
        {
            InitializeComponent();
            _pricingService = new PricingService();
            _repository = new CarValuationRepository(_dbPath);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeSelections();
            _repository.InitializeDatabase();
            SetDefaultValues();
        }

        private void InitializeSelections()
        {
            cmbBodyType.Items.AddRange(
            [
                "Sedan",
                "Hatchback",
                "SUV",
                "Crossover",
                "Coupe",
                "Cabrio",
                "Station Wagon",
                "Pickup",
                "Minivan",
                "Roadster",
                "Liftback",
                "Panelvan",
                "Microcar"
            ]);

            cmbTransmission.Items.AddRange(["Otomatik", "Manuel", "Yari Otomatik"]);

            cmbColor.Items.AddRange(
            [
                "Beyaz",
                "Siyah",
                "Gri",
                "Gumus",
                "Kirmizi",
                "Mavi",
                "Yesil",
                "Sari",
                "Turuncu",
                "Kahverengi",
                "Mor",
                "Pembe",
                "Lacivert",
                "Bej"
            ]);
        }

        private void SetDefaultValues()
        {
            dtpModelYear.Value = new DateTime(Math.Min(DateTime.Now.Year, 2024), 1, 1);
            txtKm.Text = "50000";
            txtPower.Text = "350";
            txtChangedParts.Text = "0";
            txtPaintedParts.Text = "1";
            txtTramer.Text = "0";

            cmbBodyType.SelectedItem = "Sedan";
            cmbTransmission.SelectedItem = "Otomatik";
            cmbColor.SelectedItem = "Beyaz";

            lblEstimatedPrice.Text = "Tahmini Satis Fiyati: 0 TL";
            txtPriceAnalysis.Text = "Fiyat etkileri burada listelenecek.";
        }

        private void btnCalculate_Click(object? sender, EventArgs e)
        {
            if (!TryCreateInput(out var input))
            {
                return;
            }

            var result = _pricingService.Calculate(input);
            UpdateResultArea(result);
            _repository.Save(input, result);
        }

        private void btnShowRecords_Click(object? sender, EventArgs e)
        {
            using var popup = new RecordsPopupForm(_repository);
            var result = popup.ShowDialog(this);
            if (result != DialogResult.OK || popup.SelectedRecord is null)
            {
                return;
            }

            var record = popup.SelectedRecord;
            ApplyRecordToForm(record);
        }

        private void ApplyRecordToForm(CarValuationRecord record)
        {
            dtpModelYear.Value = new DateTime(Math.Clamp(record.ModelYear, 1950, 2100), 1, 1);
            txtKm.Text = record.Km.ToString();
            txtPower.Text = record.Power.ToString();
            txtChangedParts.Text = record.ChangedParts.ToString();
            txtPaintedParts.Text = record.PaintedParts.ToString();
            txtTramer.Text = record.Tramer.ToString();

            SelectComboValue(cmbBodyType, record.BodyType);
            SelectComboValue(cmbTransmission, record.Transmission);
            SelectComboValue(cmbColor, record.Color);

            lblEstimatedPrice.Text = $"Tahmini Satis Fiyati: {record.EstimatedPrice:N2} TL";
            txtPriceAnalysis.Text = record.PriceBreakdown;
        }

        private void UpdateResultArea(PriceCalculationResult result)
        {
            lblEstimatedPrice.Text = $"Tahmini Satis Fiyati: {result.EstimatedPrice:N2} TL";
            txtPriceAnalysis.Text = result.PriceBreakdown;
        }

        private bool TryCreateInput(out CarValuationInput input)
        {
            input = new CarValuationInput
            {
                ModelYear = dtpModelYear.Value.Year,
                BodyType = cmbBodyType.SelectedItem?.ToString() ?? string.Empty,
                Transmission = cmbTransmission.SelectedItem?.ToString() ?? string.Empty,
                Color = cmbColor.SelectedItem?.ToString() ?? string.Empty,
                Km = 0,
                Power = 0,
                ChangedParts = 0,
                PaintedParts = 0,
                Tramer = 0
            };

            if (string.IsNullOrWhiteSpace(input.BodyType) ||
                string.IsNullOrWhiteSpace(input.Transmission) ||
                string.IsNullOrWhiteSpace(input.Color))
            {
                MessageBox.Show("Lutfen kasa tipi, vites ve renk seciniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtKm.Text, out var km) ||
                !int.TryParse(txtPower.Text, out var power) ||
                !int.TryParse(txtChangedParts.Text, out var changedParts) ||
                !int.TryParse(txtPaintedParts.Text, out var paintedParts) ||
                !int.TryParse(txtTramer.Text, out var tramer))
            {
                MessageBox.Show("Sayisal alanlar icin gecerli bir deger giriniz.", "Hatali Giris", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (km < 0 || power <= 0 || changedParts < 0 || paintedParts < 0 || tramer < 0)
            {
                MessageBox.Show("Negatif deger giremezsiniz.", "Hatali Giris", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            input = new CarValuationInput
            {
                ModelYear = input.ModelYear,
                Km = km,
                Power = power,
                BodyType = input.BodyType,
                Transmission = input.Transmission,
                Color = input.Color,
                ChangedParts = changedParts,
                PaintedParts = paintedParts,
                Tramer = tramer
            };
            return true;
        }

        private static void SelectComboValue(ComboBox comboBox, string value)
        {
            var index = comboBox.FindStringExact(value);
            if (index >= 0)
            {
                comboBox.SelectedIndex = index;
            }
        }
    }
}
