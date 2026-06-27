using ITInventory.Data;
using ITInventory.Forms;

namespace ITInventory;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            DatabaseHelper.Initialize();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message + "\n\nУстановите Microsoft Access Database Engine:\n" +
                "https://www.microsoft.com/download/details.aspx?id=54920",
                "Ошибка базы данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        while (true)
        {
            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            Application.Run(new MainForm());
            return;
        }
    }
}
