using fatih_project.Models;
using fatih_project.Services;

namespace fatih_project.Forms;

public partial class AdminForm : Form
{
    private readonly StationService _stations = new();
    private readonly ReportService _reports = new();
    private readonly Data.UserRepository _users = new();

    public AdminForm()
    {
        InitializeComponent();
    }

    private void AdminForm_Load(object sender, EventArgs e)
    {
        lblAdminWelcome.Text = $"Admin: {Session.CurrentUser!.Name}";
        try { LoadStationManagement(); }
        catch (Exception ex) { MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void tabAdmin_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            switch (tabAdmin.SelectedIndex)
            {
                case 0: LoadStationManagement(); break;
                case 1: LoadUsers(); break;
                case 2: break; // rapor kullanıcı butona basar
                case 3: LoadStats(); break;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── İstasyon Yönetimi ──────────────────────────────────────────────
    private void LoadStationManagement()
    {
        dgvAdminStations.DataSource = _stations.GetAll().Select(s => new
        {
            s.StationID, s.StationName, s.Location, s.ChargerType,
            s.TotalSlots, s.AvailableSlots, s.PricePerKWh,
            Fiyat = $"{s.PricePerKWh:N2} ₺/kWh"
        }).ToList();
    }

    private void dgvAdminStations_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvAdminStations.CurrentRow == null) return;
        var row = dgvAdminStations.CurrentRow;
        txtAdminStationName.Text = row.Cells["StationName"].Value?.ToString();
        txtAdminLocation.Text = row.Cells["Location"].Value?.ToString();
        cmbAdminChargerType.Text = row.Cells["ChargerType"].Value?.ToString();
        numAdminSlots.Value = Convert.ToInt32(row.Cells["TotalSlots"].Value);
        numAdminPrice.Value = Convert.ToDecimal(row.Cells["PricePerKWh"].Value);
    }

    private void btnAdminAdd_Click(object sender, EventArgs e)
    {
        try
        {
            if (!ValidateStationForm(out var station)) return;
            _stations.Add(station);
            LoadStationManagement();
            ClearStationForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAdminUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            if (dgvAdminStations.CurrentRow?.Cells["StationID"].Value is not int sid) return;
            if (!ValidateStationForm(out var station)) return;
            station.StationID = sid;
            _stations.Update(station);
            LoadStationManagement();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAdminDelete_Click(object sender, EventArgs e)
    {
        try
        {
            if (dgvAdminStations.CurrentRow?.Cells["StationID"].Value is not int sid) return;
            var confirm = MessageBox.Show("İstasyonu sil?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            _stations.Delete(sid);
            LoadStationManagement();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool ValidateStationForm(out Station station)
    {
        station = new Station();
        if (string.IsNullOrWhiteSpace(txtAdminStationName.Text) ||
            string.IsNullOrWhiteSpace(txtAdminLocation.Text))
        {
            MessageBox.Show("İstasyon adı ve konumu girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        station.StationName = txtAdminStationName.Text.Trim();
        station.Location = txtAdminLocation.Text.Trim();
        station.ChargerType = cmbAdminChargerType.Text;
        station.TotalSlots = (int)numAdminSlots.Value;
        station.PricePerKWh = numAdminPrice.Value;
        return true;
    }

    private void ClearStationForm()
    {
        txtAdminStationName.Clear(); txtAdminLocation.Clear();
        cmbAdminChargerType.SelectedIndex = 0;
        numAdminSlots.Value = 1; numAdminPrice.Value = 3;
    }

    // ── Kullanıcılar ───────────────────────────────────────────────────
    private void LoadUsers()
    {
        dgvUsers.DataSource = _users.GetAll().Select(u => new
        {
            u.UserID, u.Name, u.Email, u.PhoneNumber, u.Role
        }).ToList();
    }

    // ── Gelir Raporu ───────────────────────────────────────────────────
    private void btnGenerateRevenue_Click(object sender, EventArgs e)
    {
        try
        {
            var report = _reports.GetRevenue(dtpRevenueStart.Value.Date, dtpRevenueEnd.Value.Date.AddDays(1));
            dgvRevenue.DataSource = report.Select(r => new
            {
                İstasyon = r.StationName,
                ToplamÖdeme = r.TotalPayments,
                ToplamGelir = $"{r.TotalRevenue:N2} ₺"
            }).ToList();
            lblTotalRevenue.Text = $"Toplam Gelir: {report.Sum(r => r.TotalRevenue):N2} ₺";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── İstatistikler ──────────────────────────────────────────────────
    private void LoadStats()
    {
        dgvStats.DataSource = _reports.GetStationStats();
    }

    private void btnAdminLogout_Click(object sender, EventArgs e)
    {
        Session.RestartApp = true;
        Close();
    }
}
