using AutoServiceApp.Data;
using AutoServiceApp.UI;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceApp;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        try
        {
            using var context = new AppDbContext();
            context.Database.Migrate();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось подготовить базу данных.\r\n\r\n{ex.Message}",
                "Ошибка запуска",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm());
    }
}
