using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormSearch : Form
    {
        private DataGridView dgvResults;
        private TextBox txtSearch;
        private ComboBox cmbSearchType;
        private Button btnSearch, btnClear;
        private Label lblResults;

        public FormSearch()
        {
            InitializeComponent();
            SetupModernDesign();
        }

        private void SetupModernDesign()
        {
            this.Text = "🔍 Кеңейтілген іздеу";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(14, 165, 233)
            };

            Label lblTitle = new Label
            {
                Text = "🔍 КЕҢЕЙТІЛГЕН ІЗДЕУ",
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

            // Панель поиска
            Panel searchPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.White
            };

            Label lblSearchType = new Label
            {
                Text = "Іздеу түрі:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 25),
                AutoSize = true
            };

            cmbSearchType = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(120, 22),
                Size = new Size(200, 35),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbSearchType.Items.AddRange(new object[] { 
                "Барлық деректер бойынша", 
                "Жүргізушілер бойынша", 
                "Көліктер бойынша", 
                "Айыппұлдар бойынша",
                "Инспекторлар бойынша"
            });
            cmbSearchType.SelectedIndex = 0;

            Label lblSearch = new Label
            {
                Text = "Іздеу сөзі:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(340, 25),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Font = new Font("Segoe UI", 12),
                Location = new Point(440, 22),
                Size = new Size(400, 35),
                PlaceholderText = "Іздеу сөзін енгізіңіз..."
            };
            txtSearch.KeyPress += (s, e) => {
                if (e.KeyChar == (char)Keys.Enter)
                    PerformSearch();
            };

            btnSearch = new Button
            {
                Text = "🔍 ІЗДЕУ",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(860, 20),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(14, 165, 233),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += (s, e) => PerformSearch();

            btnClear = new Button
            {
                Text = "🔄 Тазарту",
                Font = new Font("Segoe UI", 10),
                Location = new Point(990, 20),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => { txtSearch.Clear(); dgvResults.DataSource = null; lblResults.Text = "Іздеу нәтижелері: 0 табылды"; };

            // Быстрый поиск
            Panel quickSearchPanel = new Panel
            {
                Location = new Point(20, 70),
                Size = new Size(1150, 35),
                BackColor = Color.Transparent
            };

            Label lblQuickSearch = new Label
            {
                Text = "Жылдам іздеу:",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(0, 8),
                AutoSize = true
            };

            string[] quickSearches = { "Төленбеген айыппұлдар", "Соңғы 7 күн", "Аға инспекторлар", "Жоғары айыппұлдар" };
            int xPos = 100;
            foreach (string quickSearch in quickSearches)
            {
                Button btnQuick = new Button
                {
                    Text = quickSearch,
                    Font = new Font("Segoe UI", 8),
                    Location = new Point(xPos, 5),
                    Size = new Size(120, 25),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(226, 232, 240),
                    ForeColor = Color.FromArgb(51, 65, 85),
                    Cursor = Cursors.Hand,
                    Tag = quickSearch
                };
                btnQuick.FlatAppearance.BorderSize = 0;
                btnQuick.Click += BtnQuickSearch_Click;
                quickSearchPanel.Controls.Add(btnQuick);
                xPos += 130;
            }

            searchPanel.Controls.AddRange(new Control[] { 
                lblSearchType, cmbSearchType, lblSearch, txtSearch, btnSearch, btnClear, quickSearchPanel 
            });

            // Результаты
            lblResults = new Label
            {
                Text = "Іздеу нәтижелері: 0 табылды",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(248, 250, 252),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };

            // Таблица результатов
            dgvResults = new DataGridView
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
            dgvResults.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvResults.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            this.Controls.AddRange(new Control[] { dgvResults, lblResults, searchPanel, headerPanel });
        }

        private void PerformSearch()
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Іздеу сөзін енгізіңіз", "Назар аударыңыз");
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = GetSearchQuery();
                    
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SearchTerm", $"%{txtSearch.Text}%");
                        
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvResults.DataSource = dt;

                        lblResults.Text = $"Іздеу нәтижелері: {dt.Rows.Count} табылды";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Іздеу кезінде қате орын алды: {ex.Message}", "Қате");
            }
        }

        private string GetSearchQuery()
        {
            return cmbSearchType.SelectedIndex switch
            {
                1 => @"
                    SELECT 
                        DriverID as 'ID',
                        FullName as 'Аты-жөні',
                        IIN as 'ЖСН',
                        LicenseNumber as 'Құқық нөмірі',
                        Phone as 'Телефон',
                        Email as 'Электронды пошта'
                    FROM Drivers 
                    WHERE FullName LIKE @SearchTerm OR IIN LIKE @SearchTerm OR LicenseNumber LIKE @SearchTerm
                    ORDER BY FullName",
                
                2 => @"
                    SELECT 
                        v.VehicleID as 'ID',
                        v.PlateNumber as 'Мемл. нөмірі',
                        v.Model as 'Модель',
                        v.Color as 'Түсі',
                        v.Year as 'Жылы',
                        d.FullName as 'Иесі'
                    FROM Vehicles v
                    INNER JOIN Drivers d ON v.DriverID = d.DriverID
                    WHERE v.PlateNumber LIKE @SearchTerm OR v.Model LIKE @SearchTerm OR d.FullName LIKE @SearchTerm
                    ORDER BY v.PlateNumber",
                
                3 => @"
                    SELECT 
                        v.ViolationID as 'ID',
                        v.ViolationDate as 'Күні',
                        d.FullName as 'Жүргізуші',
                        v.ViolationType as 'Бұзушылық түрі',
                        v.Location as 'Орны',
                        v.FineAmount as 'Айыппұл (₸)',
                        v.Status as 'Мәртебесі'
                    FROM Violations v
                    INNER JOIN Drivers d ON v.DriverID = d.DriverID
                    WHERE v.ViolationType LIKE @SearchTerm OR v.Location LIKE @SearchTerm OR d.FullName LIKE @SearchTerm
                    ORDER BY v.ViolationDate DESC",
                
                4 => @"
                    SELECT 
                        InspectorID as 'ID',
                        FullName as 'Аты-жөні',
                        BadgeNumber as 'Жеке нөмірі',
                        Position as 'Лауазымы',
                        IIN as 'ЖСН'
                    FROM Inspectors 
                    WHERE FullName LIKE @SearchTerm OR BadgeNumber LIKE @SearchTerm OR Position LIKE @SearchTerm
                    ORDER BY FullName",
                
                _ => @"
                    SELECT 'Driver' as 'Түр', DriverID as 'ID', FullName as 'Аты-жөні', IIN as 'ЖСН' FROM Drivers WHERE FullName LIKE @SearchTerm OR IIN LIKE @SearchTerm
                    UNION ALL
                    SELECT 'Vehicle' as 'Түр', VehicleID as 'ID', PlateNumber as 'Аты-жөні', Model as 'ЖСН' FROM Vehicles WHERE PlateNumber LIKE @SearchTerm OR Model LIKE @SearchTerm
                    UNION ALL
                    SELECT 'Violation' as 'Түр', ViolationID as 'ID', ViolationType as 'Аты-жөні', Location as 'ЖСН' FROM Violations WHERE ViolationType LIKE @SearchTerm OR Location LIKE @SearchTerm
                    UNION ALL
                    SELECT 'Inspector' as 'Түр', InspectorID as 'ID', FullName as 'Аты-жөні', Position as 'ЖСН' FROM Inspectors WHERE FullName LIKE @SearchTerm OR Position LIKE @SearchTerm
                    ORDER BY Түр, Аты-жөні"
            };
        }

        private void BtnQuickSearch_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            string searchType = button.Tag.ToString();

            switch (searchType)
            {
                case "Төленбеген айыппұлдар":
                    cmbSearchType.SelectedIndex = 3;
                    txtSearch.Text = "Төленбеген";
                    break;
                case "Соңғы 7 күн":
                    cmbSearchType.SelectedIndex = 3;
                    txtSearch.Text = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
                    break;
                case "Аға инспекторлар":
                    cmbSearchType.SelectedIndex = 4;
                    txtSearch.Text = "Аға";
                    break;
                case "Жоғары айыппұлдар":
                    cmbSearchType.SelectedIndex = 3;
                    txtSearch.Text = "10000";
                    break;
            }

            PerformSearch();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1200, 700);
            this.Name = "FormSearch";
            this.ResumeLayout(false);
        }
    }
}