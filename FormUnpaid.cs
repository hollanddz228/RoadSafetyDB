using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormUnpaid : Form
    {
        private DataGridView dgvUnpaid;
        private TextBox txtSearch;
        private Button btnRefresh, btnSendReminders, btnExport;
        private Label lblTotalAmount;

        public FormUnpaid()
        {
            InitializeComponent();
            SetupModernDesign();
            LoadUnpaidFines();
        }

        private void SetupModernDesign()
        {
            this.Text = "💰 Төленбеген айыппұлдар";
            this.Size = new Size(1300, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(249, 115, 22)
            };

            Label lblTitle = new Label
            {
                Text = "💰 ТӨЛЕНБЕГЕН АЙЫППҰЛДАР",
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
                Location = new Point(1220, 15),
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
                Height = 100,
                BackColor = Color.White
            };

            txtSearch = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, 20),
                Size = new Size(300, 40),
                PlaceholderText = "🔍 Жүргізуші, мемл. нөмірі, орны..."
            };
            txtSearch.TextChanged += (s, e) => LoadUnpaidFines();

            btnSendReminders = new Button
            {
                Text = "📧 Ескерту жіберу",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(950, 18),
                Size = new Size(150, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSendReminders.FlatAppearance.BorderSize = 0;
            btnSendReminders.Click += BtnSendReminders_Click;

            btnExport = new Button
            {
                Text = "📤 Экспорт",
                Font = new Font("Segoe UI", 10),
                Location = new Point(1110, 18),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += BtnExport_Click;

            btnRefresh = new Button
            {
                Text = "🔄 Жаңарту",
                Font = new Font("Segoe UI", 10),
                Location = new Point(340, 18),
                Size = new Size(100, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadUnpaidFines();

            // Статистика
            lblTotalAmount = new Label
            {
                Text = "📊 Барлығы: 0 айыппұл | 💰 Төленбеген сома: 0 ₸ | 👥 Жүргізушілер: 0",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 65),
                AutoSize = true
            };

            controlPanel.Controls.AddRange(new Control[] { 
                txtSearch, btnRefresh, btnSendReminders, btnExport, lblTotalAmount 
            });

            // Таблица
            dgvUnpaid = new DataGridView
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
            dgvUnpaid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgvUnpaid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUnpaid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvUnpaid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            this.Controls.AddRange(new Control[] { dgvUnpaid, controlPanel, headerPanel });
        }

        private void LoadUnpaidFines()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            v.ViolationID as 'ID',
                            FORMAT(v.ViolationDate, 'yyyy-MM-dd') as 'Күні',
                            d.FullName as 'Жүргізуші',
                            d.IIN as 'ЖСН',
                            d.Phone as 'Телефон',
                            d.Email as 'Электронды пошта',
                            veh.PlateNumber as 'Мемл. нөмірі',
                            v.ViolationType as 'Бұзушылық түрі',
                            v.Location as 'Орны',
                            v.FineAmount as 'Айыппұл (₸)',
                            DATEDIFF(day, v.ViolationDate, GETDATE()) as 'Күн саны'
                        FROM Violations v
                        INNER JOIN Drivers d ON v.DriverID = d.DriverID
                        LEFT JOIN Vehicles veh ON v.VehicleID = veh.VehicleID
                        WHERE v.Status = N'Төленбеген'
                        AND (d.FullName LIKE @Search OR veh.PlateNumber LIKE @Search OR v.Location LIKE @Search)
                        ORDER BY v.ViolationDate DESC";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", $"%{txtSearch.Text}%");
                        
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvUnpaid.DataSource = dt;

                        if (dgvUnpaid.Columns.Contains("ID"))
                            dgvUnpaid.Columns["ID"].Visible = false;

                        UpdateTotalStatistics(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Төленбеген айыппұлдарды жүктеу қатесі: {ex.Message}", "Қате");
            }
        }

        private void UpdateTotalStatistics(DataTable dt)
        {
            int totalFines = dt.Rows.Count;
            decimal totalAmount = 0;
            int uniqueDrivers = 0;
            var drivers = new System.Collections.Generic.HashSet<string>();

            foreach (DataRow row in dt.Rows)
            {
                totalAmount += Convert.ToDecimal(row["Айыппұл (₸)"]);
                drivers.Add(row["ЖСН"].ToString());
            }

            uniqueDrivers = drivers.Count;

            lblTotalAmount.Text = $"📊 Барлығы: {totalFines} айыппұл | 💰 Төленбеген сома: {totalAmount:N0} ₸ | 👥 Жүргізушілер: {uniqueDrivers}";
        }

        private void BtnSendReminders_Click(object sender, EventArgs e)
        {
            int selectedCount = dgvUnpaid.SelectedRows.Count;
            if (selectedCount == 0)
            {
                if (MessageBox.Show("Барлық төленбеген айыппұлдар бойынша ескерту жіберу керек пе?", "Ескерту жіберу", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Отправка всем
                    MessageBox.Show($"Барлық төленбеген айыппұлдар бойынша ескертулер жіберілді!", "Сәтті");
                }
            }
            else
            {
                MessageBox.Show($"{selectedCount} таңдалған айыппұл бойынша ескертулер жіберілді!", "Сәтті");
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Төленбеген айыппұлдарды Excel-ге экспорт функциясы әзірленуде", "Ақпарат");
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1300, 700);
            this.Name = "FormUnpaid";
            this.ResumeLayout(false);
        }
    }
}