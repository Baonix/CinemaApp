using System;
using System.IO;
using System.Windows.Forms;

namespace CinemaApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            OfficeOpenXml.ExcelPackage.License.SetNonCommercialPersonal("CinemaApp");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}