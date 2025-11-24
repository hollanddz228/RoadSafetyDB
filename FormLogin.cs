using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormLogin : Form
    {
        public string LoggedInIIN { get; private set; }
        public string UserRole { get; private set; }
        public int? DriverID { get; private set; }
        public int? InspectorID { get; private set; }

        public FormLogin()
        {
            InitializeComponent();
            SetupModernDesign();
        }

        private void SetupModernDesign()
        {
            // Форманы баптау
            this.Text = "Жүйеге кіру - ЖҚҚ МИ";
            this.Size = new Size(450, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Тақырып панелі
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.FromArgb(37, 99, 235)
            };

            Label titleLabel = new Label
            {
                Text = "🚔 ЖҚҚ ЖҮЙЕСІ",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(110, 30)
            };

            Label subtitleLabel = new Label
            {
                Text = "Жол қозғалысы қауіпсіздігінің мемлекеттік инспекциясы",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 220, 255),
                AutoSize = true,
                Location = new Point(55, 70)
            };

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(subtitleLabel);

            // Мазмұн панелі
            Panel contentPanel = new Panel
            {
                Location = new Point(50, 140),
                Size = new Size(350, 350),
                BackColor = Color.White
            };

            // "ИИН" белгісі
            Label lblIIN = new Label
            {
                Text = "ИИН (жеке сәйкестендіру нөмірі)",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(20, 30),
                AutoSize = true
            };

            // ИИН енгізу өрісі
            TextBox txtIIN = new TextBox
            {
                Name = "txtIIN",
                Font = new Font("Segoe UI", 12),
                Location = new Point(20, 60),
                Size = new Size(310, 35),
                BorderStyle = BorderStyle.FixedSingle,
                MaxLength = 12
            };
            txtIIN.KeyPress += (s, e) =>
            {
                // Тек сандарды қабылдау
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            // "Құпия сөз" белгісі
            Label lblPassword = new Label
            {
                Text = "Құпия сөз",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(20, 110),
                AutoSize = true
            };

            // Құпия сөз енгізу өрісі
            TextBox txtPassword = new TextBox
            {
                Name = "txtPassword",
                Font = new Font("Segoe UI", 12),
                Location = new Point(20, 140),
                Size = new Size(310, 35),
                PasswordChar = '●',
                BorderStyle = BorderStyle.FixedSingle
            };

            // Кіру батырмасы
            Button btnLogin = new Button
            {
                Text = "КІРУ",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(20, 200),
                Size = new Size(310, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += (s, e) => BtnLogin_Click(txtIIN, txtPassword);

            // Болдырмау батырмасы
            Button btnCancel = new Button
            {
                Text = "Болдырмау",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 255),
                Size = new Size(310, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(51, 65, 85),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            // В методе SetupModernDesign() после btnCancel добавьте:

Button btnRegister = new Button
{
    Text = "📝 Тіркелу",
    Font = new Font("Segoe UI", 9),
    Location = new Point(20, 300),
    Size = new Size(310, 35),
    FlatStyle = FlatStyle.Flat,
    BackColor = Color.FromArgb(34, 197, 94),
    ForeColor = Color.White,
    Cursor = Cursors.Hand
};
btnRegister.FlatAppearance.BorderSize = 0;
btnRegister.Click += (s, e) => 
{
    using (FormRegister registerForm = new FormRegister())
    {
        if (registerForm.ShowDialog() == DialogResult.OK)
        {
            MessageBox.Show("Енді жүйеге кіре аласыз!", "Тіркелу сәтті", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
};

            contentPanel.Controls.Add(lblIIN);
            contentPanel.Controls.Add(txtIIN);
            contentPanel.Controls.Add(lblPassword);
            contentPanel.Controls.Add(txtPassword);
            contentPanel.Controls.Add(btnLogin);
            contentPanel.Controls.Add(btnCancel);
            contentPanel.Controls.Add(btnRegister);

            // Ескерту
            Label hintLabel = new Label
            {
                Text = "💡 Сынақ: 000000000000 / 123456 (Әкімші)\n      900515300123 / 123456 (Жүргізуші)",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray,
                Location = new Point(50, 500),
                AutoSize = true
            };

            this.Controls.Add(headerPanel);
            this.Controls.Add(contentPanel);
            this.Controls.Add(hintLabel);

            // Enter пернесі арқылы кіру
            txtPassword.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                    BtnLogin_Click(txtIIN, txtPassword);
            };
        }

        private void BtnLogin_Click(TextBox txtIIN, TextBox txtPassword)
        {
            string iin = txtIIN.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(iin) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("ИИН мен құпия сөзді енгізіңіз!", "Қате", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (iin.Length != 12)
            {
                MessageBox.Show("ИИН 12 таңбадан тұруы керек!", "Қате", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT UserID, IIN, UserRole, DriverID, InspectorID, IsActive 
                        FROM Users 
                        WHERE IIN = @IIN AND Password = @Password";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IIN", iin);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bool isActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                                
                                if (!isActive)
                                {
                                    MessageBox.Show("Сіздің тіркелгіңіз бұғатталған!", 
                                        "Қол жеткізу тыйым салынды", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                                LoggedInIIN = reader.GetString(reader.GetOrdinal("IIN"));
                                UserRole = reader.GetString(reader.GetOrdinal("UserRole"));
                                
                                if (!reader.IsDBNull(reader.GetOrdinal("DriverID")))
                                    DriverID = reader.GetInt32(reader.GetOrdinal("DriverID"));
                                
                                if (!reader.IsDBNull(reader.GetOrdinal("InspectorID")))
                                    InspectorID = reader.GetInt32(reader.GetOrdinal("InspectorID"));

                                // Соңғы кіру уақытын жаңарту
                                reader.Close();
                                string updateQuery = "UPDATE Users SET LastLogin = GETDATE() WHERE IIN = @IIN";
                                using (var updateCmd = new SqlCommand(updateQuery, conn))
                                {
                                    updateCmd.Parameters.AddWithValue("@IIN", iin);
                                    updateCmd.ExecuteNonQuery();
                                }

                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("ИИН немесе құпия сөз қате!", 
                                    "Кіру қатесі", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtPassword.Clear();
                                txtIIN.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Қосылу қатесі: {ex.Message}", 
                    "Қате", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(450, 600);
            this.Name = "FormLogin";
            this.ResumeLayout(false);
        }
    }
}