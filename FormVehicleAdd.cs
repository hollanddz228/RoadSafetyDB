using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace RoadSafetyApp
{
    public partial class FormVehicleAdd : Form
    {
        private ComboBox cmbDriver;
        private TextBox txtPlateNumber, txtModel, txtBrand, txtColor, txtVIN, txtEngineNumber;
        private NumericUpDown numYear, numEngineVolume;
        private Button btnSave, btnCancel, btnUploadPhoto, btnTakePhoto, btnRemovePhoto;
        private Label lblDriver, lblPlateNumber, lblModel, lblBrand, lblColor, lblYear, lblVIN, lblEngineNumber, lblEngineVolume, lblPhoto;
        private PictureBox picVehicle;
        private Panel panelPhotoControls;
        private byte[] vehiclePhoto;

        public FormVehicleAdd()
        {
            InitializeComponent();
            SetupModernDesign();
            LoadDrivers();
        }

        private void SetupModernDesign()
        {
            this.Text = "🚗 Жаңа көлік қосу";
            this.Size = new Size(900, 700); // Уменьшил высоту для лучшего отображения
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(32, 32, 32);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(50, 120, 200)
            };

            Label lblTitle = new Label
            {
                Text = "🚗 ЖАҢА КӨЛІК ҚОСУ",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            headerPanel.Controls.Add(lblTitle);

            // Основной контейнер с прокруткой
            Panel mainContainer = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(45, 45, 45)
            };

            // Основной контент
            Panel contentPanel = new Panel
            {
                Size = new Size(860, 550), // Фиксированная высота для контента
                BackColor = Color.FromArgb(45, 45, 45),
                Padding = new Padding(20)
            };

            // Левая панель - форма
            Panel formPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(500, 500),
                BackColor = Color.Transparent
            };

            // Правая панель - фото
            Panel photoPanel = new Panel
            {
                Location = new Point(520, 0),
                Size = new Size(340, 500),
                BackColor = Color.Transparent
            };

            // === ЛЕВАЯ ПАНЕЛЬ - ФОРМА ===

            // Водитель
            lblDriver = new Label
            {
                Text = "👤 Жүргізуші: *",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(0, 20),
                Size = new Size(200, 25),
                ForeColor = Color.White
            };

            cmbDriver = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(0, 50),
                Size = new Size(480, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            // Номерной знак
            lblPlateNumber = new Label
            {
                Text = "🔢 Мемлекеттік нөмірі: *",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(0, 100),
                Size = new Size(250, 25),
                ForeColor = Color.White
            };

            txtPlateNumber = new TextBox
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(0, 130),
                Size = new Size(480, 35),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.LightGreen,
                BorderStyle = BorderStyle.FixedSingle,
                CharacterCasing = CharacterCasing.Upper,
                PlaceholderText = "01K777ABC"
            };

            // Бренд и модель в одной строке
            Panel brandModelPanel = new Panel
            {
                Location = new Point(0, 180),
                Size = new Size(480, 80),
                BackColor = Color.Transparent
            };

            lblBrand = new Label
            {
                Text = "🏭 Бренді: *",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(0, 0),
                Size = new Size(120, 25),
                ForeColor = Color.White
            };

            txtBrand = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(0, 30),
                Size = new Size(230, 35),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Toyota"
            };

            lblModel = new Label
            {
                Text = "🚙 Моделі: *",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(250, 0),
                Size = new Size(120, 25),
                ForeColor = Color.White
            };

            txtModel = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(250, 30),
                Size = new Size(230, 35),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Camry"
            };

            brandModelPanel.Controls.AddRange(new Control[] { lblBrand, txtBrand, lblModel, txtModel });

            // Цвет и год в одной строке
            Panel colorYearPanel = new Panel
            {
                Location = new Point(0, 270),
                Size = new Size(480, 80),
                BackColor = Color.Transparent
            };

            lblColor = new Label
            {
                Text = "🎨 Түсі: *",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(0, 0),
                Size = new Size(120, 25),
                ForeColor = Color.White
            };

            txtColor = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(0, 30),
                Size = new Size(230, 35),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Ақ"
            };

            lblYear = new Label
            {
                Text = "📅 Шығарылған жылы: *",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(250, 0),
                Size = new Size(200, 25),
                ForeColor = Color.White
            };

            numYear = new NumericUpDown
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(250, 30),
                Size = new Size(230, 35),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                Minimum = 1990,
                Maximum = DateTime.Now.Year + 1,
                Value = DateTime.Now.Year
            };

            colorYearPanel.Controls.AddRange(new Control[] { lblColor, txtColor, lblYear, numYear });

            // VIN код
            lblVIN = new Label
            {
                Text = "🔑 VIN коды:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(0, 360),
                Size = new Size(200, 25),
                ForeColor = Color.White
            };

            txtVIN = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(0, 390),
                Size = new Size(480, 35),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "JTDKB20U187001234",
                CharacterCasing = CharacterCasing.Upper
            };

            Panel enginePanel = new Panel
    {
        Location = new Point(0, 440),
        Size = new Size(480, 80),
        BackColor = Color.Transparent
    };

    lblEngineNumber = new Label
    {
        Text = "🔧 Қозғалтқыш нөмірі:",
        Font = new Font("Segoe UI", 11, FontStyle.Bold),
        Location = new Point(0, 0),
        Size = new Size(200, 25),
        ForeColor = Color.White
    };

    txtEngineNumber = new TextBox
    {
        Font = new Font("Segoe UI", 10),
        Location = new Point(0, 30),
        Size = new Size(230, 35),
        BackColor = Color.FromArgb(60, 60, 60),
        ForeColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle,
        PlaceholderText = "2AZ123456"
    };

    lblEngineVolume = new Label
    {
        Text = "⚙️ Қозғалтқыш көлемі (л):",
        Font = new Font("Segoe UI", 11, FontStyle.Bold),
        Location = new Point(250, 0),
        Size = new Size(220, 25),
        ForeColor = Color.White
    };

    numEngineVolume = new NumericUpDown
    {
        Font = new Font("Segoe UI", 10),
        Location = new Point(250, 30),
        Size = new Size(230, 35),
        BackColor = Color.FromArgb(60, 60, 60),
        ForeColor = Color.White,
        Minimum = 0.5m,
        Maximum = 10.0m,
        Value = 2.0m,
        DecimalPlaces = 1,
        Increment = 0.1m
    };

    enginePanel.Controls.AddRange(new Control[] { lblEngineNumber, txtEngineNumber, lblEngineVolume, numEngineVolume });

    // Обновите форму, добавив enginePanel
    formPanel.Controls.AddRange(new Control[] {
        lblDriver, cmbDriver, lblPlateNumber, txtPlateNumber,
        brandModelPanel, colorYearPanel, lblVIN, txtVIN, enginePanel
    });

            // === ПРАВАЯ ПАНЕЛЬ - ФОТО ===

            lblPhoto = new Label
            {
                Text = "📸 Көлік суреті",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(0, 20),
                Size = new Size(300, 30),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            picVehicle = new PictureBox
            {
                Location = new Point(20, 60),
                Size = new Size(300, 200),
                BackColor = Color.FromArgb(60, 60, 60),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            picVehicle.Paint += (s, e) =>
            {
                if (picVehicle.Image == null)
                {
                    e.Graphics.DrawString("🚗\nКөлік суреті жоқ\nСурет жүктеу үшін төмендегі\nбатырманы басыңыз", 
                        new Font("Segoe UI", 10), Brushes.Gray, new RectangleF(0, 0, picVehicle.Width, picVehicle.Height), 
                        new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                }
            };

            // Панель управления фото
            panelPhotoControls = new Panel
            {
                Location = new Point(20, 280),
                Size = new Size(300, 120),
                BackColor = Color.Transparent
            };

            btnUploadPhoto = new Button
            {
                Text = "📁 Сурет жүктеу",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(0, 0),
                Size = new Size(140, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnUploadPhoto.FlatAppearance.BorderSize = 0;
            btnUploadPhoto.Click += BtnUploadPhoto_Click;

            btnTakePhoto = new Button
            {
                Text = "📷 Камера",
                Font = new Font("Segoe UI", 10),
                Location = new Point(150, 0),
                Size = new Size(140, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnTakePhoto.FlatAppearance.BorderSize = 0;
            btnTakePhoto.Click += BtnTakePhoto_Click;

            btnRemovePhoto = new Button
            {
                Text = "🗑️ Суретті жою",
                Font = new Font("Segoe UI", 10),
                Location = new Point(0, 50),
                Size = new Size(290, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnRemovePhoto.FlatAppearance.BorderSize = 0;
            btnRemovePhoto.Click += BtnRemovePhoto_Click;

            // Информация о фото
            Label lblPhotoInfo = new Label
            {
                Text = "💡 Ұсыныс: 300x200 пиксель\nJPEG, PNG форматы\nМакс. өлшем: 2MB",
                Font = new Font("Segoe UI", 8),
                Location = new Point(0, 90),
                Size = new Size(290, 40),
                ForeColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            panelPhotoControls.Controls.AddRange(new Control[] { 
                btnUploadPhoto, btnTakePhoto, btnRemovePhoto, lblPhotoInfo 
            });

            // Добавляем элементы на панели
            formPanel.Controls.AddRange(new Control[] {
                lblDriver, cmbDriver, lblPlateNumber, txtPlateNumber,
                brandModelPanel, colorYearPanel, lblVIN, txtVIN
            });

            photoPanel.Controls.AddRange(new Control[] {
                lblPhoto, picVehicle, panelPhotoControls
            });

            contentPanel.Controls.AddRange(new Control[] { formPanel, photoPanel });

            // === КНОПКИ СОХРАНЕНИЯ/ОТМЕНЫ - ТЕПЕРЬ ВИДИМЫЕ ===
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                BackColor = Color.FromArgb(50, 50, 50)
            };

            btnSave = new Button
            {
                Text = "💾 САҚТАУ",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(200, 50),
                Location = new Point(200, 15),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "❌ БОЛДЫРМАУ",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(200, 50),
                Location = new Point(450, 15),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;

            buttonPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });

            // Собираем все вместе
            mainContainer.Controls.Add(contentPanel);
            this.Controls.AddRange(new Control[] { mainContainer, buttonPanel, headerPanel });
        }

        private void LoadDrivers()
        {
            try
            {
                using var conn = Database.GetConnection();
                string query = "SELECT DriverID, FullName, LicenseNumber FROM Drivers ORDER BY FullName";
                var cmd = new SqlCommand(query, conn);
                
                conn.Open();
                var reader = cmd.ExecuteReader();
                
                cmbDriver.Items.Clear();
                while (reader.Read())
                {
                    cmbDriver.Items.Add(new DriverItem
                    { 
                        Id = (int)reader["DriverID"], 
                        Name = $"{reader["FullName"]} ({reader["LicenseNumber"]})"
                    });
                }
                cmbDriver.DisplayMember = "Name";
                cmbDriver.ValueMember = "Id";

                if (cmbDriver.Items.Count > 0)
                    cmbDriver.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Жүргізушілерді жүктеу кезінде қате: {ex.Message}", "Қате", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUploadPhoto_Click(object sender, EventArgs e)
{
    using (OpenFileDialog openFileDialog = new OpenFileDialog())
    {
        openFileDialog.Filter = "Сурет файлдары (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
        openFileDialog.Title = "Көлік суретін таңдау";
        
        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                var fileInfo = new FileInfo(openFileDialog.FileName);
                if (fileInfo.Length > 2 * 1024 * 1024) // 2MB лимит
                {
                    MessageBox.Show("Суреттің өлшемі 2MB-тан аспауы керек!", "Өлшем шектеуі", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Загружаем фото как массив байтов
                vehiclePhoto = File.ReadAllBytes(openFileDialog.FileName);
                
                // Показываем превью
                using (var ms = new MemoryStream(vehiclePhoto))
                {
                    picVehicle.Image = Image.FromStream(ms);
                }

                MessageBox.Show("Сурет сәтті жүктелді! ✅", "Сәтті", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Суретті жүктеу кезінде қате: {ex.Message}", "Қате", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

        private void BtnTakePhoto_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Камера функциясы әзірленуде... 📷\nУақытша сурет жүктеу функциясын пайдаланыңыз.", 
                "Ақпарат", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRemovePhoto_Click(object sender, EventArgs e)
        {
            if (picVehicle.Image != null)
            {
                if (MessageBox.Show("Суретті жоюға сенімдісіз бе?", "Растау", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    picVehicle.Image = null;
                    vehiclePhoto = null;
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
{
    if (!ValidateForm())
        return;

    try
    {
        using var conn = Database.GetConnection();
        
        string query = @"INSERT INTO Vehicles (DriverID, PlateNumber, Brand, Model, Color, Year, VIN, EngineNumber, EngineVolume, Photo, CreatedDate)
                       VALUES (@DriverID, @PlateNumber, @Brand, @Model, @Color, @Year, @VIN, @EngineNumber, @EngineVolume, @Photo, GETDATE())";

        var cmd = new SqlCommand(query, conn);
        
        // Проверка на null для SelectedItem
        if (cmbDriver.SelectedItem == null)
        {
            MessageBox.Show("Жүргізушіні таңдаңыз!", "Қате", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        
        var selectedDriver = (DriverItem)cmbDriver.SelectedItem;
        
        cmd.Parameters.AddWithValue("@DriverID", selectedDriver.Id);
        
        // Ограничиваем длину номера до 15 символов
        string plateNumber = txtPlateNumber.Text.Trim().ToUpper();
        if (plateNumber.Length > 15)
            plateNumber = plateNumber.Substring(0, 15);
        cmd.Parameters.AddWithValue("@PlateNumber", plateNumber);
        
        cmd.Parameters.AddWithValue("@Brand", txtBrand.Text.Trim());
        cmd.Parameters.AddWithValue("@Model", txtModel.Text.Trim());
        cmd.Parameters.AddWithValue("@Color", txtColor.Text.Trim());
        cmd.Parameters.AddWithValue("@Year", (int)numYear.Value);
        
        // Безопасная обработка nullable полей
        cmd.Parameters.AddWithValue("@VIN", 
            string.IsNullOrWhiteSpace(txtVIN.Text) ? (object)DBNull.Value : txtVIN.Text.Trim());
        
        cmd.Parameters.AddWithValue("@EngineNumber", 
            string.IsNullOrWhiteSpace(txtEngineNumber.Text) ? (object)DBNull.Value : txtEngineNumber.Text.Trim());
        
        cmd.Parameters.AddWithValue("@EngineVolume", numEngineVolume.Value);
        
        // Безопасная обработка фото
        if (vehiclePhoto != null && vehiclePhoto.Length > 0)
        {
            cmd.Parameters.AddWithValue("@Photo", vehiclePhoto);
        }
        else
        {
            cmd.Parameters.AddWithValue("@Photo", DBNull.Value);
        }

        conn.Open();
        int result = cmd.ExecuteNonQuery();

        if (result > 0)
        {
            MessageBox.Show($"🚗 Көлік сәтті қосылды!\n\n" +
                          $"Нөмірі: {plateNumber}\n" +
                          $"Моделі: {txtBrand.Text} {txtModel.Text}\n" +
                          $"Иесі: {selectedDriver.Name}", 
                          "Сәтті 🎉", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
    catch (SqlException ex) when (ex.Number == 2627) // Duplicate key
    {
        MessageBox.Show("Бұл мемлекеттік нөмірі бар көлік бұрыннан тіркелген! ❌", 
            "Қате", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    catch (SqlException ex) when (ex.Number == 8152) // String length exceeded
    {
        MessageBox.Show("Мәтін өрісі тым ұзын!", "Қате", 
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Сақтау кезінде қате: {ex.Message}", "Қате", 
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}


        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Барлық енгізілген ақпарат жойылады. Шығуға сенімдісіз бе?", 
                "Растау", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private bool ValidateForm()
        {
            if (cmbDriver.SelectedItem == null)
            {
                MessageBox.Show("Жүргізушіні таңдаңыз! 👤", "Толтырылмаған өріс", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDriver.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPlateNumber.Text))
            {
                MessageBox.Show("Мемлекеттік нөмірін енгізіңіз! 🔢", "Толтырылмаған өріс", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPlateNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtBrand.Text))
            {
                MessageBox.Show("Көлік брендін енгізіңіз! 🏭", "Толтырылмаған өріс", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBrand.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Көлік моделін енгізіңіз! 🚙", "Толтырылмаған өріс", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtModel.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtColor.Text))
            {
                MessageBox.Show("Көлік түсін енгізіңіз! 🎨", "Толтырылмаған өріс", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtColor.Focus();
                return false;
            }

            return true;
        }

        private Image CompressImage(Image image, long quality)
        {
            var encoderParameters = new EncoderParameters(1);
            encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, quality);
            
            var jpegCodec = GetEncoder(ImageFormat.Jpeg);
            
            using (var ms = new MemoryStream())
            {
                image.Save(ms, jpegCodec, encoderParameters);
                return Image.FromStream(ms);
            }
        }

        private ImageCodecInfo GetEncoder(ImageFormat format)
        {
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();
            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                    return codec;
            }
            return null;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(900, 700);
            this.Name = "FormVehicleAdd";
            this.ResumeLayout(false);
        }
    }

    // Вспомогательный класс для ComboBox
    public class DriverItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        
        public override string ToString()
        {
            return Name;
        }
    }
}