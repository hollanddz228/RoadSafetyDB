using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormUsers : Form
    {
        private DataGridView dgvUsers;
        private TextBox txtSearch;
        private ComboBox cmbRoleFilter;
        private Button btnRefresh, btnAddUser, btnEditUser, btnChangePassword, btnGenerateIIN;
        private Label lblTotalAmount;

        public FormUsers()
        {
            InitializeComponent();
            SetupModernDesign();
            LoadUsers();
        }

        private void SetupModernDesign()
        {
            this.Text = "🔐 Пайдаланушыларды басқару";
            this.Size = new Size(1300, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(236, 72, 153)
            };

            Label lblTitle = new Label
            {
                Text = "🔐 ПАЙДАЛАНУШЫЛАРДЫ БАСҚАРУ",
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
                BackColor = Color.White
            };

            txtSearch = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, 20),
                Size = new Size(250, 35),
                PlaceholderText = "🔍 ЖСН, аты-жөні бойынша іздеу..."
            };
            txtSearch.TextChanged += (s, e) => LoadUsers();

            cmbRoleFilter = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(290, 20),
                Size = new Size(150, 35),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRoleFilter.Items.AddRange(new object[] { "Барлығы", "Әкімші", "Инспектор", "Жүргізуші" });
            cmbRoleFilter.SelectedIndex = 0;
            cmbRoleFilter.SelectedIndexChanged += (s, e) => LoadUsers();

            btnRefresh = new Button
            {
                Text = "🔄 Жаңарту",
                Font = new Font("Segoe UI", 10),
                Location = new Point(460, 18),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadUsers();

            btnGenerateIIN = new Button
            {
                Text = "🆔 ИИН орнату",
                Font = new Font("Segoe UI", 10),
                Location = new Point(590, 18),
                Size = new Size(130, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnGenerateIIN.FlatAppearance.BorderSize = 0;
            btnGenerateIIN.Click += BtnGenerateIIN_Click;

            btnChangePassword = new Button
            {
                Text = "🔑 Пароль орнату",
                Font = new Font("Segoe UI", 10),
                Location = new Point(730, 18),
                Size = new Size(140, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.Click += BtnChangePassword_Click;

            btnEditUser = new Button
            {
                Text = "✏️ Өңдеу",
                Font = new Font("Segoe UI", 10),
                Location = new Point(880, 18),
                Size = new Size(100, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(249, 115, 22),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnEditUser.FlatAppearance.BorderSize = 0;
            btnEditUser.Click += BtnEditUser_Click;

            btnAddUser = new Button
            {
                Text = "➕ Жаңа пайдаланушы",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(990, 18),
                Size = new Size(160, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(236, 72, 153),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.Click += BtnAddUser_Click;

            // Статистика
            lblTotalAmount = new Label
            {
                Text = "📊 Барлығы: 0 пайдаланушы | 👥 Жүргізушілер: 0 | 👮 Инспекторлар: 0 | 👑 Әкімшілер: 0",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 70),
                AutoSize = true
            };

            controlPanel.Controls.AddRange(new Control[] { 
                txtSearch, cmbRoleFilter, btnRefresh, btnGenerateIIN, 
                btnChangePassword, btnEditUser, btnAddUser, lblTotalAmount 
            });

            // Таблица пользователей
            dgvUsers = new DataGridView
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
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvUsers.CellDoubleClick += (s, e) => BtnEditUser_Click(s, e);

            this.Controls.AddRange(new Control[] { dgvUsers, controlPanel, headerPanel });
        }

        private void LoadUsers()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    
                    // Упрощенный запрос - сначала получим базовые данные
                    string query = @"
                        SELECT 
                            u.UserID as 'ID',
                            u.IIN as 'ЖСН',
                            u.UserRole as 'Рөлі',
                            u.Password as 'Пароль',
                            u.IsActive as 'Белсенді',
                            u.LastLogin as 'Соңғы кіру',
                            u.CreatedDate as 'Тіркелген күні',
                            CASE 
                                WHEN u.DriverID IS NOT NULL THEN (SELECT FullName FROM Drivers WHERE DriverID = u.DriverID)
                                WHEN u.InspectorID IS NOT NULL THEN (SELECT FullName FROM Inspectors WHERE InspectorID = u.InspectorID)
                                ELSE 'Әкімші'
                            END as 'Аты-жөні',
                            CASE 
                                WHEN u.DriverID IS NOT NULL THEN (SELECT Phone FROM Drivers WHERE DriverID = u.DriverID)
                                WHEN u.InspectorID IS NOT NULL THEN (SELECT Phone FROM Inspectors WHERE InspectorID = u.InspectorID)
                                ELSE ''
                            END as 'Телефон'
                        FROM Users u
                        WHERE 1=1";

                    // Добавляем условия поиска
                    if (!string.IsNullOrEmpty(txtSearch.Text))
                    {
                        query += @" AND (u.IIN LIKE @Search OR 
                                  EXISTS (SELECT 1 FROM Drivers d WHERE d.DriverID = u.DriverID AND d.FullName LIKE @Search) OR
                                  EXISTS (SELECT 1 FROM Inspectors i WHERE i.InspectorID = u.InspectorID AND i.FullName LIKE @Search) OR
                                  @Search = 'Әкімші')";
                    }

                    if (cmbRoleFilter.SelectedIndex > 0)
                    {
                        query += " AND u.UserRole = @Role";
                    }

                    query += " ORDER BY u.CreatedDate DESC";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(txtSearch.Text))
                        {
                            cmd.Parameters.AddWithValue("@Search", $"%{txtSearch.Text}%");
                        }
                        
                        if (cmbRoleFilter.SelectedIndex > 0)
                        {
                            cmd.Parameters.AddWithValue("@Role", cmbRoleFilter.SelectedItem.ToString());
                        }
                        
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvUsers.DataSource = dt;

                        if (dgvUsers.Columns.Contains("ID"))
                            dgvUsers.Columns["ID"].Visible = false;

                        UpdateUserStatistics(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Пайдаланушыларды жүктеу қатесі: {ex.Message}", "Қате");
            }
        }

        private void UpdateUserStatistics(DataTable dt)
        {
            int totalUsers = dt.Rows.Count;
            int drivers = 0, inspectors = 0, admins = 0;

            foreach (DataRow row in dt.Rows)
            {
                switch (row["Рөлі"].ToString())
                {
                    case "Driver": drivers++; break;
                    case "Inspector": inspectors++; break;
                    case "Admin": admins++; break;
                }
            }

            lblTotalAmount.Text = $"📊 Барлығы: {totalUsers} пайдаланушы | 👥 Жүргізушілер: {drivers} | 👮 Инспекторлар: {inspectors} | 👑 Әкімшілер: {admins}";
        }

        private void BtnAddUser_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Жаңа пайдаланушы қосу функциясы әзірленуде", "Ақпарат");
        }

        private void BtnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                string userIIN = dgvUsers.SelectedRows[0].Cells["ЖСН"].Value.ToString();
                string userName = dgvUsers.SelectedRows[0].Cells["Аты-жөні"].Value.ToString();
                string userRole = dgvUsers.SelectedRows[0].Cells["Рөлі"].Value.ToString();
                
                // Простая форма изменения пароля
                string newPassword = Microsoft.VisualBasic.Interaction.InputBox(
                    $"{userName} үшін жаңа пароль енгізіңіз:",
                    "Парольді өзгерту",
                    "123456");
                
                if (!string.IsNullOrEmpty(newPassword))
                {
                    ChangeUserPassword(userIIN, newPassword);
                }
            }
            else
            {
                MessageBox.Show("Өңдеу үшін пайдаланушыны таңдаңыз", "Назар аударыңыз");
            }
        }

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                string userIIN = dgvUsers.SelectedRows[0].Cells["ЖСН"].Value.ToString();
                string userName = dgvUsers.SelectedRows[0].Cells["Аты-жөні"].Value.ToString();
                
                string newPassword = Microsoft.VisualBasic.Interaction.InputBox(
                    $"{userName} үшін жаңа пароль енгізіңіз:",
                    "Парольді өзгерту",
                    "123456");
                
                if (!string.IsNullOrEmpty(newPassword))
                {
                    ChangeUserPassword(userIIN, newPassword);
                }
            }
            else
            {
                MessageBox.Show("Парольді өзгерту үшін пайдаланушыны таңдаңыз", "Назар аударыңыз");
            }
        }

        private void BtnGenerateIIN_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Барлық жүргізушілерге кездейсоқ ИИН тағайындау керек пе?",
                "ИИН тағайындау",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                GenerateRandomIINForDrivers();
            }
        }

        private void ChangeUserPassword(string iin, string newPassword)
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE Users SET Password = @Password WHERE IIN = @IIN";
                    
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Password", newPassword);
                        cmd.Parameters.AddWithValue("@IIN", iin);
                        
                        int rowsAffected = cmd.ExecuteNonQuery();
                        
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Пароль сәтті өзгертілді!", "Сәтті");
                            LoadUsers();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Парольді өзгерту қатесі: {ex.Message}", "Қате");
            }
        }

        private void GenerateRandomIINForDrivers()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    
                    string updateQuery = @"
                        UPDATE Drivers 
                        SET IIN = 
                            RIGHT('000000000000' + 
                                  CAST(ABS(CAST(CAST(NEWID() AS VARBINARY) AS BIGINT)) AS NVARCHAR(20)), 12)
                        WHERE IIN IS NULL OR IIN = ''";

                    using (var cmd = new SqlCommand(updateQuery, conn))
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();
                        MessageBox.Show($"Сәтті жаңартылды: {rowsAffected} жүргізушіге ИИН тағайындалды", "Ақпарат");
                        LoadUsers();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ИИН тағайындау қатесі: {ex.Message}", "Қате");
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1300, 700);
            this.Name = "FormUsers";
            this.ResumeLayout(false);
        }
    }
}