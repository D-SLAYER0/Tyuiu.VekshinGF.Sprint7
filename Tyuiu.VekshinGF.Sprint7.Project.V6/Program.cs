using System;
using System.Windows.Forms;

namespace Tyuiu.VekshinGF.Sprint7.Project.V6
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMainClinic_VGF());
        }
    }
}
