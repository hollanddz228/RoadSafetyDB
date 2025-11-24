using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public partial class FormViolationAdd : Form
    {
        private TextBox txtLicenseSearch, txtPlateNumber, txtLocation, txtFineAmount;
        private ComboBox cmbViolationType, cmbVehicle;
        private DateTimePicker dtpViolationDate;
        private Label lblDriverInfo;
        private int? selectedDriverID;

        public FormViolationAdd()
        {
            InitializeComponent();
            SetupModernDesign();
        }

        private void SetupModernDesign()
        {
            this.Text = "Выписать новое нарушение";
            this.Size = new Size(600, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(220, 38, 38)
            };

            Label titleLabel = new Label
            {
                Text = "📝 Новое нарушение ПДД",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 25),
                AutoSize = true
            };

            headerPanel.Controls.Add(titleLabel);

            // Основная панель
            Panel contentPanel = new Panel
            {
                Location = new Point(20, 100),
                Size = new Size(550, 520),
                BackColor = Color.White,
                AutoScroll = true
            };

            int yPos = 20;

            // Поиск водителя
            Label lblSearchTitle = new Label
            {
                Text = "1. Найти водителя",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            yPos += 35;

            txtLicenseSearch = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, yPos),
                Size = new Size(350, 30),
                PlaceholderText = "Введите номер прав или ФИО"
            };

            Button btnSearchDriver = new Button
            {
                Text = "🔍 Найти",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(380, yPos - 2),
                Size = new Size(130, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSearchDriver.FlatAppearance.BorderSize = 0;
            btnSearchDriver.Click += BtnSearchDriver_Click;
            yPos += 45;

            lblDriverInfo = new Label
            {
                Text = "Водитель не выбран",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(20, yPos),
                Size = new Size(510, 40),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            yPos += 60;

            // Выбор транспортного средства
            Label lblVehicle = new Label
            {
                Text = "2. Транспортное средство",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            yPos += 35;

            cmbVehicle = new ComboBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, yPos),
                Size = new Size(510, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Enabled = false
            };
            cmbVehicle.Items.Add("Сначала выберите водителя");
            cmbVehicle.SelectedIndex = 0;
            yPos += 50;

            // Тип нарушения
            Label lblType = new Label
            {
                Text = "3. Тип нарушения",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            yPos += 35;

            cmbViolationType = new ComboBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, yPos),
                Size = new Size(510, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbViolationType.Items.AddRange(new object[] {
                "Превышение скорости",
                "Проезд на красный свет",
                "Парковка в неположенном месте",
                "Непристегнутый ремень",
                "Разговор по телефону",
                "Нарушение разметки",
                "Выезд на встречную полосу",
                "Проезд под запрещающий знак"
            });
            cmbViolationType.SelectedIndex = 0;
            cmbViolationType.SelectedIndexChanged += (s, e) => UpdateFineAmount();
            yPos += 50;

            // Место нарушения
            Label lblLocation = new Label
            {
                Text = "4. Место нарушения",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            yPos += 35;

            txtLocation = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, yPos),
                Size = new Size(510, 30),
                PlaceholderText = "Например: пр. Кабанбай батыра, 15"
            };
            yPos += 50;

            // Дата нарушения
            Label lblDate = new Label
            {
                Text = "5. Дата и время",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            yPos += 35;

            dtpViolationDate = new DateTimePicker
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, yPos),
                Size = new Size(510, 30),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm"
            };
            yPos += 50;

            // Сумма штрафа
            Label lblFine = new Label
            {
                Text = "6. Сумма штрафа (₸)",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, yPos),
                AutoSize = true
            };
            yPos += 35;

            txtFineAmount = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(20, yPos),
                Size = new Size(510, 30),
                Text = "10000"
            };
            yPos += 50;

            contentPanel.Controls.AddRange(new Control[] {
                lblSearchTitle, txtLicenseSearch, btnSearchDriver, lblDriverInfo,
                lblVehicle, cmbVehicle,
                lblType, cmbViolationType,
                lblLocation, txtLocation,
                lblDate, dtpViolationDate,
                lblFine, txtFineAmount
            });

            // Кнопки
            Panel buttonPanel = new Panel
            {
                Location = new Point(20, 630),
                Size = new Size(550, 50),
                BackColor = Color.Transparent
            };

            Button btnSave = new Button
            {
                Text = "✅ Выписать штраф",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(260, 45),
                Location = new Point(0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            Button btnCancel = new Button
            {
                Text = "Отмена",
                Font = new Font("Segoe UI", 11),
                Size = new Size(260, 45),
                Location = new Point(280, 0),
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

        private void UpdateFineAmount()
        {
            var fines = new System.Collections.Generic.Dictionary<string, int>
            {
                { "Превышение скорости", 10000 },
                { "Проезд на красный свет", 15000 },
                { "Парковка в неположенном месте", 5000 },
                { "Непристегнутый ремень", 3000 },
                { "Разговор по телефону", 5000 },
                { "Нарушение разметки", 7000 },
                { "Выезд на встречную полосу", 20000 },
                { "Проезд под запрещающий знак", 8000 }
            };

            string type = cmbViolationType.SelectedItem?.ToString();
            if (type != null && fines.ContainsKey(type))
            {
                txtFineAmount.Text = fines[type].ToString();
            }
        }

        private void BtnSearchDriver_Click(object sender, EventArgs e)
        {
            string search = txtLicenseSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                MessageBox.Show("Введите номер прав или ФИО водителя!", "Внимание");
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT DriverID, FullName, LicenseNumber, Phone, Address 
                                   FROM Drivers 
                                   WHERE LicenseNumber LIKE @Search OR FullName LIKE @Search";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", $"%{search}%");
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                selectedDriverID = reader.GetInt32(0);
                                string fullName = reader.GetString(1);
                                string license = reader.GetString(2);
                                string phone = reader.IsDBNull(3) ? "" : reader.GetString(3);

                                lblDriverInfo.Text = $"✅ {fullName}\nПрава: {license} | Тел: {phone}";
                                lblDriverInfo.ForeColor = Color.FromArgb(34, 197, 94);

                                LoadVehicles(selectedDriverID.Value);
                            }
                            else
                            {
                                MessageBox.Show("Водитель не найден!", "Результат поиска");
                                selectedDriverID = null;
                                lblDriverInfo.Text = "❌ Водитель не найден";
                                lblDriverInfo.ForeColor = Color.Red;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка");
            }
        }

        private void LoadVehicles(int driverID)
        {
            try
            {
                cmbVehicle.Items.Clear();
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT VehicleID, PlateNumber, Model, Color, Year FROM Vehicles WHERE DriverID = @DriverID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DriverID", driverID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int vehicleID = reader.GetInt32(0);
                                string plate = reader.GetString(1);
                                string model = reader.GetString(2);
                                string color = reader.GetString(3);
                                int year = reader.GetInt32(4);

                                var item = new VehicleItem
                                {
                                    VehicleID = vehicleID,
                                    DisplayText = $"{plate} - {model} ({color}, {year})"
                                };
                                cmbVehicle.Items.Add(item);
                            }
                        }
                    }
                }

                if (cmbVehicle.Items.Count > 0)
                {
                    cmbVehicle.SelectedIndex = 0;
                    cmbVehicle.Enabled = true;
                }
                else
                {
                    cmbVehicle.Items.Add("У водителя нет зарегистрированных ТС");
                    cmbVehicle.SelectedIndex = 0;
                    cmbVehicle.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ТС: {ex.Message}", "Ошибка");
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!selectedDriverID.HasValue)
            {
                MessageBox.Show("Выберите водителя!", "Ошибка");
                return;
            }

            if (cmbVehicle.SelectedItem == null || !(cmbVehicle.SelectedItem is VehicleItem))
            {
                MessageBox.Show("Выберите транспортное средство!", "Ошибка");
                return;
            }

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

            try
            {
                var vehicle = (VehicleItem)cmbVehicle.SelectedItem;

                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Violations 
                                   (DriverID, VehicleID, InspectorID, ViolationDate, ViolationType, Location, FineAmount, Status)
                                   VALUES (@DriverID, @VehicleID, @InspectorID, @ViolationDate, @ViolationType, @Location, @FineAmount, @Status)";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DriverID", selectedDriverID.Value);
                        cmd.Parameters.AddWithValue("@VehicleID", vehicle.VehicleID);
                        cmd.Parameters.AddWithValue("@InspectorID", Program.CurrentInspectorID);
                        cmd.Parameters.AddWithValue("@ViolationDate", dtpViolationDate.Value);
                        cmd.Parameters.AddWithValue("@ViolationType", cmbViolationType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim());
                        cmd.Parameters.AddWithValue("@FineAmount", fineAmount);
                        cmd.Parameters.AddWithValue("@Status", "Не оплачен");

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Нарушение успешно зарегистрировано!", "Успех", 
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
            this.ClientSize = new Size(600, 700);
            this.Name = "FormViolationAdd";
            this.ResumeLayout(false);
        }

        private class VehicleItem
        {
            public int VehicleID { get; set; }
            public string DisplayText { get; set; }
            public override string ToString() => DisplayText;
        }
    }
}