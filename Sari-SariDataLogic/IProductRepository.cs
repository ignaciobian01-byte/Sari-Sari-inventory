namespace SariSariStoreDataLogic
{
    public interface IProductRepository
    {
        List<Product> GetAll();
        Product? GetById(int id);
        List<Product> GetLowStock();   // stock <= reorder level
        int Add(Product product);      // ibinabalik ang bagong Id
        void Update(Product product);
        void Delete(int id);
    }
}
