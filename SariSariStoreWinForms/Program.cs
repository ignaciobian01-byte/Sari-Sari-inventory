using SariSariBusinessLogic;
using SariSariStoreDataLogic;

namespace SariSariStoreWinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        string path = Environment.GetEnvironmentVariable("SARI_SARI_JSON")
                      ?? Path.Combine(AppContext.BaseDirectory, "products.json");

        IInventoryService service;
        try
        {
            service = new InventoryService(new JsonProductRepository(path));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hindi mabuksan ang JSON file: " + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm(service));
    }
}