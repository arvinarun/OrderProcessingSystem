using System;
using System.Windows.Forms;
using OrderProcessingSystem.Forms;

namespace OrderProcessingSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new FrmLogin());
        }
    }
}