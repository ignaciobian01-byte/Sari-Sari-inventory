using SariSariStoreDataLogic;
using SariSariBusinessLogic.Exceptions;

namespace SariSariBusinessLogic
{
    public class InventoryService : IInventoryService
    {
        private readonly IProductRepository _repo;

        public InventoryService(IProductRepository repo) => _repo = repo;

        public List<Product> GetAllProducts() => _repo.GetAll();

        public Product GetProduct(int id) =>
            _repo.GetById(id) ?? throw new InventoryException($"Walang produktong may numerong {id}.");

        public Product AddProduct(string name, decimal price, int stock, string unit, int reorderLevel)
        {
            name = name.Trim();
            if (name.Length == 0) throw new InventoryException("Kailangan may pangalan ang produkto.");
            if (price < 0) throw new InventoryException("Hindi pwedeng negatibo ang presyo.");
            if (stock < 0) throw new InventoryException("Hindi pwedeng negatibo ang stock.");
            if (reorderLevel < 0) throw new InventoryException("Hindi pwedeng negatibo ang reorder level.");

            if (_repo.GetAll().Any(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
                throw new InventoryException($"Meron nang '{name}' sa listahan.");

            var product = new Product
            {
                Name = name,
                Price = price,
                StockQuantity = stock,
                Unit = string.IsNullOrWhiteSpace(unit) ? "pcs" : unit.Trim(),
                ReorderLevel = reorderLevel
            };
            product.Id = _repo.Add(product);
            return product;
        }

        public Product UpdateProduct(int id, string name, decimal price)
        {
            var product = GetProduct(id);
            name = name.Trim();
            if (name.Length == 0) throw new InventoryException("Kailangan may pangalan ang produkto.");
            if (price < 0) throw new InventoryException("Hindi pwedeng negatibo ang presyo.");

            if (_repo.GetAll().Any(p => p.Id != id && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
                throw new InventoryException($"Meron nang '{name}' sa listahan.");

            product.Name = name;
            product.Price = price;
            _repo.Update(product);
            return product;
        }

        public Product StockIn(int id, int quantity)
        {
            if (quantity <= 0) throw new InventoryException("Dapat higit sa 0 ang dami.");
            var product = GetProduct(id);
            product.StockQuantity += quantity;
            _repo.Update(product);
            return product;
        }

        public Product StockOut(int id, int quantity)
        {
            if (quantity <= 0) throw new InventoryException("Dapat higit sa 0 ang dami.");
            var product = GetProduct(id);
            if (quantity > product.StockQuantity)
                throw new InventoryException($"Kulang ang stock ng '{product.Name}'. {product.StockQuantity} {product.Unit} na lang ang natitira.");
            product.StockQuantity -= quantity;
            _repo.Update(product);
            return product;
        }

        public Product DeleteProduct(int id)
        {
            var product = GetProduct(id);
            _repo.Delete(id);
            return product;
        }

        public List<Product> GetLowStockProducts() =>
            _repo.GetLowStock();
    }
}
