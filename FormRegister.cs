using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormRegister : Form
    {
        private TextBox txtFullName, txtIIN, txtLicense, txtAddress, txtPhone, txtEmail, txtPassword, txtConfirmPassword;
        private DateTimePicker dtpBirthDate;
        private Button btnRegister, btnCancel;
        private CheckBox chkAgreement;

        public FormRegister()
        {
            InitializeComponent();
            SetupModernDesign();
        }

        private void SetupModernDesign()
        {
            this.Text = "Тіркелу - Жол қозғалысы қауіпсіздігі";
            this.Size = new Size(500, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(37, 99, 235)
            };

            Label titleLabel = new Label
            {
                Text = "🚗 ЖҮРГІЗУШІ ТІРКЕЛУІ",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                AutoSize = true
            };

            Label subtitleLabel = new Label
            {
                Text = "Жаңа аккаунтты тіркеу",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(200, 220, 255),
                Location = new Point(20, 55),
                AutoSize = true
            };

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(subtitleLabel);

            // Основная панель
            Panel mainPanel = new Panel
            {
                Location = new Point(25, 120),
                Size = new Size(450, 520),
                BackColor = Color.White,
                AutoScroll = true
            };

            int yPos = 20;

            // Поля формы
            CreateLabel(mainPanel, "Аты-жөні*", 20, ref yPos);
            txtFullName = CreateTextBox(mainPanel, "Толық аты-жөніңіз", 20, ref yPos);

            CreateLabel(mainPanel, "ЖСН (ИИН)*", 20, ref yPos);
            txtIIN = CreateTextBox(mainPanel, "12 сандық жеке сәйкестендіру нөмірі", 20, ref yPos);
            txtIIN.MaxLength = 12;
            txtIIN.KeyPress += (s, e) => {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            CreateLabel(mainPanel, "Құқық нөмірі*", 20, ref yPos);
            txtLicense = CreateTextBox(mainPanel, "KZ123456 форматы", 20, ref yPos);

            CreateLabel(mainPanel, "Туған күні*", 20, ref yPos);
            dtpBirthDate = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, yPos),
                Size = new Size(410, 30),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Now.AddYears(-18),
                Value = DateTime.Now.AddYears(-25)
            };
            mainPanel.Controls.Add(dtpBirthDate);
            yPos += 40;

            CreateLabel(mainPanel, "Мекен-жай", 20, ref yPos);
            txtAddress = CreateTextBox(mainPanel, "Толық пошта мекен-жайы", 20, ref yPos);

            CreateLabel(mainPanel, "Телефон*", 20, ref yPos);
            txtPhone = CreateTextBox(mainPanel, "+77001234567", 20, ref yPos);

            CreateLabel(mainPanel, "Электронды пошта", 20, ref yPos);
            txtEmail = CreateTextBox(mainPanel, "example@mail.kz", 20, ref yPos);

            CreateLabel(mainPanel, "Құпия сөз*", 20, ref yPos);
            txtPassword = CreateTextBox(mainPanel, "", 20, ref yPos);
            txtPassword.PasswordChar = '●';

            CreateLabel(mainPanel, "Құпия сөзді растау*", 20, ref yPos);
            txtConfirmPassword = CreateTextBox(mainPanel, "", 20, ref yPos);
            txtConfirmPassword.PasswordChar = '●';

            // Соглашение
            chkAgreement = new CheckBox
            {
                Text = "Мен жобалық шарттармен келісемін",
                Font = new Font("Segoe UI", 9),
                Location = new Point(20, yPos + 10),
                Size = new Size(410, 25),
                Checked = true
            };
            mainPanel.Controls.Add(chkAgreement);
            yPos += 45;

            // Кнопки
            btnRegister = new Button
            {
                Text = "✅ ТІРКЕЛУ",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(20, yPos),
                Size = new Size(410, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            btnCancel = new Button
            {
                Text = "Артқа",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, yPos + 55),
                Size = new Size(410, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(51, 65, 85),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            mainPanel.Controls.Add(btnRegister);
            mainPanel.Controls.Add(btnCancel);

            this.Controls.Add(headerPanel);
            this.Controls.Add(mainPanel);
        }

        private void CreateLabel(Panel parent, string text, int x, ref int yPos)
        {
            Label label = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(x, yPos),
                AutoSize = true
            };
            parent.Controls.Add(label);
            yPos += 25;
        }

        private TextBox CreateTextBox(Panel parent, string placeholder, int x, ref int yPos)
        {
            TextBox textBox = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(x, yPos),
                Size = new Size(410, 35),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Добавляем плейсхолдер
            textBox.Enter += (s, e) => {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            };

            // Инициализация плейсхолдера
            if (!string.IsNullOrEmpty(placeholder))
            {
                textBox.Text = placeholder;
                textBox.ForeColor = Color.Gray;
            }

            parent.Controls.Add(textBox);
            yPos += 40;
            return textBox;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    // Проверяем, существует ли уже водитель с таким ИИН
                    string checkQuery = "SELECT COUNT(*) FROM Drivers WHERE IIN = @IIN";
                    using (var checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@IIN", txtIIN.Text);
                        int existingCount = (int)checkCmd.ExecuteScalar();

                        if (existingCount > 0)
                        {
                            MessageBox.Show("Бұл ЖСН бойынша жүргізуші тіркелген!", "Қате", 
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Добавляем водителя
                    string driverQuery = @"
                        INSERT INTO Drivers (FullName, BirthDate, LicenseNumber, Address, Phone, Email, PaidTotal, IIN)
                        VALUES (@FullName, @BirthDate, @LicenseNumber, @Address, @Phone, @Email, 0, @IIN);
                        SELECT SCOPE_IDENTITY();";

                    int driverId;
                    using (var driverCmd = new SqlCommand(driverQuery, conn))
                    {
                        driverCmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                        driverCmd.Parameters.AddWithValue("@BirthDate", dtpBirthDate.Value);
                        driverCmd.Parameters.AddWithValue("@LicenseNumber", txtLicense.Text);
                        driverCmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? DBNull.Value : txtAddress.Text);
                        driverCmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                        driverCmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : txtEmail.Text);
                        driverCmd.Parameters.AddWithValue("@IIN", txtIIN.Text);

                        driverId = Convert.ToInt32(driverCmd.ExecuteScalar());
                    }

                    // Добавляем пользователя
                    string userQuery = @"
                        INSERT INTO Users (IIN, Password, UserRole, DriverID, IsActive)
                        VALUES (@IIN, @Password, 'Driver', @DriverID, 1)";

                    using (var userCmd = new SqlCommand(userQuery, conn))
                    {
                        userCmd.Parameters.AddWithValue("@IIN", txtIIN.Text);
                        userCmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                        userCmd.Parameters.AddWithValue("@DriverID", driverId);

                        userCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("✅ Тіркелу сәтті аяқталды!\n\nЕнді жүйеге кіре аласыз.", "Сәтті", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Тіркелу кезінде қате орын алды: {ex.Message}", "Қате", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || txtFullName.Text == "Толық аты-жөніңіз")
            {
                ShowError("Аты-жөніңізді енгізіңіз");
                return false;
            }

            if (txtIIN.Text.Length != 12 || txtIIN.Text == "12 сандық жеке сәйкестендіру нөмірі")
            {
                ShowError("ЖСН 12 саннан тұруы керек");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLicense.Text) || txtLicense.Text == "KZ123456 форматы")
            {
                ShowError("Құқық нөмірін енгізіңіз");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text) || txtPhone.Text == "+77001234567")
            {
                ShowError("Телефон нөмірін енгізіңіз");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowError("Құпия сөзді енгізіңіз");
                return false;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                ShowError("Құпия сөздер сәйкес емес");
                return false;
            }

            if (!chkAgreement.Checked)
            {
                ShowError("Жобалық шарттармен келісуіңіз керек");
                return false;
            }

            return true;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Толтыру қатесі", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(500, 700);
            this.Name = "FormRegister";
            this.ResumeLayout(false);
        }
    }
}