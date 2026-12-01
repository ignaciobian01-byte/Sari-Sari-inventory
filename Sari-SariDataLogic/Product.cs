namespace SariSariStoreDataLogic
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }          // presyo bawat isa (hal. ₱8.00 kada sachet)
        public int StockQuantity { get; set; }      // ilan ang natitira
        public string Unit { get; set; } = "pcs";   // pcs, sachet, pack, bote, atbp.
        public int ReorderLevel { get; set; } = 5;  // kapag ito o mas mababa, kailangan nang mag-restock
    }
}
