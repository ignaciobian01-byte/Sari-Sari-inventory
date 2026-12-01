using SariSariStoreDataLogic;

namespace SariSariBusinessLogic
{
    public interface IInventoryService
    {
        List<Product> GetAllProducts();
        Product GetProduct(int id);                       // InventoryException kung wala
        Product AddProduct(string name, decimal price, int stock, string unit, int reorderLevel);
        Product UpdateProduct(int id, string name, decimal price);
        Product StockIn(int id, int quantity);            // restock
        Product StockOut(int id, int quantity);           // benta
        Product DeleteProduct(int id);
        List<Product> GetLowStockProducts();
    }
}
