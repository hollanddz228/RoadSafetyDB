using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormDriverDashboard : Form
    {
        private DataGridView dgvViolations;
        private Label lblWelcome, lblTotalFines, lblUnpaidFines, lblPaidFines;
        private ComboBox cmbFilter;
        private DateTimePicker dtpFrom, dtpTo;
        private Button btnApplyFilter, btnPayFine, btnRefresh;

        public FormDriverDashboard()
        {
            InitializeComponent();
            SetupModernDesign();
            LoadDriverInfo();
            LoadViolations();
        }

        private void SetupModernDesign()
        {
            this.Text = "Жүргізушінің жеке кабинеті";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Жоғарғы панель
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(37, 99, 235)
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
                Text = "Шығу",
                Font = new Font("Segoe UI", 10),
                Size = new Size(100, 40),
                Location = new Point(1070, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { Application.Exit(); };

            headerPanel.Controls.Add(lblWelcome);
            headerPanel.Controls.Add(btnLogout);

            // Статистика панелі
            Panel statsPanel = new Panel
            {
                Location = new Point(20, 100),
                Size = new Size(1150, 120),
                BackColor = Color.White
            };

            lblTotalFines = CreateStatLabel("Барлық айыппұлдар", "0", 20);
            lblUnpaidFines = CreateStatLabel("Төленбеген", "0 ₸", 400);
            lblPaidFines = CreateStatLabel("Төленген", "0 ₸", 780);

            statsPanel.Controls.Add(lblTotalFines);
            statsPanel.Controls.Add(lblUnpaidFines);
            statsPanel.Controls.Add(lblPaidFines);

            // Сүзгілер панелі
            Panel filterPanel = new Panel
            {
                Location = new Point(20, 240),
                Size = new Size(1150, 60),
                BackColor = Color.White
            };

            Label lblFilterTitle = new Label
            {
                Text = "Сүзгілер:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(15, 20),
                AutoSize = true
            };

            cmbFilter = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(100, 17),
                Size = new Size(150, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilter.Items.AddRange(new object[] { "Барлығы", "Төленбеген", "Төленген", "Өңделуде" });
            cmbFilter.SelectedIndex = 0;

            Label lblDateFrom = new Label
            {
                Text = "Бастап:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(270, 20),
                AutoSize = true
            };

            dtpFrom = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(340, 17),
                Size = new Size(130, 30),
                Format = DateTimePickerFormat.Short
            };
            dtpFrom.Value = DateTime.Now.AddMonths(-6);

            Label lblDateTo = new Label
            {
                Text = "Дейін:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(490, 20),
                AutoSize = true
            };

            dtpTo = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(550, 17),
                Size = new Size(130, 30),
                Format = DateTimePickerFormat.Short
            };

            btnApplyFilter = new Button
            {
                Text = "Қолдану",
                Font = new Font("Segoe UI", 10),
                Location = new Point(700, 15),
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
                Text = "🔄 Жаңарту",
                Font = new Font("Segoe UI", 10),
                Location = new Point(830, 15),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => { LoadDriverInfo(); LoadViolations(); };

            filterPanel.Controls.AddRange(new Control[] { 
                lblFilterTitle, cmbFilter, lblDateFrom, dtpFrom, lblDateTo, dtpTo, 
                btnApplyFilter, btnRefresh 
            });

            // Бұзушылықтар үшін DataGridView
            dgvViolations = new DataGridView
            {
                Location = new Point(20, 320),
                Size = new Size(1150, 300),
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

            // Төлеу батырмасы
            btnPayFine = new Button
            {
                Text = "💳 Таңдалған айыппұлды төлеу",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(20, 630),
                Size = new Size(320, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnPayFine.FlatAppearance.BorderSize = 0;
            btnPayFine.Click += BtnPayFine_Click;

            this.Controls.Add(headerPanel);
            this.Controls.Add(statsPanel);
            this.Controls.Add(filterPanel);
            this.Controls.Add(dgvViolations);
            this.Controls.Add(btnPayFine);
        }

        private Label CreateStatLabel(string title, string value, int x)
        {
            Panel panel = new Panel
            {
                Location = new Point(x, 20),
                Size = new Size(300, 80),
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
                ForeColor = Color.FromArgb(37, 99, 235),
                Location = new Point(15, 35),
                AutoSize = true,
                Tag = "value"
            };

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblValue);

            return lblValue;
        }

        private void LoadDriverInfo()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT FullName, LicenseNumber, IIN,
                            (SELECT COUNT(*) FROM Violations WHERE DriverID = @DriverID) as TotalViolations,
                            (SELECT ISNULL(SUM(FineAmount), 0) FROM Violations WHERE DriverID = @DriverID AND Status = N'Төленбеген') as UnpaidTotal,
                            (SELECT ISNULL(SUM(FineAmount), 0) FROM Violations WHERE DriverID = @DriverID AND Status = N'Төленген') as PaidTotal
                        FROM Drivers WHERE DriverID = @DriverID";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DriverID", Program.CurrentDriverID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fullName = reader["FullName"].ToString();
                                string license = reader["LicenseNumber"].ToString();
                                string iin = reader["IIN"].ToString();
                                int totalViolations = Convert.ToInt32(reader["TotalViolations"]);
                                decimal unpaidTotal = Convert.ToDecimal(reader["UnpaidTotal"]);
                                decimal paidTotal = Convert.ToDecimal(reader["PaidTotal"]);

                                lblWelcome.Text = $"👋 Қош келдіңіз, {fullName}";
                                ((Label)lblTotalFines).Text = totalViolations.ToString();
                                ((Label)lblUnpaidFines).Text = $"{unpaidTotal:N0} ₸";
                                ((Label)lblPaidFines).Text = $"{paidTotal:N0} ₸";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Деректерді жүктеу қатесі: {ex.Message}", "Қате");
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
                            v.ViolationDate as 'Күні',
                            v.ViolationType as 'Бұзушылық түрі',
                            v.Location as 'Орны',
                            veh.PlateNumber as 'Мемл. нөмірі',
                            i.FullName as 'Инспектор',
                            v.FineAmount as 'Айыппұл сомасы',
                            v.Status as 'Мәртебесі'
                        FROM Violations v
                        LEFT JOIN Vehicles veh ON v.VehicleID = veh.VehicleID
                        LEFT JOIN Inspectors i ON v.InspectorID = i.InspectorID
                        WHERE v.DriverID = @DriverID 
                            AND v.ViolationDate BETWEEN @DateFrom AND @DateTo";

                    if (cmbFilter.SelectedIndex > 0)
                        query += " AND v.Status = @Status";

                    query += " ORDER BY v.ViolationDate DESC";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DriverID", Program.CurrentDriverID);
                        cmd.Parameters.AddWithValue("@DateFrom", dtpFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@DateTo", dtpTo.Value.Date.AddDays(1));
                        
                        if (cmbFilter.SelectedIndex > 0)
                            cmd.Parameters.AddWithValue("@Status", cmbFilter.SelectedItem.ToString());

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
                MessageBox.Show($"Бұзушылықтарды жүктеу қатесі: {ex.Message}", "Қате");
            }
        }

        private void BtnPayFine_Click(object sender, EventArgs e)
        {
            if (dgvViolations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Төлеу үшін айыппұлды таңдаңыз!", "Назар аударыңыз");
                return;
            }

            int violationId = Convert.ToInt32(dgvViolations.SelectedRows[0].Cells["ID"].Value);
            string status = dgvViolations.SelectedRows[0].Cells["Мәртебесі"].Value.ToString();
            decimal amount = Convert.ToDecimal(dgvViolations.SelectedRows[0].Cells["Айыппұл сомасы"].Value);

            if (status == "Төленген")
            {
                MessageBox.Show("Бұл айыппұл төленген!", "Ақпарат");
                return;
            }

            var result = MessageBox.Show($"{amount:N0} ₸ сомасындағы айыппұлды төлеу керек пе?", 
                "Төлемді растау", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = Database.GetConnection())
                    {
                        conn.Open();
                        using (var transaction = conn.BeginTransaction())
                        {
                            try
                            {
                                // Бұзушылық мәртебесін жаңарту
                                string updateQuery = "UPDATE Violations SET Status = N'Төленген' WHERE ViolationID = @ViolationID";
                                using (var cmd = new SqlCommand(updateQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@ViolationID", violationId);
                                    cmd.ExecuteNonQuery();
                                }

                                // Төлем туралы жазбаны қосу
                                string insertQuery = @"INSERT INTO Payments (ViolationID, PaymentDate, Amount, PaymentMethod) 
                                                     VALUES (@ViolationID, GETDATE(), @Amount, N'Онлайн')";
                                using (var cmd = new SqlCommand(insertQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@ViolationID", violationId);
                                    cmd.Parameters.AddWithValue("@Amount", amount);
                                    cmd.ExecuteNonQuery();
                                }

                                transaction.Commit();
                                MessageBox.Show("Айыппұл сәтті төленді!", "Сәтті", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                
                                LoadDriverInfo();
                                LoadViolations();
                            }
                            catch
                            {
                                transaction.Rollback();
                                throw;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Төлем қатесі: {ex.Message}", "Қате");
                }
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1200, 700);
            this.Name = "FormDriverDashboard";
            this.ResumeLayout(false);
        }
    }
}