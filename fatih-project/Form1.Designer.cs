namespace fatih_project
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlInputs = new Panel();
            lblModelYear = new Label();
            dtpModelYear = new DateTimePicker();
            lblKm = new Label();
            txtKm = new TextBox();
            lblPower = new Label();
            txtPower = new TextBox();
            lblBodyType = new Label();
            cmbBodyType = new ComboBox();
            lblTransmission = new Label();
            cmbTransmission = new ComboBox();
            lblColor = new Label();
            cmbColor = new ComboBox();
            lblChangedParts = new Label();
            txtChangedParts = new TextBox();
            lblPaintedParts = new Label();
            txtPaintedParts = new TextBox();
            lblTramer = new Label();
            txtTramer = new TextBox();
            pnlResult = new Panel();
            lblEstimatedPrice = new Label();
            btnCalculate = new Button();
            txtPriceAnalysis = new TextBox();
            btnShowRecords = new Button();
            pnlInputs.SuspendLayout();
            pnlResult.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitle.Location = new Point(30, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(338, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Arac Fiyat Hesaplama";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(33, 66);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(304, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Bilgileri girin, tahmini fiyati tek tikla gorun";
            // 
            // pnlInputs
            // 
            pnlInputs.BackColor = Color.FromArgb(249, 250, 251);
            pnlInputs.BorderStyle = BorderStyle.FixedSingle;
            pnlInputs.Controls.Add(lblModelYear);
            pnlInputs.Controls.Add(dtpModelYear);
            pnlInputs.Controls.Add(lblKm);
            pnlInputs.Controls.Add(txtKm);
            pnlInputs.Controls.Add(lblPower);
            pnlInputs.Controls.Add(txtPower);
            pnlInputs.Controls.Add(lblBodyType);
            pnlInputs.Controls.Add(cmbBodyType);
            pnlInputs.Controls.Add(lblTransmission);
            pnlInputs.Controls.Add(cmbTransmission);
            pnlInputs.Controls.Add(lblColor);
            pnlInputs.Controls.Add(cmbColor);
            pnlInputs.Controls.Add(lblChangedParts);
            pnlInputs.Controls.Add(txtChangedParts);
            pnlInputs.Controls.Add(lblPaintedParts);
            pnlInputs.Controls.Add(txtPaintedParts);
            pnlInputs.Controls.Add(lblTramer);
            pnlInputs.Controls.Add(txtTramer);
            pnlInputs.Location = new Point(32, 104);
            pnlInputs.Name = "pnlInputs";
            pnlInputs.Size = new Size(420, 430);
            pnlInputs.TabIndex = 2;
            // 
            // lblModelYear
            // 
            lblModelYear.AutoSize = true;
            lblModelYear.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblModelYear.ForeColor = Color.FromArgb(55, 65, 81);
            lblModelYear.Location = new Point(26, 24);
            lblModelYear.Name = "lblModelYear";
            lblModelYear.Size = new Size(68, 20);
            lblModelYear.TabIndex = 0;
            lblModelYear.Text = "Model yili";
            // 
            // dtpModelYear
            // 
            dtpModelYear.CalendarForeColor = Color.FromArgb(31, 41, 55);
            dtpModelYear.CalendarMonthBackground = Color.FromArgb(249, 250, 251);
            dtpModelYear.CalendarTitleBackColor = Color.FromArgb(229, 231, 235);
            dtpModelYear.CalendarTitleForeColor = Color.FromArgb(31, 41, 55);
            dtpModelYear.CalendarTrailingForeColor = Color.FromArgb(156, 163, 175);
            dtpModelYear.CustomFormat = "yyyy";
            dtpModelYear.Format = DateTimePickerFormat.Custom;
            dtpModelYear.Location = new Point(170, 20);
            dtpModelYear.MaxDate = new DateTime(2100, 12, 31, 0, 0, 0, 0);
            dtpModelYear.MinDate = new DateTime(1950, 1, 1, 0, 0, 0, 0);
            dtpModelYear.Name = "dtpModelYear";
            dtpModelYear.Size = new Size(210, 27);
            dtpModelYear.TabIndex = 1;
            dtpModelYear.CalendarFont = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            // 
            // lblKm
            // 
            lblKm.AutoSize = true;
            lblKm.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblKm.ForeColor = Color.FromArgb(55, 65, 81);
            lblKm.Location = new Point(26, 65);
            lblKm.Name = "lblKm";
            lblKm.Size = new Size(29, 20);
            lblKm.TabIndex = 2;
            lblKm.Text = "KM";
            // 
            // txtKm
            // 
            txtKm.Location = new Point(170, 61);
            txtKm.Name = "txtKm";
            txtKm.Size = new Size(210, 27);
            txtKm.TabIndex = 3;
            txtKm.BackColor = Color.FromArgb(243, 244, 246);
            txtKm.BorderStyle = BorderStyle.FixedSingle;
            // 
            // lblPower
            // 
            lblPower.AutoSize = true;
            lblPower.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblPower.ForeColor = Color.FromArgb(55, 65, 81);
            lblPower.Location = new Point(26, 106);
            lblPower.Name = "lblPower";
            lblPower.Size = new Size(65, 20);
            lblPower.TabIndex = 4;
            lblPower.Text = "Guc (HP)";
            // 
            // txtPower
            // 
            txtPower.Location = new Point(170, 102);
            txtPower.Name = "txtPower";
            txtPower.Size = new Size(210, 27);
            txtPower.TabIndex = 5;
            txtPower.BackColor = Color.FromArgb(243, 244, 246);
            txtPower.BorderStyle = BorderStyle.FixedSingle;
            // 
            // lblBodyType
            // 
            lblBodyType.AutoSize = true;
            lblBodyType.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblBodyType.ForeColor = Color.FromArgb(55, 65, 81);
            lblBodyType.Location = new Point(26, 147);
            lblBodyType.Name = "lblBodyType";
            lblBodyType.Size = new Size(63, 20);
            lblBodyType.TabIndex = 6;
            lblBodyType.Text = "Kasa tipi";
            // 
            // cmbBodyType
            // 
            cmbBodyType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBodyType.FlatStyle = FlatStyle.Flat;
            cmbBodyType.FormattingEnabled = true;
            cmbBodyType.Location = new Point(170, 143);
            cmbBodyType.Name = "cmbBodyType";
            cmbBodyType.Size = new Size(210, 28);
            cmbBodyType.TabIndex = 7;
            cmbBodyType.BackColor = Color.FromArgb(243, 244, 246);
            // 
            // lblTransmission
            // 
            lblTransmission.AutoSize = true;
            lblTransmission.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblTransmission.ForeColor = Color.FromArgb(55, 65, 81);
            lblTransmission.Location = new Point(26, 188);
            lblTransmission.Name = "lblTransmission";
            lblTransmission.Size = new Size(43, 20);
            lblTransmission.TabIndex = 8;
            lblTransmission.Text = "Vites";
            // 
            // cmbTransmission
            // 
            cmbTransmission.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTransmission.FlatStyle = FlatStyle.Flat;
            cmbTransmission.FormattingEnabled = true;
            cmbTransmission.Location = new Point(170, 184);
            cmbTransmission.Name = "cmbTransmission";
            cmbTransmission.Size = new Size(210, 28);
            cmbTransmission.TabIndex = 9;
            cmbTransmission.BackColor = Color.FromArgb(243, 244, 246);
            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblColor.ForeColor = Color.FromArgb(55, 65, 81);
            lblColor.Location = new Point(26, 229);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(39, 20);
            lblColor.TabIndex = 10;
            lblColor.Text = "Renk";
            // 
            // cmbColor
            // 
            cmbColor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbColor.FlatStyle = FlatStyle.Flat;
            cmbColor.FormattingEnabled = true;
            cmbColor.Location = new Point(170, 225);
            cmbColor.Name = "cmbColor";
            cmbColor.Size = new Size(210, 28);
            cmbColor.TabIndex = 11;
            cmbColor.BackColor = Color.FromArgb(243, 244, 246);
            // 
            // lblChangedParts
            // 
            lblChangedParts.AutoSize = true;
            lblChangedParts.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblChangedParts.ForeColor = Color.FromArgb(55, 65, 81);
            lblChangedParts.Location = new Point(26, 270);
            lblChangedParts.Name = "lblChangedParts";
            lblChangedParts.Size = new Size(96, 20);
            lblChangedParts.TabIndex = 12;
            lblChangedParts.Text = "Degisen parca";
            // 
            // txtChangedParts
            // 
            txtChangedParts.Location = new Point(170, 266);
            txtChangedParts.Name = "txtChangedParts";
            txtChangedParts.Size = new Size(210, 27);
            txtChangedParts.TabIndex = 13;
            txtChangedParts.BackColor = Color.FromArgb(243, 244, 246);
            txtChangedParts.BorderStyle = BorderStyle.FixedSingle;
            // 
            // lblPaintedParts
            // 
            lblPaintedParts.AutoSize = true;
            lblPaintedParts.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblPaintedParts.ForeColor = Color.FromArgb(55, 65, 81);
            lblPaintedParts.Location = new Point(26, 311);
            lblPaintedParts.Name = "lblPaintedParts";
            lblPaintedParts.Size = new Size(84, 20);
            lblPaintedParts.TabIndex = 14;
            lblPaintedParts.Text = "Boya parca";
            // 
            // txtPaintedParts
            // 
            txtPaintedParts.Location = new Point(170, 307);
            txtPaintedParts.Name = "txtPaintedParts";
            txtPaintedParts.Size = new Size(210, 27);
            txtPaintedParts.TabIndex = 15;
            txtPaintedParts.BackColor = Color.FromArgb(243, 244, 246);
            txtPaintedParts.BorderStyle = BorderStyle.FixedSingle;
            // 
            // lblTramer
            // 
            lblTramer.AutoSize = true;
            lblTramer.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblTramer.ForeColor = Color.FromArgb(55, 65, 81);
            lblTramer.Location = new Point(26, 352);
            lblTramer.Name = "lblTramer";
            lblTramer.Size = new Size(56, 20);
            lblTramer.TabIndex = 16;
            lblTramer.Text = "Tramer";
            // 
            // txtTramer
            // 
            txtTramer.Location = new Point(170, 348);
            txtTramer.Name = "txtTramer";
            txtTramer.Size = new Size(210, 27);
            txtTramer.TabIndex = 17;
            txtTramer.BackColor = Color.FromArgb(243, 244, 246);
            txtTramer.BorderStyle = BorderStyle.FixedSingle;
            // 
            // pnlResult
            // 
            pnlResult.BackColor = Color.FromArgb(249, 250, 251);
            pnlResult.BorderStyle = BorderStyle.FixedSingle;
            pnlResult.Controls.Add(lblEstimatedPrice);
            pnlResult.Controls.Add(btnCalculate);
            pnlResult.Controls.Add(txtPriceAnalysis);
            pnlResult.Controls.Add(btnShowRecords);
            pnlResult.Location = new Point(480, 104);
            pnlResult.Name = "pnlResult";
            pnlResult.Size = new Size(360, 430);
            pnlResult.TabIndex = 3;
            // 
            // lblEstimatedPrice
            // 
            lblEstimatedPrice.AutoSize = true;
            lblEstimatedPrice.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblEstimatedPrice.ForeColor = Color.FromArgb(31, 41, 55);
            lblEstimatedPrice.Location = new Point(25, 58);
            lblEstimatedPrice.Name = "lblEstimatedPrice";
            lblEstimatedPrice.Size = new Size(291, 37);
            lblEstimatedPrice.TabIndex = 18;
            lblEstimatedPrice.Text = "Tahmini Satis Fiyati: 0 TL";
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(55, 65, 81);
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(25, 128);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(148, 52);
            btnCalculate.TabIndex = 19;
            btnCalculate.Text = "Fiyat Hesapla";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtPriceAnalysis
            // 
            txtPriceAnalysis.BackColor = Color.FromArgb(243, 244, 246);
            txtPriceAnalysis.BorderStyle = BorderStyle.FixedSingle;
            txtPriceAnalysis.ForeColor = Color.FromArgb(55, 65, 81);
            txtPriceAnalysis.Location = new Point(25, 198);
            txtPriceAnalysis.Multiline = true;
            txtPriceAnalysis.Name = "txtPriceAnalysis";
            txtPriceAnalysis.ReadOnly = true;
            txtPriceAnalysis.ScrollBars = ScrollBars.Vertical;
            txtPriceAnalysis.Size = new Size(306, 208);
            txtPriceAnalysis.TabIndex = 20;
            // 
            // btnShowRecords
            // 
            btnShowRecords.BackColor = Color.FromArgb(75, 85, 99);
            btnShowRecords.FlatAppearance.BorderSize = 0;
            btnShowRecords.FlatStyle = FlatStyle.Flat;
            btnShowRecords.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnShowRecords.ForeColor = Color.White;
            btnShowRecords.Location = new Point(183, 128);
            btnShowRecords.Name = "btnShowRecords";
            btnShowRecords.Size = new Size(148, 52);
            btnShowRecords.TabIndex = 21;
            btnShowRecords.Text = "Kayitlari Goster";
            btnShowRecords.UseVisualStyleBackColor = false;
            btnShowRecords.Click += btnShowRecords_Click;
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = Color.FromArgb(229, 231, 235);
            ClientSize = new Size(880, 570);
            Controls.Add(pnlResult);
            Controls.Add(pnlInputs);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Araç Fiyat Hesaplama";
            Load += Form1_Load;
            pnlInputs.ResumeLayout(false);
            pnlInputs.PerformLayout();
            pnlResult.ResumeLayout(false);
            pnlResult.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlInputs;
        private Label lblModelYear;
        private DateTimePicker dtpModelYear;
        private Label lblKm;
        private TextBox txtKm;
        private Label lblPower;
        private TextBox txtPower;
        private Label lblBodyType;
        private ComboBox cmbBodyType;
        private Label lblTransmission;
        private ComboBox cmbTransmission;
        private Label lblColor;
        private ComboBox cmbColor;
        private Label lblChangedParts;
        private TextBox txtChangedParts;
        private Label lblPaintedParts;
        private TextBox txtPaintedParts;
        private Label lblTramer;
        private TextBox txtTramer;
        private Panel pnlResult;
        private Label lblEstimatedPrice;
        private Button btnCalculate;
        private TextBox txtPriceAnalysis;
        private Button btnShowRecords;
    }
}
