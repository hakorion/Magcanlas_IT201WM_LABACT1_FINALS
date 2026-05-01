using System;
using System.Windows.Forms;
using Magcanlas_IT201WM_LABACT1_FINALS;

namespace SmartParkingSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}