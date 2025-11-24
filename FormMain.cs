using System;
using System.Drawing;
using System.Windows.Forms;

namespace RoadSafetyApp
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            SetupModernDesign();
        }

        private void SetupModernDesign()
        {
            this.Text = "ЖҚҚ Жүйесі - Әкімші панелі";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Жоғарғы панель
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            Label titleLabel = new Label
            {
                Text = "🚔 ЖҚҚ БАСҚАРУ ЖҮЙЕСІ",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(30, 20),
                AutoSize = true
            };

            Label subtitleLabel = new Label
            {
                Text = $"👤 Әкімші: {Program.CurrentIIN}",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(30, 60),
                AutoSize = true
            };

            Button btnLogout = new Button
            {
                Text = "Шығу",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 45),
                Location = new Point(840, 27),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { Application.Exit(); };
            
            // Кнопка для установки ИИН
    Button btnSetIIN = new Button
    {
        Text = "🆔 ИИН орнату",
        Font = new Font("Segoe UI", 9, FontStyle.Bold),
        Size = new Size(130, 35),
        Location = new Point(520, 27),
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(34, 197, 94),
        ForeColor = Color.White,
        Cursor = Cursors.Hand
    };
    btnSetIIN.FlatAppearance.BorderSize = 0;
    btnSetIIN.Click += (s, e) => DatabaseHelper.GenerateRandomIINForDrivers();

    // Кнопка для установки паролей
    Button btnSetPasswords = new Button
    {
        Text = "🔑 Пароль орнату",
        Font = new Font("Segoe UI", 9, FontStyle.Bold),
        Size = new Size(130, 35),
        Location = new Point(660, 27),
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(139, 92, 246),
        ForeColor = Color.White,
        Cursor = Cursors.Hand
    };
    btnSetPasswords.FlatAppearance.BorderSize = 0;
    btnSetPasswords.Click += (s, e) => DatabaseHelper.SetDriverPasswords();

    headerPanel.Controls.Add(titleLabel);
    headerPanel.Controls.Add(subtitleLabel);
    headerPanel.Controls.Add(btnLogout);
    headerPanel.Controls.Add(btnSetIIN);
    headerPanel.Controls.Add(btnSetPasswords);

            // Карточкалар панелі
            Panel cardsPanel = new Panel
            {
                Location = new Point(40, 140),
                Size = new Size(920, 500),
                BackColor = Color.Transparent
            };

            // Карточкаларды жасау
            var btnDrivers = CreateModernCard(
                "👥 ЖҮРГІЗУШІЛЕР",
                "Жүргізушілерді басқару",
                "Қарау, қосу және өңдеу",
                Color.FromArgb(37, 99, 235),
                0, 0
            );
            btnDrivers.Click += (s, e) => new FormDrivers().ShowDialog();

            var btnVehicles = CreateModernCard(
                "🚗 ТРАНСПОРТ",
                "Көліктерді басқару",
                "Транспорттық құралдар базасы",
                Color.FromArgb(34, 197, 94),
                310, 0
            );
            btnVehicles.Click += (s, e) => new FormVehicles().ShowDialog();

            var btnInspectors = CreateModernCard(
                "👮 ИНСПЕКТОРЛАР",
                "Инспекторларды басқару",
                "ЖҚҚ қызметкерлері",
                Color.FromArgb(168, 85, 247),
                620, 0
            );
            btnInspectors.Click += (s, e) => new FormInspectors().ShowDialog();

            var btnFines = CreateModernCard(
                "📋 АЙЫППҰЛДАР",
                "Барлық бұзушылықтар",
                "Жол ережелерін бұзудың толық базасы",
                Color.FromArgb(220, 38, 38),
                0, 170
            );
            btnFines.Click += (s, e) => new FormFines().ShowDialog();

            var btnUnpaid = CreateModernCard(
                "💰 ТӨЛЕНБЕГЕНДЕР",
                "Төленбеген айыппұлдар",
                "Төлемді талап ететіндер",
                Color.FromArgb(249, 115, 22),
                310, 170
            );
            btnUnpaid.Click += (s, e) => new FormUnpaid().ShowDialog();

            var btnSearch = CreateModernCard(
                "🔍 ІЗДЕУ",
                "Кеңейтілген іздеу",
                "Барлық деректер базасы бойынша іздеу",
                Color.FromArgb(14, 165, 233),
                620, 170
            );
            btnSearch.Click += (s, e) => new FormSearch().ShowDialog();

            var btnReports = CreateModernCard(
                "📊 ЕСЕПТЕР",
                "Статистика және аналитика",
                "Бұзушылықтар бойынша есептер",
                Color.FromArgb(139, 92, 246),
                0, 340
            );
            btnReports.Click += (s, e) => new FormReports().ShowDialog();

            var btnSettings = CreateModernCard(
                "⚙️ БАПТАУЛАР",
                "Жүйе параметрлері",
                "Конфигурация және параметрлер",
                Color.FromArgb(100, 116, 139),
                310, 340
            );
            btnSettings.Click += (s, e) => new FormSettings().ShowDialog();

            var btnUsers = CreateModernCard(
                "🔐 ПАЙДАЛАНУШЫЛАР",
                "Қол жеткізуді басқару",
                "Жүйе тіркелгілері",
                Color.FromArgb(236, 72, 153),
                620, 340
            );
            btnUsers.Click += (s, e) => new FormUsers().ShowDialog();

            cardsPanel.Controls.Add(btnDrivers);
            cardsPanel.Controls.Add(btnVehicles);
            cardsPanel.Controls.Add(btnInspectors);
            cardsPanel.Controls.Add(btnFines);
            cardsPanel.Controls.Add(btnUnpaid);
            cardsPanel.Controls.Add(btnSearch);
            cardsPanel.Controls.Add(btnReports);
            cardsPanel.Controls.Add(btnSettings);
            cardsPanel.Controls.Add(btnUsers);

            this.Controls.Add(headerPanel);
            this.Controls.Add(cardsPanel);
        }

        private Panel CreateModernCard(string title, string subtitle, string description, Color color, int x, int y)
        {
            Panel card = new Panel
            {
                Size = new Size(290, 150),
                Location = new Point(x, y),
                BackColor = color,
                Cursor = Cursors.Hand
            };

            // Түртіспе әсері
            card.MouseEnter += (s, e) => {
                card.BackColor = ControlPaint.Dark(color, 0.1f);
            };
            card.MouseLeave += (s, e) => {
                card.BackColor = color;
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(255, 255, 255, 200),
                Location = new Point(20, 55),
                AutoSize = true
            };

            Label lblDescription = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(255, 255, 255, 150),
                Location = new Point(20, 85),
                Size = new Size(250, 50)
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblSubtitle);
            card.Controls.Add(lblDescription);

            return card;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1000, 700);
            this.Name = "FormMain";
            this.ResumeLayout(false);
        }
    }
}