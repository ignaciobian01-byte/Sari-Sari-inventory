using SariSariBusinessLogic;
using SariSariStoreDataLogic;

namespace SariSariStoreWinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        string connectionString =
            Environment.GetEnvironmentVariable("SARI_SARI_SQL")
            ?? @"Server=(localdb)\MSSQLLocalDB;Database=SariSariStore;Trusted_Connection=True;TrustServerCertificate=True;";

        IInventoryService service;
        try
        {
            service = new InventoryService(new SqlProductRepository(connectionString));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hindi makakonekta sa database: " + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm(service));
    }
}