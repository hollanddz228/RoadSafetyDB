using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RoadSafetyApp
{
    public static class DatabaseHelper
    {
        public static void SetDriverPasswords()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    
                    // Устанавливаем стандартный пароль для всех водителей
                    string updateQuery = @"
                        UPDATE Users 
                        SET Password = '123456'
                        WHERE UserRole = 'Driver' AND (Password IS NULL OR Password = '')";

                    using (var cmd = new SqlCommand(updateQuery, conn))
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();
                        MessageBox.Show($"Парольдер орнатылды: {rowsAffected} жүргізуші", "Ақпарат");
                    }

                    // Показать информацию о паролях
                    ShowDriverPasswords(conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Парольдерді орнату қатесі: {ex.Message}", "Қате");
            }
        }

        private static void ShowDriverPasswords(SqlConnection conn)
        {
            string selectQuery = @"
                SELECT u.IIN, u.Password, d.FullName, d.Phone
                FROM Users u
                LEFT JOIN Drivers d ON u.DriverID = d.DriverID
                WHERE u.UserRole = 'Driver'";

            using (var cmd = new SqlCommand(selectQuery, conn))
            using (var reader = cmd.ExecuteReader())
            {
                string result = "Жүргізушілердің парольдері:\n\n";
                
                while (reader.Read())
                {
                    string iin = reader["IIN"].ToString();
                    string password = reader["Password"].ToString();
                    string fullName = reader["FullName"].ToString();
                    string phone = reader["Phone"]?.ToString() ?? "Жоқ";
                    
                    result += $"👤 {fullName}\n";
                    result += $"🆔 ИИН: {iin}\n";
                    result += $"🔐 Пароль: {password}\n";
                    result += $"📞 Телефон: {phone}\n";
                    result += "─".PadRight(40, '─') + "\n";
                }
                
                if (result == "Жүргізушілердің парольдері:\n\n")
                {
                    result = "Ешқандай жүргізуші табылмады";
                }
                
                MessageBox.Show(result, "Парольдер тізімі");
            }
        }

        public static void GenerateRandomIINForDrivers()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    
                    string updateQuery = @"
                        UPDATE Drivers 
                        SET IIN = 
                            RIGHT('000000000000' + 
                                  CAST(ABS(CAST(CAST(NEWID() AS VARBINARY) AS BIGINT)) AS NVARCHAR(20)), 12)
                        WHERE IIN IS NULL OR IIN = ''";

                    using (var cmd = new SqlCommand(updateQuery, conn))
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();
                        MessageBox.Show($"Сәтті жаңартылды: {rowsAffected} жүргізушіге ИИН тағайындалды", "Ақпарат");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ИИН тағайындау қатесі: {ex.Message}", "Қате");
            }
        }
    }
}