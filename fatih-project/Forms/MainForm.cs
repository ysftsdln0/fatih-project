using fatih_project.Models;
using fatih_project.Services;
using fatih_project.Data;

namespace fatih_project.Forms;

public partial class MainForm : Form
{
    private readonly StationService _stations = new();
    private readonly ReservationService _reservations = new();
    private readonly VehicleRepository _vehicles = new();

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        lblWelcome.Text = $"Hoş geldiniz, {Session.CurrentUser!.Name}!";
        LoadDashboard();
    }

    private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (tabMain.SelectedIndex)
        {
            case 0: LoadDashboard(); break;
            case 1: LoadStations(); break;
            case 2: LoadReservationTab(); break;
            case 3: LoadVehicles(); break;
            case 4: LoadHistory(); break;
            case 5: LoadPayments(); break;
        }
    }

    // ── Dashboard ──────────────────────────────────────────────────────
    private void LoadDashboard()
    {
        var reservations = _reservations.GetUserReservations(Session.CurrentUser!.UserID);
        var active = reservations.Where(r => r.Status is "pending" or "active").ToList();
        dgvDashboard.DataSource = active.Select(r => new
        {
            r.ReservationID,
            İstasyon = r.StationName,
            Tarih = r.ReservationDate.ToString("dd.MM.yyyy HH:mm"),
            Durum = r.Status
        }).ToList();

        var payments = _reservations.GetUserPayments(Session.CurrentUser.UserID);
        lblTotalSpent.Text = $"Toplam Harcama: {payments.Sum(p => p.Amount):N2} ₺";
    }

    // ── İstasyonlar ────────────────────────────────────────────────────
    private void LoadStations(string? filterType = null)
    {
        var list = filterType == null || filterType == "Tümü"
            ? _stations.GetAll()
            : _stations.GetByChargerType(filterType);

        dgvStations.DataSource = list.Select(s => new
        {
            s.StationID,
            s.StationName,
            s.Location,
            s.ChargerType,
            Müsait = $"{s.AvailableSlots}/{s.TotalSlots}",
            Fiyat = $"{s.PricePerKWh:N2} ₺/kWh"
        }).ToList();
    }

    private void btnFilterStations_Click(object sender, EventArgs e)
    {
        LoadStations(cmbChargerFilter.SelectedItem?.ToString());
    }

    // ── Rezervasyon ────────────────────────────────────────────────────
    private void LoadReservationTab()
    {
        var available = _stations.GetAvailable();
        cmbReservationStation.DataSource = available;
        cmbReservationStation.DisplayMember = "StationName";
        cmbReservationStation.ValueMember = "StationID";
        LoadMyReservations();
    }

    private void LoadMyReservations()
    {
        var list = _reservations.GetUserReservations(Session.CurrentUser!.UserID);
        dgvReservations.DataSource = list.Select(r => new
        {
            r.ReservationID,
            İstasyon = r.StationName,
            Tarih = r.ReservationDate.ToString("dd.MM.yyyy HH:mm"),
            Durum = r.Status
        }).ToList();
    }

    private void btnReserve_Click(object sender, EventArgs e)
    {
        if (cmbReservationStation.SelectedItem is not Station station)
        {
            MessageBox.Show("İstasyon seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var (success, error) = _reservations.CreateReservation(
            Session.CurrentUser!.UserID, station.StationID, dtpReservation.Value);

        if (!success)
        {
            MessageBox.Show($"Rezervasyon başarısız: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show("Rezervasyon oluşturuldu!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadReservationTab();
    }

    private void btnCancelReservation_Click(object sender, EventArgs e)
    {
        if (dgvReservations.CurrentRow?.Cells["ReservationID"].Value is not int resId)
            return;

        var confirm = MessageBox.Show("Rezervasyonu iptal et?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        _reservations.CancelReservation(resId);
        LoadMyReservations();
    }

    // ── Araçlarım ──────────────────────────────────────────────────────
    private void LoadVehicles()
    {
        dgvVehicles.DataSource = _vehicles.GetByUser(Session.CurrentUser!.UserID)
            .Select(v => new { v.VehicleID, v.Brand, v.Model, Batarya = $"{v.BatteryCapacity} kWh" })
            .ToList();
    }

    private void btnAddVehicle_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBrand.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
        {
            MessageBox.Show("Marka ve model girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!decimal.TryParse(txtBattery.Text, out var cap) || cap <= 0)
        {
            MessageBox.Show("Geçerli batarya kapasitesi girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _vehicles.Insert(new Vehicle
        {
            UserID = Session.CurrentUser!.UserID,
            Brand = txtBrand.Text.Trim(),
            Model = txtModel.Text.Trim(),
            BatteryCapacity = cap
        });

        txtBrand.Clear(); txtModel.Clear(); txtBattery.Clear();
        LoadVehicles();
    }

    private void btnDeleteVehicle_Click(object sender, EventArgs e)
    {
        if (dgvVehicles.CurrentRow?.Cells["VehicleID"].Value is not int vid) return;
        var confirm = MessageBox.Show("Aracı sil?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;
        _vehicles.Delete(vid);
        LoadVehicles();
    }

    // ── Şarj Geçmişi ───────────────────────────────────────────────────
    private void LoadHistory()
    {
        var history = _reservations.GetUserHistory(Session.CurrentUser!.UserID);
        dgvHistory.DataSource = history.Select(h => new
        {
            h.SessionID,
            İstasyon = h.StationName,
            Başlangıç = h.StartTime.ToString("dd.MM.yyyy HH:mm"),
            Bitiş = h.EndTime?.ToString("dd.MM.yyyy HH:mm") ?? "-",
            Enerji = $"{h.EnergyConsumed:N2} kWh",
            Maliyet = $"{h.TotalCost:N2} ₺"
        }).ToList();

        lblTotalEnergy.Text = $"Toplam Enerji: {history.Sum(h => h.EnergyConsumed):N2} kWh";
        lblTotalCost.Text = $"Toplam Maliyet: {history.Sum(h => h.TotalCost):N2} ₺";
    }

    // ── Ödemeler ───────────────────────────────────────────────────────
    private void LoadPayments()
    {
        var payments = _reservations.GetUserPayments(Session.CurrentUser!.UserID);
        dgvPayments.DataSource = payments.Select(p => new
        {
            p.PaymentID,
            p.SessionID,
            Tutar = $"{p.Amount:N2} ₺",
            Tarih = p.PaymentDate.ToString("dd.MM.yyyy HH:mm"),
            Yöntem = p.PaymentMethod
        }).ToList();
    }

    private void btnPay_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtSessionId.Text, out var sessionId) || sessionId <= 0)
        {
            MessageBox.Show("Geçerli Oturum ID girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!decimal.TryParse(txtAmount.Text, out var amount) || amount <= 0)
        {
            MessageBox.Show("Geçerli tutar girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var method = cmbPaymentMethod.SelectedItem?.ToString() ?? "Kredi Kartı";
        var (success, error) = _reservations.ProcessPayment(sessionId, amount, method);

        if (!success)
        {
            MessageBox.Show($"Ödeme başarısız: {error}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show("Ödeme başarılı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        txtSessionId.Clear(); txtAmount.Clear();
        LoadPayments();
    }

    // ── Logout ─────────────────────────────────────────────────────────
    private void btnLogout_Click(object sender, EventArgs e)
    {
        Session.RestartApp = true;
        Close();
    }
}
