using System.Text;
using SariSariBusinessLogic;
using SariSariStoreDataLogic;
using SariSariBusinessLogic.Exceptions;

namespace SariSariStore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8; // para lumabas ang ₱

            // lagayan or storage: JSON file (walang kailangang database).
            // Palitan ang location gamit ang SARI_SARI_JSON environment variable.
            string jsonPath = Environment.GetEnvironmentVariable("SARI_SARI_JSON") ?? "products.json";

            IInventoryService service;
            try
            {
                service = new InventoryService(new JsonProductRepository(jsonPath));
                Console.WriteLine($"Gumagamit ng JSON file: {Path.GetFullPath(jsonPath)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hindi mabuksan ang JSON file: " + ex.Message);
                Console.WriteLine("Tingnan ang SARI_SARI_JSON at siguraduhing pwedeng sulatan ang folder.");
                return;
            }
            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("=== Sari-Sari Store Inventory ===");
                Console.WriteLine("1. Magdagdag ng Produkto");
                Console.WriteLine("2. I-update ang Produkto (pangalan / presyo)");
                Console.WriteLine("3. Restock / Benta");
                Console.WriteLine("4. Ulat ng paubos na stock");
                Console.WriteLine("5. Burahin ang Produkto");
                Console.WriteLine("6. Listahan ng lahat ng produkto");
                Console.WriteLine("7. Lumabas");

                int choice = ReadInt("Pumili ng option: ");

                try
                {
                    switch (choice)
                    {
                        case 1: AddProduct(service); break;
                        case 2: UpdateProduct(service); break;
                        case 3: ChangeStock(service); break;
                        case 4: LowStockReport(service); break;
                        case 5: DeleteProduct(service); break;
                        case 6: ListProducts(service); break;
                        case 7:
                            Console.WriteLine("Naka-save na lahat. Salamat po, paalam!");
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Maling option.");
                            break;
                    }
                }
                catch (InventoryException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        static void AddProduct(IInventoryService service)
        {
            string name = ReadString("Pangalan ng produkto (hal. Lucky Me Pancit Canton): ");
            decimal price = ReadDecimal("Presyo bawat isa (₱): ");
            string unit = ReadString("Yunit (pcs, sachet, pack, bote...): ");
            int stock = ReadInt("Ilan ang stock ngayon: ");
            int reorder = ReadInt("Kailan mag-re-restock? (ilan na lang ang natitira): ");

            var product = service.AddProduct(name, price, stock, unit, reorder);
            Console.WriteLine($"Naidagdag ang '{product.Name}' (numero {product.Id}).");
        }

        static void UpdateProduct(IInventoryService service)
        {
            var product = ChooseProduct(service, "Alin ang gusto mong i-update?");
            if (product is null) return;

            string name = ReadString("Bagong pangalan: ");
            decimal price = ReadDecimal("Bagong presyo (₱): ");

            service.UpdateProduct(product.Id, name, price);
            Console.WriteLine("Na-update na ang produkto.");
        }

        static void ChangeStock(IInventoryService service)
        {
            Console.WriteLine("Stock editor");
            Console.WriteLine("1. Restock (dagdag, galing palengke/supplier)");
            Console.WriteLine("2. Benta (bawas, nabili ng suki)");
            int action = ReadInt("Pumili ng option: ");

            if (action != 1 && action != 2)
            {
                Console.WriteLine("Maling option.");
                return;
            }

            string verb = action == 1 ? "i-restock" : "ibenta";
            var product = ChooseProduct(service, $"Alin ang gusto mong {verb}?");
            if (product is null) return;

            int quantity = ReadInt($"Ilang {product.Unit}: ");

            if (action == 1)
            {
                var updated = service.StockIn(product.Id, quantity);
                Console.WriteLine("Na-restock na.");
                Console.WriteLine($"'{updated.Name}' ay may {updated.StockQuantity} {updated.Unit} na ngayon.");
            }
            else
            {
                var updated = service.StockOut(product.Id, quantity);
                decimal total = product.Price * quantity;
                Console.WriteLine($"Nabenta! Total: ₱{total:0.00} ({quantity} x ₱{product.Price:0.00})");
                Console.WriteLine($"'{updated.Name}' ay may {updated.StockQuantity} {updated.Unit} na lang.");
                if (updated.StockQuantity <= updated.ReorderLevel)
                    Console.WriteLine("Paubos na! Oras na para mag-restock.");
            }
        }

        static void DeleteProduct(IInventoryService service)
        {
            var product = ChooseProduct(service, "Alin ang gusto mong burahin?");
            if (product is null) return;

            Console.WriteLine($"Burahin ang '{product.Name}' (stock: {product.StockQuantity})? Hindi na ito mababawi. (y/n)");
            string? answer = Console.ReadLine();
            if (!string.Equals(answer?.Trim(), "y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Kinansela. Walang nabura.");
                return;
            }

            var deleted = service.DeleteProduct(product.Id);
            Console.WriteLine($"Nabura na ang '{deleted.Name}'.");
        }

        static void ListProducts(IInventoryService service)
        {
            var products = service.GetAllProducts();
            Console.WriteLine("Lahat ng produkto");

            if (products.Count == 0)
            {
                Console.WriteLine("Wala pang produkto. Magdagdag muna.");
                return;
            }

            foreach (var p in products)
                Console.WriteLine($"{p.Id}. {p.Name} - ₱{p.Price:0.00} (stock: {p.StockQuantity} {p.Unit})");

            decimal totalValue = products.Sum(p => p.Price * p.StockQuantity);
            Console.WriteLine($"Kabuuang halaga ng paninda: ₱{totalValue:0.00}");
        }

        static void LowStockReport(IInventoryService service)
        {
            var lowStock = service.GetLowStockProducts();
            Console.WriteLine("Ulat ng paubos na stock");

            if (lowStock.Count == 0)
            {
                Console.WriteLine("Sapat pa ang stock ng lahat ng produkto.");
                return;
            }

            foreach (var p in lowStock)
                Console.WriteLine($"{p.Id}. {p.Name} - stock: {p.StockQuantity} {p.Unit} (restock sa: {p.ReorderLevel})");
        }

        // Ipinapakita ang listahan at pumipili ang user gamit ang numero.
        static Product? ChooseProduct(IInventoryService service, string prompt)
        {
            var products = service.GetAllProducts();
            if (products.Count == 0)
            {
                Console.WriteLine("Wala pang produkto. Magdagdag muna.");
                return null;
            }

            Console.WriteLine(prompt);
            foreach (var p in products)
                Console.WriteLine($"{p.Id}. {p.Name} - ₱{p.Price:0.00} (stock: {p.StockQuantity} {p.Unit})");

            int id = ReadInt("Ilagay ang numero ng produkto: ");
            return service.GetProduct(id); // may InventoryException kung walang ganoong id
        }

        static string ReadString(string prompt)
        {
            Console.WriteLine(prompt);
            return Console.ReadLine() ?? string.Empty;
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;
                Console.WriteLine("Buong numero lang po.");
            }
        }

        static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                    return value;
                Console.WriteLine("Maglagay ng tamang numero.");
            }
        }
    }
}
