using System;
using System.Drawing;
using System.Windows.Forms;

namespace RoadSafetyApp
{
    public partial class FormSettings : Form
    {
        public FormSettings()
        {
            InitializeComponent();
            SetupModernDesign();
        }

        private void SetupModernDesign()
        {
            this.Text = "⚙️ Жүйе параметрлері";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(100, 116, 139)
            };

            Label lblTitle = new Label
            {
                Text = "⚙️ ЖҮЙЕ ПАРАМЕТРЛЕРІ",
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
                Location = new Point(820, 15),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(btnClose);

            // Основная панель настроек
            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true
            };

            int yPos = 30;

            // Секция общих настроек
            var generalSection = CreateSection("🌐 Жалпы параметрлер", mainPanel, ref yPos);
            CreateSetting(generalSection, "Жүйе атауы:", "Жол қозғалысы қауіпсіздігі ИС", 20);
            CreateSetting(generalSection, "Валюта:", "₸ (Теңге)", 60);
            CreateSetting(generalSection, "Тіл:", "Қазақша", 100);

            // Секция безопасности
            yPos += 180;
            var securitySection = CreateSection("🔐 Қауіпсіздік", mainPanel, ref yPos);
            CreateSetting(securitySection, "Құпия сөз күші:", "Орташа", 20);
            CreateSetting(securitySection, "Сессия уақыты:", "30 минут", 60);
            CreateSetting(securitySection, "Максимум кіру әрекеті:", "5", 100);

            // Секция уведомлений
            yPos += 180;
            var notificationSection = CreateSection("🔔 Ескертулер", mainPanel, ref yPos);
            CreateSwitchSetting(notificationSection, "Email ескертулер:", true, 20);
            CreateSwitchSetting(notificationSection, "SMS ескертулер:", false, 60);
            CreateSwitchSetting(notificationSection, "Төленбеген айыппұлдар туралы:", true, 100);

            // Секция резервного копирования
            yPos += 180;
            var backupSection = CreateSection("💾 Резервтік көшірме", mainPanel, ref yPos);
            CreateSetting(backupSection, "Соңғы резервтік көшірме:", "2024-01-15 14:30", 20);
            CreateSetting(backupSection, "Келесі резервтік көшірме:", "2024-01-16 02:00", 60);

            Button btnBackup = new Button
            {
                Text = "🔄 Қазір резервтік көшірме жасау",
                Font = new Font("Segoe UI", 10),
                Location = new Point(30, 100),
                Size = new Size(250, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnBackup.FlatAppearance.BorderSize = 0;
            btnBackup.Click += (s, e) => MessageBox.Show("Резервтік көшірме жасау әзірленуде", "Ақпарат");
            backupSection.Controls.Add(btnBackup);

            // Панель действий
            Panel actionPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            Button btnSave = new Button
            {
                Text = "💾 Параметрлерді сақтау",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(30, 20),
                Size = new Size(200, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) => MessageBox.Show("Параметрлер сәтті сақталды!", "Сәтті");

            Button btnReset = new Button
            {
                Text = "🔄 Бастапқыға қайтару",
                Font = new Font("Segoe UI", 11),
                Location = new Point(250, 20),
                Size = new Size(200, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Click += (s, e) => MessageBox.Show("Параметрлер бастапқы мәндерге қайтарылды", "Ақпарат");

            actionPanel.Controls.Add(btnSave);
            actionPanel.Controls.Add(btnReset);

            this.Controls.AddRange(new Control[] { mainPanel, actionPanel, headerPanel });
        }

        private Panel CreateSection(string title, Panel parent, ref int yPos)
        {
            Panel section = new Panel
            {
                Location = new Point(30, yPos),
                Size = new Size(800, 150),
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(15, 15),
                AutoSize = true
            };

            section.Controls.Add(lblTitle);
            parent.Controls.Add(section);

            yPos += 160;
            return section;
        }

        private void CreateSetting(Panel section, string label, string value, int y)
        {
            Label lbl = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(30, y),
                AutoSize = true
            };

            TextBox txt = new TextBox
            {
                Text = value,
                Font = new Font("Segoe UI", 10),
                Location = new Point(200, y - 3),
                Size = new Size(300, 25),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            section.Controls.Add(lbl);
            section.Controls.Add(txt);
        }

        private void CreateSwitchSetting(Panel section, string label, bool isChecked, int y)
        {
            Label lbl = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(30, y),
                AutoSize = true
            };

            CheckBox chk = new CheckBox
            {
                Checked = isChecked,
                Location = new Point(200, y),
                Size = new Size(20, 20)
            };

            Label status = new Label
            {
                Text = isChecked ? "Қосылған" : "Өшірілген",
                Font = new Font("Segoe UI", 9),
                ForeColor = isChecked ? Color.FromArgb(34, 197, 94) : Color.FromArgb(100, 116, 139),
                Location = new Point(230, y + 2),
                AutoSize = true
            };

            section.Controls.Add(lbl);
            section.Controls.Add(chk);
            section.Controls.Add(status);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(900, 700);
            this.Name = "FormSettings";
            this.ResumeLayout(false);
        }
    }
}