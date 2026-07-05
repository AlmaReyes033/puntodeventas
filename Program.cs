using Punto.Forms;
using puntodeventas;
using System;
using System.Windows.Forms;

namespace Punto
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}

