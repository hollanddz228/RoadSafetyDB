using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormViolationEdit : Form
    {
        private int violationID;
        private ComboBox cmbStatus;
        private TextBox txtLocation, txtFineAmount;
        private Label lblInfo;

        public FormViolationEdit(int violationID)
        {
            this.violationID = violationID;
            InitializeComponent();
            SetupModernDesign();
            LoadViolationData();
        }

        private void SetupModernDesign()
        {
            this.Text = "Редактирование нарушения";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(37, 99, 235)
            };

            Label titleLabel = new Label
            {
                Text = "✏️ Редактирование нарушения",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                AutoSize = true
            };

            headerPanel.Controls.Add(titleLabel);

            // Основная панель
            Panel contentPanel = new Panel
            {
                Location = new Point(20, 90),
                Size = new Size(450, 310),
                BackColor = Color.White
            };

            int yPos = 20;

            // Информация о нарушении
            lblInfo = new Label
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(20, yPos),
                Size = new Size(410, 80),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };
            yPos += 100;

            // Место нарушения
            Label lblLocation = new Label
            {
                Text = "Место нарушения:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            yPos += 30;

            txtLocation = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, yPos),
                Size = new Size(410, 30)
            };
            yPos += 50;

            // Сумма штрафа
            Label lblFine = new Label
            {
                Text = "Сумма штрафа (₸):",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            yPos += 30;

            txtFineAmount = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, yPos),
                Size = new Size(200, 30)
            };
            yPos += 50;

            // Статус
            Label lblStatus = new Label
            {
                Text = "Статус:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            yPos += 30;

            cmbStatus = new ComboBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, yPos),
                Size = new Size(250, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new object[] { "Не оплачен", "Оплачен", "В обработке", "Отменен" });

            contentPanel.Controls.AddRange(new Control[] {
                lblInfo, lblLocation, txtLocation, lblFine, txtFineAmount, lblStatus, cmbStatus
            });

            // Кнопки
            Panel buttonPanel = new Panel
            {
                Location = new Point(20, 410),
                Size = new Size(450, 50),
                BackColor = Color.Transparent
            };

            Button btnSave = new Button
            {
                Text = "💾 Сохранить",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(215, 45),
                Location = new Point(0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            Button btnCancel = new Button
            {
                Text = "Отмена",
                Font = new Font("Segoe UI", 11),
                Size = new Size(215, 45),
                Location = new Point(235, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(51, 65, 85),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Controls.Add(btnCancel);

            this.Controls.Add(headerPanel);
            this.Controls.Add(contentPanel);
            this.Controls.Add(buttonPanel);
        }

        private void LoadViolationData()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT v.ViolationDate, v.ViolationType, v.Location, v.FineAmount, v.Status,
                               d.FullName as DriverName, d.LicenseNumber,
                               veh.PlateNumber
                        FROM Violations v
                        INNER JOIN Drivers d ON v.DriverID = d.DriverID
                        LEFT JOIN Vehicles veh ON v.VehicleID = veh.VehicleID
                        WHERE v.ViolationID = @ViolationID";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ViolationID", violationID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                DateTime date = reader.GetDateTime(0);
                                string type = reader.GetString(1);
                                string location = reader.GetString(2);
                                decimal fine = reader.GetDecimal(3);
                                string status = reader.GetString(4);
                                string driverName = reader.GetString(5);
                                string license = reader.GetString(6);
                                string plate = reader.IsDBNull(7) ? "Н/Д" : reader.GetString(7);

                                lblInfo.Text = $"Дата: {date:dd.MM.yyyy HH:mm}\n" +
                                             $"Тип: {type}\n" +
                                             $"Водитель: {driverName} ({license})\n" +
                                             $"ТС: {plate}";

                                txtLocation.Text = location;
                                txtFineAmount.Text = fine.ToString();
                                cmbStatus.SelectedItem = status;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
                this.Close();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Укажите место нарушения!", "Ошибка");
                return;
            }

            if (!decimal.TryParse(txtFineAmount.Text, out decimal fineAmount) || fineAmount <= 0)
            {
                MessageBox.Show("Введите корректную сумму штрафа!", "Ошибка");
                return;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус!", "Ошибка");
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Violations 
                                   SET Location = @Location, 
                                       FineAmount = @FineAmount, 
                                       Status = @Status
                                   WHERE ViolationID = @ViolationID";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim());
                        cmd.Parameters.AddWithValue("@FineAmount", fineAmount);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ViolationID", violationID);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Изменения сохранены!", "Успех", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(500, 500);
            this.Name = "FormViolationEdit";
            this.ResumeLayout(false);
        }
    }
}