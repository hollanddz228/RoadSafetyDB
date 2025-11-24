using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormReports : Form
    {
        private DataGridView dgvReports;
        private Label lblTitle;
        private DateTimePicker dtpFrom, dtpTo;
        private ComboBox cmbReportType;
        private Button btnGenerate, btnExport;

        public FormReports()
        {
            InitializeComponent();
            SetupModernDesign();
            LoadDefaultReport();
        }

        private void SetupModernDesign()
        {
            this.Text = "📊 Есептер мен статистика";
            this.Size = new Size(1300, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(139, 92, 246)
            };

            lblTitle = new Label
            {
                Text = "📊 ЕСЕПТЕР МЕН СТАТИСТИКА",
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

            // Панель управления отчетами
            Panel controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.White
            };

            Label lblReportType = new Label
            {
                Text = "Есеп түрі:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            cmbReportType = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(120, 17),
                Size = new Size(250, 35),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbReportType.Items.AddRange(new object[] { 
                "Айыппұлдар статистикасы", 
                "Инспекторлар бойынша", 
                "Күнделікті есеп", 
                "Айлық есеп",
                "Төлемдер статистикасы"
            });
            cmbReportType.SelectedIndex = 0;

            Label lblDateFrom = new Label
            {
                Text = "Бастап:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(400, 20),
                AutoSize = true
            };

            dtpFrom = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(470, 17),
                Size = new Size(130, 35),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now.AddMonths(-1)
            };

            Label lblDateTo = new Label
            {
                Text = "Дейін:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(620, 20),
                AutoSize = true
            };

            dtpTo = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(680, 17),
                Size = new Size(130, 35),
                Format = DateTimePickerFormat.Short
            };

            btnGenerate = new Button
            {
                Text = "📈 Есепті жасау",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(830, 15),
                Size = new Size(150, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += BtnGenerate_Click;

            btnExport = new Button
            {
                Text = "📤 Excel-ге экспорт",
                Font = new Font("Segoe UI", 10),
                Location = new Point(1000, 15),
                Size = new Size(150, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += BtnExport_Click;

            controlPanel.Controls.AddRange(new Control[] { 
                lblReportType, cmbReportType, lblDateFrom, dtpFrom, lblDateTo, dtpTo, 
                btnGenerate, btnExport 
            });

            // Таблица с отчетами
            dgvReports = new DataGridView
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
            dgvReports.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgvReports.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReports.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvReports.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            // Панель сводной статистики
            Panel summaryPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 120,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            CreateSummaryCard(summaryPanel, "💰 Жалпы айыппұлдар", "0 ₸", 30, Color.FromArgb(34, 197, 94));
            CreateSummaryCard(summaryPanel, "📝 Жалпы бұзушылықтар", "0", 280, Color.FromArgb(37, 99, 235));
            CreateSummaryCard(summaryPanel, "✅ Төленген", "0 ₸", 530, Color.FromArgb(139, 92, 246));
            CreateSummaryCard(summaryPanel, "⏳ Төленбеген", "0 ₸", 780, Color.FromArgb(249, 115, 22));

            this.Controls.AddRange(new Control[] { dgvReports, summaryPanel, controlPanel, headerPanel });
        }

        private void CreateSummaryCard(Panel parent, string title, string value, int x, Color color)
        {
            Panel card = new Panel
            {
                Size = new Size(220, 80),
                Location = new Point(x, 20),
                BackColor = color
            };

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 15),
                AutoSize = true,
                Name = $"lbl{title.Replace(" ", "").Replace("₸","")}"
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(255, 255, 255, 200),
                Location = new Point(15, 45),
                AutoSize = true
            };

            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            parent.Controls.Add(card);
        }

        private void LoadDefaultReport()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            FORMAT(v.ViolationDate, 'yyyy-MM') as 'Ай',
                            COUNT(*) as 'Бұзушылықтар саны',
                            SUM(v.FineAmount) as 'Жалпы сома',
                            SUM(CASE WHEN v.Status = N'Төленген' THEN v.FineAmount ELSE 0 END) as 'Төленген',
                            SUM(CASE WHEN v.Status = N'Төленбеген' THEN v.FineAmount ELSE 0 END) as 'Төленбеген'
                        FROM Violations v
                        WHERE v.ViolationDate >= @FromDate
                        GROUP BY FORMAT(v.ViolationDate, 'yyyy-MM')
                        ORDER BY FORMAT(v.ViolationDate, 'yyyy-MM') DESC";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FromDate", dtpFrom.Value);
                        
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvReports.DataSource = dt;

                        UpdateSummaryStatistics();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Есепті жүктеу қатесі: {ex.Message}", "Қате");
            }
        }

        private void UpdateSummaryStatistics()
        {
            decimal totalFines = 0;
            int totalViolations = 0;
            decimal paidTotal = 0;
            decimal unpaidTotal = 0;

            foreach (DataRow row in (dgvReports.DataSource as DataTable).Rows)
            {
                totalFines += Convert.ToDecimal(row["Жалпы сома"]);
                totalViolations += Convert.ToInt32(row["Бұзушылықтар саны"]);
                paidTotal += Convert.ToDecimal(row["Төленген"]);
                unpaidTotal += Convert.ToDecimal(row["Төленбеген"]);
            }

            var lblTotalFines = this.Controls.Find("lblЖалпыайыппұлдар", true)[0] as Label;
            var lblTotalViolations = this.Controls.Find("lblЖалпыбұзушылықтар", true)[0] as Label;
            var lblPaid = this.Controls.Find("lblТөленген", true)[0] as Label;
            var lblUnpaid = this.Controls.Find("lblТөленбеген", true)[0] as Label;

            lblTotalFines.Text = $"{totalFines:N0} ₸";
            lblTotalViolations.Text = totalViolations.ToString();
            lblPaid.Text = $"{paidTotal:N0} ₸";
            lblUnpaid.Text = $"{unpaidTotal:N0} ₸";
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            LoadDefaultReport();
            MessageBox.Show($"Есеп сәтті жасалды: {cmbReportType.SelectedItem}", "Сәтті");
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Excel-ге экспорт функциясы әзірленуде", "Ақпарат");
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1300, 800);
            this.Name = "FormReports";
            this.ResumeLayout(false);
        }
    }
}