using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormFines : Form
    {
        private DataGridView dgvFines;
        private TextBox txtSearch;
        private ComboBox cmbStatus, cmbType;
        private DateTimePicker dtpFrom, dtpTo;
        private Button btnRefresh, btnExport;
        private Label lblStats;

        public FormFines()
        {
            InitializeComponent();
            SetupModernDesign();
            LoadFines();
        }

        private void SetupModernDesign()
        {
            this.Text = "📋 Барлық айыппұлдар";
            this.Size = new Size(1400, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(220, 38, 38)
            };

            Label lblTitle = new Label
            {
                Text = "📋 БАРЛЫҚ АЙЫППҰЛДАР",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                AutoSize = true
            };

            Button btnClose = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(50, 50),
                Location = new Point(1320, 15),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(btnClose);

            // Панель управления
            Panel controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 130,
                BackColor = Color.White
            };

            // Первая строка - поиск и основные фильтры
            Label lblSearch = new Label
            {
                Text = "Іздеу:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(80, 17),
                Size = new Size(250, 30),
                PlaceholderText = "Жүргізуші, мемл. нөмірі, орны..."
            };
            txtSearch.TextChanged += (s, e) => LoadFines();

            Label lblStatus = new Label
            {
                Text = "Мәртебесі:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(350, 20),
                AutoSize = true
            };

            cmbStatus = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(450, 17),
                Size = new Size(150, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new object[] { "Барлығы", "Төленбеген", "Төленген", "Өңделуде" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.SelectedIndexChanged += (s, e) => LoadFines();

            Label lblType = new Label
            {
                Text = "Түрі:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(620, 20),
                AutoSize = true
            };

            cmbType = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(670, 17),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbType.Items.AddRange(new object[] { 
                "Барлық түрлер", "Жылдамдық шектен асыру", "Қызыл бағдаршамда өту", 
                "Тұрақтау бұзушылығы", "Қауіпсіздік белбеуі", "Телефонмен сөйлесу" 
            });
            cmbType.SelectedIndex = 0;
            cmbType.SelectedIndexChanged += (s, e) => LoadFines();

            // Вторая строка - даты и кнопки
            Label lblDateFrom = new Label
            {
                Text = "Бастап:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 70),
                AutoSize = true
            };

            dtpFrom = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(90, 67),
                Size = new Size(120, 30),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now.AddMonths(-3)
            };
            dtpFrom.ValueChanged += (s, e) => LoadFines();

            Label lblDateTo = new Label
            {
                Text = "Дейін:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(220, 70),
                AutoSize = true
            };

            dtpTo = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(280, 67),
                Size = new Size(120, 30),
                Format = DateTimePickerFormat.Short
            };
            dtpTo.ValueChanged += (s, e) => LoadFines();

            btnRefresh = new Button
            {
                Text = "🔄 Жаңарту",
                Font = new Font("Segoe UI", 10),
                Location = new Point(1150, 65),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadFines();

            btnExport = new Button
            {
                Text = "📤 Экспорт",
                Font = new Font("Segoe UI", 10),
                Location = new Point(1260, 65),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += BtnExport_Click;

            controlPanel.Controls.AddRange(new Control[] { 
                lblSearch, txtSearch, lblStatus, cmbStatus, lblType, cmbType,
                lblDateFrom, dtpFrom, lblDateTo, dtpTo, btnRefresh, btnExport
            });

            // Статистика
            lblStats = new Label
            {
                Text = "📊 Жалпы: 0 айыппұл | 💰 Сома: 0 ₸ | ✅ Төленген: 0 | ⚠️ Төленбеген: 0",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(248, 250, 252),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };

            // Таблица
            dgvFines = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };
            dgvFines.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgvFines.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFines.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvFines.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            this.Controls.AddRange(new Control[] { dgvFines, lblStats, controlPanel, headerPanel });
        }

        private void LoadFines()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            v.ViolationID as 'ID',
                            FORMAT(v.ViolationDate, 'yyyy-MM-dd HH:mm') as 'Күні',
                            d.FullName as 'Жүргізуші',
                            d.IIN as 'ЖСН',
                            veh.PlateNumber as 'Мемл. нөмірі',
                            v.ViolationType as 'Бұзушылық түрі',
                            v.Location as 'Орны',
                            i.FullName as 'Инспектор',
                            v.FineAmount as 'Айыппұл (₸)',
                            v.Status as 'Мәртебесі'
                        FROM Violations v
                        INNER JOIN Drivers d ON v.DriverID = d.DriverID
                        LEFT JOIN Vehicles veh ON v.VehicleID = veh.VehicleID
                        LEFT JOIN Inspectors i ON v.InspectorID = i.InspectorID
                        WHERE (d.FullName LIKE @Search OR veh.PlateNumber LIKE @Search OR v.Location LIKE @Search OR v.ViolationType LIKE @Search)
                        AND v.ViolationDate BETWEEN @DateFrom AND @DateTo";

                    if (cmbStatus.SelectedIndex > 0)
                        query += " AND v.Status = @Status";

                    if (cmbType.SelectedIndex > 0)
                        query += " AND v.ViolationType = @Type";

                    query += " ORDER BY v.ViolationDate DESC";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", $"%{txtSearch.Text}%");
                        cmd.Parameters.AddWithValue("@DateFrom", dtpFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@DateTo", dtpTo.Value.Date.AddDays(1));

                        if (cmbStatus.SelectedIndex > 0)
                            cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());

                        if (cmbType.SelectedIndex > 0)
                            cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem.ToString());

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvFines.DataSource = dt;

                        if (dgvFines.Columns.Contains("ID"))
                            dgvFines.Columns["ID"].Visible = false;

                        UpdateStatistics(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Айыппұлдарды жүктеу қатесі: {ex.Message}", "Қате");
            }
        }

        private void UpdateStatistics(DataTable dt)
        {
            int totalFines = dt.Rows.Count;
            decimal totalAmount = 0;
            int paidCount = 0;
            int unpaidCount = 0;

            foreach (DataRow row in dt.Rows)
            {
                totalAmount += Convert.ToDecimal(row["Айыппұл (₸)"]);
                if (row["Мәртебесі"].ToString() == "Төленген")
                    paidCount++;
                else
                    unpaidCount++;
            }

            lblStats.Text = $"📊 Жалпы: {totalFines} айыппұл | 💰 Сома: {totalAmount:N0} ₸ | ✅ Төленген: {paidCount} | ⚠️ Төленбеген: {unpaidCount}";
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Excel-ге экспорт функциясы әзірленуде", "Ақпарат");
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1400, 800);
            this.Name = "FormFines";
            this.ResumeLayout(false);
        }
    }
}