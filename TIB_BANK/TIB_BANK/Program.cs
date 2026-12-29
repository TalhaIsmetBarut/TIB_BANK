using System;
using System.Windows.Forms;
using TIB_BANK.Data;
using TIB_BANK.Forms;

namespace TIB_BANK
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                DbHelper.EnsureDatabaseReady();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanı bağlantısı başlatılamadı:\n" + ex.Message,
                    "TIB BANK - Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FrmGiris());
        }
    }
}
