using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormVehicles : Form
    {
        private DataGridView dgvVehicles;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnSearch, btnRefresh, btnAddVehicle;
        private ComboBox cmbFilter;

        public FormVehicles()
        {
            InitializeComponent();
            SetupModernDesign();
            LoadVehicles();
        }

        private void SetupModernDesign()
        {
            this.Text = "🚗 Транспорттық құралдар базасы";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(34, 197, 94)
            };

            lblTitle = new Label
            {
                Text = "🚗 ТРАНСПОРТТЫҚ ҚҰРАЛДАР",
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
                Location = new Point(1120, 15),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(btnClose);

            // Панель поиска и фильтров
            Panel searchPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.White
            };

            txtSearch = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 20),
                Size = new Size(250, 35),
                PlaceholderText = "🔍 Мемл. нөмірі, модель..."
            };
            txtSearch.TextChanged += (s, e) => LoadVehicles();

            cmbFilter = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(290, 20),
                Size = new Size(180, 35),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilter.Items.AddRange(new object[] { "Барлығы", "Жеңіл көлік", "Жүк көлігі", "Мотоцикл" });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += (s, e) => LoadVehicles();

            btnRefresh = new Button
            {
                Text = "🔄 Жаңарту",
                Font = new Font("Segoe UI", 10),
                Location = new Point(990, 18),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadVehicles();

            btnAddVehicle = new Button
            {
                Text = "➕ Жаңа көлік",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(850, 18),
                Size = new Size(130, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnAddVehicle.FlatAppearance.BorderSize = 0;
            btnAddVehicle.Click += BtnAddVehicle_Click;

            searchPanel.Controls.AddRange(new Control[] { txtSearch, cmbFilter, btnAddVehicle, btnRefresh });

            // Таблица
            dgvVehicles = new DataGridView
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
            dgvVehicles.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgvVehicles.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvVehicles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvVehicles.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvVehicles.CellDoubleClick += (s, e) => EditVehicle();

            // Статистика панель
            Panel statsPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            Label lblStats = new Label
            {
                Text = "📊 Жалпы тіркелген көліктер: 0",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(20, 20),
                AutoSize = true,
                Name = "lblStats"
            };

            statsPanel.Controls.Add(lblStats);

            this.Controls.AddRange(new Control[] { dgvVehicles, statsPanel, searchPanel, headerPanel });
        }

        private void LoadVehicles()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            v.VehicleID as 'ID',
                            v.PlateNumber as 'Мемл. нөмірі',
                            v.Model as 'Модель',
                            v.Color as 'Түсі',
                            v.Year as 'Жылы',
                            d.FullName as 'Иесі',
                            d.IIN as 'ЖСН',
                            d.Phone as 'Телефон'
                        FROM Vehicles v
                        INNER JOIN Drivers d ON v.DriverID = d.DriverID
                        WHERE (v.PlateNumber LIKE @Search OR v.Model LIKE @Search OR d.FullName LIKE @Search)
                        ORDER BY v.PlateNumber";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", $"%{txtSearch.Text}%");
                        
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvVehicles.DataSource = dt;

                        if (dgvVehicles.Columns.Contains("ID"))
                            dgvVehicles.Columns["ID"].Visible = false;

                        // Обновляем статистику
                        var statsLabel = this.Controls.Find("lblStats", true)[0] as Label;
                        statsLabel.Text = $"📊 Жалпы тіркелген көліктер: {dt.Rows.Count}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Деректерді жүктеу қатесі: {ex.Message}", "Қате");
            }
        }

        private void BtnAddVehicle_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Жаңа көлік қосу функциясы әзірленуде", "Ақпарат");
        }

        private void EditVehicle()
        {
            if (dgvVehicles.SelectedRows.Count > 0)
            {
                string plateNumber = dgvVehicles.SelectedRows[0].Cells["Мемл. нөмірі"].Value.ToString();
                MessageBox.Show($"Көлікті өңдеу: {plateNumber}", "Өңдеу");
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1200, 700);
            this.Name = "FormVehicles";
            this.ResumeLayout(false);
        }
    }
}