using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormInspectorDashboard : Form
    {
        private DataGridView dgvViolations;
        private Label lblWelcome, lblTotalIssued, lblTotalAmount, lblThisMonth;
        private ComboBox cmbFilterStatus, cmbFilterType;
        private DateTimePicker dtpFrom, dtpTo;
        private TextBox txtSearchDriver, txtSearchVehicle;
        private Button btnAddViolation, btnEditViolation, btnRefresh, btnApplyFilter;

        public FormInspectorDashboard()
        {
            InitializeComponent();
            SetupModernDesign();
            LoadInspectorInfo();
            LoadViolations();
        }

        private void SetupModernDesign()
        {
            this.Text = "Панель инспектора ГАИ";
            this.Size = new Size(1400, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Верхняя панель
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(220, 38, 38)
            };

            lblWelcome = new Label
            {
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                AutoSize = true
            };

            Button btnLogout = new Button
            {
                Text = "Выход",
                Font = new Font("Segoe UI", 10),
                Size = new Size(100, 40),
                Location = new Point(1270, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(127, 29, 29),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { Application.Exit(); };

            headerPanel.Controls.Add(lblWelcome);
            headerPanel.Controls.Add(btnLogout);

            // Панель статистики
            Panel statsPanel = new Panel
            {
                Location = new Point(20, 100),
                Size = new Size(1350, 100),
                BackColor = Color.White
            };

            lblTotalIssued = CreateStatLabel("Всего выписано", "0", 30, Color.FromArgb(220, 38, 38));
            lblTotalAmount = CreateStatLabel("Общая сумма", "0 ₸", 480, Color.FromArgb(34, 197, 94));
            lblThisMonth = CreateStatLabel("За этот месяц", "0", 930, Color.FromArgb(37, 99, 235));

            statsPanel.Controls.Add(lblTotalIssued);
            statsPanel.Controls.Add(lblTotalAmount);
            statsPanel.Controls.Add(lblThisMonth);

            // Панель поиска и фильтров
            Panel filterPanel = new Panel
            {
                Location = new Point(20, 220),
                Size = new Size(1350, 120),
                BackColor = Color.White
            };

            // Строка 1: Поиск
            Label lblSearch = new Label
            {
                Text = "🔍 Поиск:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            txtSearchDriver = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(110, 17),
                Size = new Size(200, 30),
                PlaceholderText = "Водитель или права"
            };

            txtSearchVehicle = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(320, 17),
                Size = new Size(150, 30),
                PlaceholderText = "Гос. номер"
            };

            Button btnSearch = new Button
            {
                Text = "Найти",
                Font = new Font("Segoe UI", 10),
                Location = new Point(480, 15),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => LoadViolations();

            // Строка 2: Фильтры
            Label lblFilters = new Label
            {
                Text = "Фильтры:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 70),
                AutoSize = true
            };

            cmbFilterStatus = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(110, 67),
                Size = new Size(150, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilterStatus.Items.AddRange(new object[] { "Все статусы", "Не оплачен", "Оплачен", "В обработке" });
            cmbFilterStatus.SelectedIndex = 0;

            cmbFilterType = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(270, 67),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilterType.Items.AddRange(new object[] { 
                "Все типы", 
                "Превышение скорости", 
                "Проезд на красный свет",
                "Парковка в неположенном месте",
                "Непристегнутый ремень",
                "Разговор по телефону",
                "Нарушение разметки"
            });
            cmbFilterType.SelectedIndex = 0;

            Label lblDateFrom = new Label
            {
                Text = "От:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(490, 70),
                AutoSize = true
            };

            dtpFrom = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(530, 67),
                Size = new Size(130, 30),
                Format = DateTimePickerFormat.Short
            };
            dtpFrom.Value = DateTime.Now.AddMonths(-1);

            Label lblDateTo = new Label
            {
                Text = "До:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(670, 70),
                AutoSize = true
            };

            dtpTo = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(705, 67),
                Size = new Size(130, 30),
                Format = DateTimePickerFormat.Short
            };

            btnApplyFilter = new Button
            {
                Text = "Применить",
                Font = new Font("Segoe UI", 10),
                Location = new Point(850, 65),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnApplyFilter.FlatAppearance.BorderSize = 0;
            btnApplyFilter.Click += (s, e) => LoadViolations();

            btnRefresh = new Button
            {
                Text = "🔄 Обновить",
                Font = new Font("Segoe UI", 10),
                Location = new Point(980, 65),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => { LoadInspectorInfo(); LoadViolations(); };

            filterPanel.Controls.AddRange(new Control[] { 
                lblSearch, txtSearchDriver, txtSearchVehicle, btnSearch,
                lblFilters, cmbFilterStatus, cmbFilterType, lblDateFrom, dtpFrom, 
                lblDateTo, dtpTo, btnApplyFilter, btnRefresh 
            });

            // DataGridView для нарушений
            dgvViolations = new DataGridView
            {
                Location = new Point(20, 360),
                Size = new Size(1350, 350),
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
            dgvViolations.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgvViolations.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvViolations.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvViolations.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvViolations.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditViolation(); };

            // Панель действий
            Panel actionPanel = new Panel
            {
                Location = new Point(20, 720),
                Size = new Size(1350, 50),
                BackColor = Color.Transparent
            };

            btnAddViolation = new Button
            {
                Text = "➕ Выписать новое нарушение",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(280, 45),
                Location = new Point(0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnAddViolation.FlatAppearance.BorderSize = 0;
            btnAddViolation.Click += BtnAddViolation_Click;

            btnEditViolation = new Button
            {
                Text = "✏️ Редактировать выбранное",
                Font = new Font("Segoe UI", 11),
                Size = new Size(280, 45),
                Location = new Point(300, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnEditViolation.FlatAppearance.BorderSize = 0;
            btnEditViolation.Click += (s, e) => EditViolation();

            actionPanel.Controls.Add(btnAddViolation);
            actionPanel.Controls.Add(btnEditViolation);

            this.Controls.Add(headerPanel);
            this.Controls.Add(statsPanel);
            this.Controls.Add(filterPanel);
            this.Controls.Add(dgvViolations);
            this.Controls.Add(actionPanel);
        }

        private Label CreateStatLabel(string title, string value, int x, Color color)
        {
            Panel panel = new Panel
            {
                Location = new Point(x, 20),
                Size = new Size(380, 60),
                BackColor = Color.FromArgb(248, 250, 252)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(15, 10),
                AutoSize = true
            };

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(15, 30),
                AutoSize = true,
                Tag = "value"
            };

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblValue);

            return lblValue;
        }

        private void LoadInspectorInfo()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT i.FullName, i.BadgeNumber, i.Position,
                            (SELECT COUNT(*) FROM Violations WHERE InspectorID = @InspectorID) as TotalIssued,
                            (SELECT ISNULL(SUM(FineAmount), 0) FROM Violations WHERE InspectorID = @InspectorID) as TotalAmount,
                            (SELECT COUNT(*) FROM Violations WHERE InspectorID = @InspectorID 
                             AND MONTH(ViolationDate) = MONTH(GETDATE()) 
                             AND YEAR(ViolationDate) = YEAR(GETDATE())) as ThisMonth
                        FROM Inspectors i WHERE i.InspectorID = @InspectorID";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@InspectorID", Program.CurrentInspectorID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fullName = reader["FullName"].ToString();
                                string badge = reader["BadgeNumber"].ToString();
                                string position = reader["Position"].ToString();
                                int totalIssued = Convert.ToInt32(reader["TotalIssued"]);
                                decimal totalAmount = Convert.ToDecimal(reader["TotalAmount"]);
                                int thisMonth = Convert.ToInt32(reader["ThisMonth"]);

                                lblWelcome.Text = $"👮 {position} {fullName} ({badge})";
                                ((Label)lblTotalIssued).Text = totalIssued.ToString();
                                ((Label)lblTotalAmount).Text = $"{totalAmount:N0} ₸";
                                ((Label)lblThisMonth).Text = thisMonth.ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        private void LoadViolations()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            v.ViolationID as 'ID',
                            v.ViolationDate as 'Дата',
                            d.FullName as 'Водитель',
                            d.LicenseNumber as 'Права',
                            veh.PlateNumber as 'Гос. номер',
                            v.ViolationType as 'Тип нарушения',
                            v.Location as 'Место',
                            v.FineAmount as 'Штраф (₸)',
                            v.Status as 'Статус'
                        FROM Violations v
                        INNER JOIN Drivers d ON v.DriverID = d.DriverID
                        LEFT JOIN Vehicles veh ON v.VehicleID = veh.VehicleID
                        WHERE v.InspectorID = @InspectorID 
                            AND v.ViolationDate BETWEEN @DateFrom AND @DateTo";

                    // Добавляем фильтры
                    if (cmbFilterStatus.SelectedIndex > 0)
                        query += " AND v.Status = @Status";

                    if (cmbFilterType.SelectedIndex > 0)
                        query += " AND v.ViolationType = @Type";

                    if (!string.IsNullOrWhiteSpace(txtSearchDriver.Text))
                        query += " AND (d.FullName LIKE @SearchDriver OR d.LicenseNumber LIKE @SearchDriver)";

                    if (!string.IsNullOrWhiteSpace(txtSearchVehicle.Text))
                        query += " AND veh.PlateNumber LIKE @SearchVehicle";

                    query += " ORDER BY v.ViolationDate DESC";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@InspectorID", Program.CurrentInspectorID);
                        cmd.Parameters.AddWithValue("@DateFrom", dtpFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@DateTo", dtpTo.Value.Date.AddDays(1));

                        if (cmbFilterStatus.SelectedIndex > 0)
                            cmd.Parameters.AddWithValue("@Status", cmbFilterStatus.SelectedItem.ToString().Replace("Все статусы", ""));

                        if (cmbFilterType.SelectedIndex > 0)
                            cmd.Parameters.AddWithValue("@Type", cmbFilterType.SelectedItem.ToString());

                        if (!string.IsNullOrWhiteSpace(txtSearchDriver.Text))
                            cmd.Parameters.AddWithValue("@SearchDriver", $"%{txtSearchDriver.Text}%");

                        if (!string.IsNullOrWhiteSpace(txtSearchVehicle.Text))
                            cmd.Parameters.AddWithValue("@SearchVehicle", $"%{txtSearchVehicle.Text}%");

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvViolations.DataSource = dt;

                        if (dgvViolations.Columns.Contains("ID"))
                            dgvViolations.Columns["ID"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки нарушений: {ex.Message}", "Ошибка");
            }
        }

        private void BtnAddViolation_Click(object sender, EventArgs e)
        {
            var addForm = new FormViolationAdd();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadInspectorInfo();
                LoadViolations();
            }
        }

        private void EditViolation()
        {
            if (dgvViolations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите нарушение для редактирования!", "Внимание");
                return;
            }

            int violationId = Convert.ToInt32(dgvViolations.SelectedRows[0].Cells["ID"].Value);
            var editForm = new FormViolationEdit(violationId);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadInspectorInfo();
                LoadViolations();
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1400, 800);
            this.Name = "FormInspectorDashboard";
            this.ResumeLayout(false);
        }
    }
}