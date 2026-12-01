using System;
using System.Windows.Forms;

namespace MonitorProdutividade
{
    // Ponto de entrada da aplicação
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Deixa a interface nítida em telas de alta resolução (High DPI)
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
