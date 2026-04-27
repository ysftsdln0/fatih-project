using fatih_project.Data;
using fatih_project.Models;

namespace fatih_project
{
    public class RecordsPopupForm : Form
    {
        private readonly CarValuationRepository _repository;
        private readonly DataGridView _grid;
        private readonly Button _btnDeleteSelected;
        private readonly Button _btnDeleteAll;
        private readonly Button _btnTransferSelected;
        private readonly Button _btnRefresh;
        private readonly Label _lblInfo;
        public CarValuationRecord? SelectedRecord { get; private set; }

        public RecordsPopupForm(CarValuationRepository repository)
        {
            _repository = repository;

            Text = "SQLite Kayitlari";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Width = 1200;
            Height = 620;
            BackColor = Color.FromArgb(229, 231, 235);

            _lblInfo = new Label
            {
                Text = "Kayitlar (satir secip Ana Ekrana Aktar ya da Secileni Sil)",
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 41, 55),
                AutoSize = true,
                Location = new Point(20, 16)
            };

            _grid = new DataGridView
            {
                Location = new Point(20, 46),
                Width = 1140,
                Height = 470,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(249, 250, 251),
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false
            };
            _grid.CellDoubleClick += (_, _) => TransferSelectedRecord();

            _btnRefresh = new Button
            {
                Text = "Yenile",
                BackColor = Color.FromArgb(55, 65, 81),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 130,
                Height = 42,
                Location = new Point(20, 530)
            };
            _btnRefresh.FlatAppearance.BorderSize = 0;
            _btnRefresh.Click += (_, _) => LoadRecords();

            _btnDeleteSelected = new Button
            {
                Text = "Secileni Sil",
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 130,
                Height = 42,
                Location = new Point(170, 530)
            };
            _btnDeleteSelected.FlatAppearance.BorderSize = 0;
            _btnDeleteSelected.Click += (_, _) => DeleteSelectedRecord();

            _btnTransferSelected = new Button
            {
                Text = "Ana Ekrana Aktar",
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 170,
                Height = 42,
                Location = new Point(320, 530)
            };
            _btnTransferSelected.FlatAppearance.BorderSize = 0;
            _btnTransferSelected.Click += (_, _) => TransferSelectedRecord();

            _btnDeleteAll = new Button
            {
                Text = "Tumunu Sil",
                BackColor = Color.FromArgb(127, 29, 29),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 130,
                Height = 42,
                Location = new Point(500, 530)
            };
            _btnDeleteAll.FlatAppearance.BorderSize = 0;
            _btnDeleteAll.Click += (_, _) => DeleteAllRecords();

            Controls.Add(_lblInfo);
            Controls.Add(_grid);
            Controls.Add(_btnRefresh);
            Controls.Add(_btnDeleteSelected);
            Controls.Add(_btnTransferSelected);
            Controls.Add(_btnDeleteAll);

            Load += (_, _) => LoadRecords();
        }

        private void LoadRecords()
        {
            var records = _repository.GetRecentRecords(500);
            var table = new System.Data.DataTable();
            table.Columns.Add("Id", typeof(long));
            table.Columns.Add("CreatedAt", typeof(string));
            table.Columns.Add("ModelYear", typeof(int));
            table.Columns.Add("Km", typeof(int));
            table.Columns.Add("Power", typeof(int));
            table.Columns.Add("BodyType", typeof(string));
            table.Columns.Add("Transmission", typeof(string));
            table.Columns.Add("Color", typeof(string));
            table.Columns.Add("ChangedParts", typeof(int));
            table.Columns.Add("PaintedParts", typeof(int));
            table.Columns.Add("Tramer", typeof(int));
            table.Columns.Add("EstimatedPrice", typeof(decimal));
            table.Columns.Add("BiggestDropReason", typeof(string));
            table.Columns.Add("PriceBreakdown", typeof(string));

            foreach (var record in records)
            {
                table.Rows.Add(
                    record.Id,
                    record.CreatedAt,
                    record.ModelYear,
                    record.Km,
                    record.Power,
                    record.BodyType,
                    record.Transmission,
                    record.Color,
                    record.ChangedParts,
                    record.PaintedParts,
                    record.Tramer,
                    record.EstimatedPrice,
                    record.BiggestDropReason,
                    record.PriceBreakdown);
            }

            _grid.DataSource = table;

            if (_grid.Columns.Contains("Id"))
            {
                _grid.Columns["Id"].Width = 60;
            }
            if (_grid.Columns.Contains("BiggestDropReason"))
            {
                _grid.Columns["BiggestDropReason"].FillWeight = 200;
            }
        }

        private void DeleteSelectedRecord()
        {
            if (_grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lutfen silmek icin bir satir secin.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = _grid.SelectedRows[0];
            if (selectedRow.Cells["Id"].Value is null)
            {
                return;
            }

            var id = Convert.ToInt64(selectedRow.Cells["Id"].Value);

            var confirm = MessageBox.Show(
                $"#{id} kaydini silmek istiyor musun?",
                "Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            _repository.DeleteById(id);
            LoadRecords();
        }

        private void TransferSelectedRecord()
        {
            if (_grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lutfen aktarmak icin bir satir secin.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = _grid.SelectedRows[0];
            SelectedRecord = new CarValuationRecord
            {
                Id = Convert.ToInt64(row.Cells["Id"].Value),
                CreatedAt = Convert.ToString(row.Cells["CreatedAt"].Value) ?? string.Empty,
                ModelYear = Convert.ToInt32(row.Cells["ModelYear"].Value),
                Km = Convert.ToInt32(row.Cells["Km"].Value),
                Power = Convert.ToInt32(row.Cells["Power"].Value),
                BodyType = Convert.ToString(row.Cells["BodyType"].Value) ?? string.Empty,
                Transmission = Convert.ToString(row.Cells["Transmission"].Value) ?? string.Empty,
                Color = Convert.ToString(row.Cells["Color"].Value) ?? string.Empty,
                ChangedParts = Convert.ToInt32(row.Cells["ChangedParts"].Value),
                PaintedParts = Convert.ToInt32(row.Cells["PaintedParts"].Value),
                Tramer = Convert.ToInt32(row.Cells["Tramer"].Value),
                EstimatedPrice = Convert.ToDecimal(row.Cells["EstimatedPrice"].Value),
                BiggestDropReason = Convert.ToString(row.Cells["BiggestDropReason"].Value) ?? string.Empty,
                PriceBreakdown = Convert.ToString(row.Cells["PriceBreakdown"].Value) ?? string.Empty
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void DeleteAllRecords()
        {
            var firstConfirm = MessageBox.Show(
                "Tum kayitlari silmek istiyor musun?",
                "Toplu Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (firstConfirm != DialogResult.Yes)
            {
                return;
            }

            var secondConfirm = MessageBox.Show(
                "Bu islem geri alinmaz. Emin misin?",
                "Son Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (secondConfirm != DialogResult.Yes)
            {
                return;
            }

            _repository.DeleteAll();
            LoadRecords();
            MessageBox.Show("Tum kayitlar silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
