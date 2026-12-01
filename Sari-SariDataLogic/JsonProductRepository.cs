using System.Text.Json;

namespace SariSariStoreDataLogic
{
    // Iniimbak ang mga produkto sa isang JSON file. Walang kailangang database server.
    public class JsonProductRepository : IProductRepository
    {
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        private readonly string _filePath;
        private readonly List<Product> _products;

        public JsonProductRepository(string filePath)
        {
            _filePath = Path.GetFullPath(filePath);

            string? folder = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);

            _products = Load();
        }

        public List<Product> GetAll() =>
            _products.OrderBy(p => p.Id).Select(Clone).ToList();

        public List<Product> GetLowStock() =>
            _products.Where(p => p.StockQuantity <= p.ReorderLevel)
                     .OrderBy(p => p.StockQuantity).ThenBy(p => p.Id)
                     .Select(Clone).ToList();

        public Product? GetById(int id)
        {
            var found = _products.FirstOrDefault(p => p.Id == id);
            return found is null ? null : Clone(found);
        }

        public int Add(Product product)
        {
            int newId = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;
            var copy = Clone(product);
            copy.Id = newId;
            _products.Add(copy);
            Save();
            return newId;
        }

        public void Update(Product product)
        {
            int index = _products.FindIndex(p => p.Id == product.Id);
            if (index < 0) return;

            _products[index] = Clone(product);
            Save();
        }

        public void Delete(int id)
        {
            if (_products.RemoveAll(p => p.Id == id) > 0)
                Save();
        }

        private List<Product> Load()
        {
            if (!File.Exists(_filePath))
                return new List<Product>();

            try
            {
                string json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Product>();

                return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"Sira ang JSON file '{_filePath}': {ex.Message}", ex);
            }
        }

        // Isusulat muna sa temporary file bago palitan ang totoo, para hindi masira ang data kung maputol ang pagsulat.
        private void Save()
        {
            string tempPath = _filePath + ".tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(_products, Options));
            File.Move(tempPath, _filePath, overwrite: true);
        }

        private static Product Clone(Product p) => new Product
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            Unit = p.Unit,
            ReorderLevel = p.ReorderLevel
        };
    }
}
