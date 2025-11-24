using System;
using System.Windows.Forms;

namespace RoadSafetyApp
{
    internal static class Program
    {
        // Ағымдағы пайдаланушы үшін глобалды айнымалылар
        public static string CurrentIIN { get; set; }
        public static string CurrentUserRole { get; set; }
        public static int? CurrentDriverID { get; set; }
        public static int? CurrentInspectorID { get; set; }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Алдымен кіру формасын көрсетеміз
            using (FormLogin loginForm = new FormLogin())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Пайдаланушы деректерін сақтаймыз
                    CurrentIIN = loginForm.LoggedInIIN;
                    CurrentUserRole = loginForm.UserRole;
                    CurrentDriverID = loginForm.DriverID;
                    CurrentInspectorID = loginForm.InspectorID;

                    // Рөліне қарай негізгі форманы іске қосамыз
                    switch (CurrentUserRole)
                    {
                        case "Driver":
                            Application.Run(new FormDriverDashboard());
                            break;
                        case "Inspector":
                            Application.Run(new FormInspectorDashboard());
                            break;
                        case "Admin":
                            Application.Run(new FormMain());
                            break;
                        default:
                            MessageBox.Show("Белгісіз пайдаланушы рөлі!", "Қате");
                            break;
                    }
                }
            }
        }
    }
}