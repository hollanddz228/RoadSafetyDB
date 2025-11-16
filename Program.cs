using System;
using System.Windows.Forms;

namespace RoadSafetyApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain()); // ← ИЗМЕНИТЕ Form1 на FormMain
        }
    }
}