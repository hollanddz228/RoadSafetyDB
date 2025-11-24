using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormDrivers : Form
    {
        private DataGridView dgvDrivers;
        private TextBox txtSearch;
        private Button btnRefresh, btnAddDriver, btnEditDriver, btnViewFines;
        private Label lblStats;
        private ComboBox cmbFilter;

        public FormDrivers()
        {
            InitializeComponent();
            SetupModernDesign();
            LoadDrivers();
        }

        private void SetupModernDesign()
        {
            this.Text = "👥 Жүргізушілер базасы";
            this.Size = new Size(1300, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(32, 32, 32);
            this.ForeColor = Color.White;

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(50, 120, 200)
            };

            Label lblTitle = new Label
            {
                Text = "👥 ЖҮРГІЗУШІЛЕР БАЗАСЫ",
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
                Height = 120,
                BackColor = Color.FromArgb(45, 45, 45)
            };

            // Поиск
            txtSearch = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, 20),
                Size = new Size(300, 35),
                PlaceholderText = "🔍 Жүргізушінің аты-жөні, ЖСН, құқық нөмірі...",
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += (s, e) => LoadDrivers();

            // Фильтр
            cmbFilter = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(330, 20),
                Size = new Size(180, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White
            };
            cmbFilter.Items.AddRange(new object[] { 
                "👥 Барлық жүргізушілер", 
                "✅ Айыппұл жоқ", 
                "⚠️ Айыппұл бар",
                "🚗 Көлігі бар",
                "🚫 Көлігі жоқ"
            });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += (s, e) => LoadDrivers();

            // Кнопки действий
            btnAddDriver = new Button
            {
                Text = "➕ Жаңа жүргізуші",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(950, 18),
                Size = new Size(150, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnAddDriver.FlatAppearance.BorderSize = 0;
            btnAddDriver.Click += BtnAddDriver_Click;

            btnEditDriver = new Button
            {
                Text = "✏️ Өңдеу",
                Font = new Font("Segoe UI", 10),
                Location = new Point(1110, 18),
                Size = new Size(80, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnEditDriver.FlatAppearance.BorderSize = 0;
            btnEditDriver.Click += BtnEditDriver_Click;

            btnViewFines = new Button
            {
                Text = "📋 Айыппұлдар",
                Font = new Font("Segoe UI", 10),
                Location = new Point(520, 18),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(249, 115, 22),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnViewFines.FlatAppearance.BorderSize = 0;
            btnViewFines.Click += BtnViewFines_Click;

            btnRefresh = new Button
            {
                Text = "🔄 Жаңарту",
                Font = new Font("Segoe UI", 10),
                Location = new Point(650, 18),
                Size = new Size(100, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadDrivers();

            // Кнопка добавления транспортного средства
            Button btnAddVehicle = new Button
            {
                Text = "🚗 Жаңа көлік",
                Font = new Font("Segoe UI", 10),
                Location = new Point(760, 18),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(168, 85, 247),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnAddVehicle.FlatAppearance.BorderSize = 0;
            btnAddVehicle.Click += BtnAddVehicle_Click;

            // Статистика
            Panel statsRow = new Panel
            {
                Location = new Point(20, 70),
                Size = new Size(1250, 30),
                BackColor = Color.Transparent
            };

            lblStats = new Label
            {
                Text = "📊 Барлығы: 0 жүргізуші | 🚗 Көліктер: 0 | ⚠️ Белсенді айыппұлдар: 0",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.LightGray,
                Location = new Point(0, 5),
                AutoSize = true
            };

            statsRow.Controls.Add(lblStats);
            controlPanel.Controls.AddRange(new Control[] { 
                txtSearch, cmbFilter, btnViewFines, btnRefresh, btnAddVehicle, btnAddDriver, btnEditDriver, statsRow 
            });

            // Таблица
            dgvDrivers = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(45, 45, 45),
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };

            // Стилизация таблицы в темном стиле
            dgvDrivers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
            dgvDrivers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDrivers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            
            dgvDrivers.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvDrivers.DefaultCellStyle.ForeColor = Color.White;
            dgvDrivers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 130, 180);
            dgvDrivers.DefaultCellStyle.SelectionForeColor = Color.White;
            
            dgvDrivers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(50, 50, 50);

            dgvDrivers.CellDoubleClick += (s, e) => BtnEditDriver_Click(s, e);

            this.Controls.AddRange(new Control[] { dgvDrivers, controlPanel, headerPanel });
        }

        private void LoadDrivers()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            d.DriverID as 'ID',
                            d.FullName as 'Аты-жөні',
                            d.IIN as 'ЖСН',
                            d.LicenseNumber as 'Құқық нөмірі',
                            FORMAT(d.BirthDate, 'yyyy-MM-dd') as 'Туған күні',
                            d.Phone as 'Телефон',
                            d.Email as 'Электронды пошта',
                            d.Address as 'Мекен-жай',
                            (SELECT COUNT(*) FROM Vehicles WHERE DriverID = d.DriverID) as 'Көліктер саны',
                            (SELECT COUNT(*) FROM Violations WHERE DriverID = d.DriverID AND Status = N'Төленбеген') as 'Белсенді айыппұлдар',
                            (SELECT ISNULL(SUM(FineAmount), 0) FROM Violations WHERE DriverID = d.DriverID AND Status = N'Төленбеген') as 'Төленбеген сома'
                        FROM Drivers d
                        WHERE (d.FullName LIKE @Search OR d.IIN LIKE @Search OR d.LicenseNumber LIKE @Search OR d.Phone LIKE @Search)";

                    // Добавляем фильтры
                    switch (cmbFilter.SelectedIndex)
                    {
                        case 1: // ✅ Айыппұл жоқ
                            query += " AND NOT EXISTS (SELECT 1 FROM Violations v WHERE v.DriverID = d.DriverID AND v.Status = N'Төленбеген')";
                            break;
                        case 2: // ⚠️ Айыппұл бар
                            query += " AND EXISTS (SELECT 1 FROM Violations v WHERE v.DriverID = d.DriverID AND v.Status = N'Төленбеген')";
                            break;
                        case 3: // 🚗 Көлігі бар
                            query += " AND EXISTS (SELECT 1 FROM Vehicles v WHERE v.DriverID = d.DriverID)";
                            break;
                        case 4: // 🚫 Көлігі жоқ
                            query += " AND NOT EXISTS (SELECT 1 FROM Vehicles v WHERE v.DriverID = d.DriverID)";
                            break;
                    }

                    query += " ORDER BY d.FullName";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", $"%{txtSearch.Text}%");
                        
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvDrivers.DataSource = dt;

                        if (dgvDrivers.Columns.Contains("ID"))
                            dgvDrivers.Columns["ID"].Visible = false;

                        UpdateStatistics(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Жүргізушілерді жүктеу қатесі: {ex.Message}", "Қате");
            }
        }

        private void UpdateStatistics(DataTable dt)
        {
            int totalDrivers = dt.Rows.Count;
            int totalVehicles = 0;
            int activeFines = 0;
            decimal totalFinesAmount = 0;

            foreach (DataRow row in dt.Rows)
            {
                totalVehicles += Convert.ToInt32(row["Көліктер саны"]);
                activeFines += Convert.ToInt32(row["Белсенді айыппұлдар"]);
                totalFinesAmount += Convert.ToDecimal(row["Төленбеген сома"]);
            }

            lblStats.Text = $"📊 Барлығы: {totalDrivers} жүргізуші | 🚗 Көліктер: {totalVehicles} | ⚠️ Белсенді айыппұлдар: {activeFines} | 💰 Төленбеген сома: {totalFinesAmount:N0} ₸";
        }

        private void BtnAddDriver_Click(object sender, EventArgs e)
        {
            FormDriverAdd addForm = new FormDriverAdd();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadDrivers();
                MessageBox.Show("Жүргізуші сәтті қосылды! 🎉", "Сәтті", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEditDriver_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.SelectedRows.Count > 0)
            {
                int driverId = Convert.ToInt32(dgvDrivers.SelectedRows[0].Cells["ID"].Value);
                string name = dgvDrivers.SelectedRows[0].Cells["Аты-жөні"].Value.ToString();
                string license = dgvDrivers.SelectedRows[0].Cells["Құқық нөмірі"].Value.ToString();

                FormDriverEdit editForm = new FormDriverEdit(driverId, name, license);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadDrivers();
                    MessageBox.Show("Жүргізуші ақпараты сәтті жаңартылды! ✅", "Сәтті", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Өңдеу үшін жүргізушіні таңдаңыз!", "Назар аударыңыз", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnViewFines_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.SelectedRows.Count > 0)
            {
                int driverId = Convert.ToInt32(dgvDrivers.SelectedRows[0].Cells["ID"].Value);
                string driverName = dgvDrivers.SelectedRows[0].Cells["Аты-жөні"].Value.ToString();
                
                using (FormDriverFines finesForm = new FormDriverFines(driverId, driverName))
                {
                    finesForm.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Айыппұлдарды көру үшін жүргізушіні таңдаңыз!", "Назар аударыңыз", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAddVehicle_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.SelectedRows.Count > 0)
            {
                FormVehicleAdd addForm = new FormVehicleAdd();
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadDrivers();
                    MessageBox.Show("Көлік сәтті қосылды! 🚗", "Сәтті", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Көлік қосу үшін жүргізушіні таңдаңыз!", "Назар аударыңыз", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1300, 700);
            this.Name = "FormDrivers";
            this.ResumeLayout(false);
        }
    }

    // Вспомогательная форма для просмотра штрафов водителя
    public partial class FormDriverFines : Form
    {
        private int _driverId;
        private string _driverName;
        private DataGridView dgvFines;

        public FormDriverFines(int driverId, string driverName)
        {
            _driverId = driverId;
            _driverName = driverName;
            InitializeComponent();
            SetupDesign();
            LoadFines();
        }

        private void SetupDesign()
        {
            this.Text = $"{_driverName} - Айыппұлдар";
            this.Size = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(32, 32, 32);
            this.ForeColor = Color.White;

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(50, 120, 200)
            };

            Label lblTitle = new Label
            {
                Text = $"📋 {_driverName} - Айыппұлдар тізімі",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };

            headerPanel.Controls.Add(lblTitle);

            // Таблица
            dgvFines = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(45, 45, 45),
                BorderStyle = BorderStyle.None
            };

            // Стилизация таблицы
            dgvFines.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
            dgvFines.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFines.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            
            dgvFines.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvFines.DefaultCellStyle.ForeColor = Color.White;
            dgvFines.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 130, 180);
            dgvFines.DefaultCellStyle.SelectionForeColor = Color.White;

            this.Controls.Add(dgvFines);
            this.Controls.Add(headerPanel);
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
                            ViolationDate as 'Күні',
                            ViolationType as 'Бұзушылық түрі',
                            Location as 'Орны',
                            FineAmount as 'Айыппұл (₸)',
                            Status as 'Мәртебесі'
                        FROM Violations 
                        WHERE DriverID = @DriverID
                        ORDER BY ViolationDate DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@DriverID", _driverId);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvFines.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Айыппұлдарды жүктеу қатесі: {ex.Message}", "Қате");
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(900, 500);
            this.Name = "FormDriverFines";
            this.ResumeLayout(false);
        }
    }
}