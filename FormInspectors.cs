using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormInspectors : Form
    {
        private DataGridView dgvInspectors;
        private Label lblTitle;
        private TextBox txtSearch;
        private Button btnRefresh, btnAddInspector;

        public FormInspectors()
        {
            InitializeComponent();
            SetupModernDesign();
            LoadInspectors();
        }

        private void SetupModernDesign()
        {
            this.Text = "👮 Инспекторлар базасы";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(168, 85, 247)
            };

            lblTitle = new Label
            {
                Text = "👮 ИНСПЕКТОРЛАР",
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
                Location = new Point(1020, 15),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(btnClose);

            // Панель поиска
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
                Size = new Size(300, 35),
                PlaceholderText = "🔍 Инспектордың аты-жөні, жеке нөмірі..."
            };
            txtSearch.TextChanged += (s, e) => LoadInspectors();

            btnRefresh = new Button
            {
                Text = "🔄 Жаңарту",
                Font = new Font("Segoe UI", 10),
                Location = new Point(850, 18),
                Size = new Size(120, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(168, 85, 247),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadInspectors();

            btnAddInspector = new Button
            {
                Text = "➕ Жаңа инспектор",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(700, 18),
                Size = new Size(140, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnAddInspector.FlatAppearance.BorderSize = 0;
            btnAddInspector.Click += BtnAddInspector_Click;

            searchPanel.Controls.AddRange(new Control[] { txtSearch, btnAddInspector, btnRefresh });

            // Таблица
            dgvInspectors = new DataGridView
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
            dgvInspectors.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgvInspectors.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvInspectors.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvInspectors.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            // Статистика
            Panel statsPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            CreateStatCard(statsPanel, "Барлығы", "0", 30, Color.FromArgb(168, 85, 247));
            CreateStatCard(statsPanel, "Аға инспекторлар", "0", 280, Color.FromArgb(34, 197, 94));
            CreateStatCard(statsPanel, "Инспекторлар", "0", 530, Color.FromArgb(37, 99, 235));

            this.Controls.AddRange(new Control[] { dgvInspectors, statsPanel, searchPanel, headerPanel });
        }

        private void CreateStatCard(Panel parent, string title, string value, int x, Color color)
        {
            Panel card = new Panel
            {
                Size = new Size(200, 60),
                Location = new Point(x, 10),
                BackColor = color
            };

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 10),
                AutoSize = true,
                Name = $"lbl{title.Replace(" ", "")}"
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(255, 255, 255, 200),
                Location = new Point(15, 35),
                AutoSize = true
            };

            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            parent.Controls.Add(card);
        }

        private void LoadInspectors()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            InspectorID as 'ID',
                            FullName as 'Аты-жөні',
                            BadgeNumber as 'Жеке нөмірі',
                            Position as 'Лауазымы',
                            IIN as 'ЖСН',
                            Email as 'Электронды пошта',
                            (SELECT COUNT(*) FROM Violations WHERE InspectorID = Inspectors.InspectorID) as 'Жазылған айыппұлдар'
                        FROM Inspectors 
                        WHERE (FullName LIKE @Search OR BadgeNumber LIKE @Search OR Position LIKE @Search)
                        ORDER BY FullName";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", $"%{txtSearch.Text}%");
                        
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvInspectors.DataSource = dt;

                        if (dgvInspectors.Columns.Contains("ID"))
                            dgvInspectors.Columns["ID"].Visible = false;

                        // Обновляем статистику
                        UpdateStatistics(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Деректерді жүктеу қатесі: {ex.Message}", "Қате");
            }
        }

        private void UpdateStatistics(DataTable dt)
        {
            int total = dt.Rows.Count;
            int senior = 0;
            int inspectors = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row["Лауазымы"].ToString().Contains("Аға"))
                    senior++;
                else
                    inspectors++;
            }

            var lblTotal = this.Controls.Find("lblБарлығы", true)[0] as Label;
            var lblSenior = this.Controls.Find("lblАғаинспекторлар", true)[0] as Label;
            var lblInspectors = this.Controls.Find("lblИнспекторлар", true)[0] as Label;

            lblTotal.Text = total.ToString();
            lblSenior.Text = senior.ToString();
            lblInspectors.Text = inspectors.ToString();
        }

        private void BtnAddInspector_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Жаңа инспектор қосу функциясы әзірленуде", "Ақпарат");
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1100, 700);
            this.Name = "FormInspectors";
            this.ResumeLayout(false);
        }
    }
}