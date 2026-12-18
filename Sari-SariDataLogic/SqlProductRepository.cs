using Microsoft.Data.SqlClient;

namespace SariSariStoreDataLogic
{
    public class SqlProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public SqlProductRepository(string connectionString)
        {
            _connectionString = connectionString;
            EnsureTable();   // gagawa ng table kung wala pa
        }

        private void EnsureTable()
        {
            const string sql = @"
                IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
                CREATE TABLE dbo.Products (
                    Id            INT IDENTITY(1,1) PRIMARY KEY,
                    Name          NVARCHAR(100) NOT NULL,
                    Price         DECIMAL(10,2) NOT NULL,
                    StockQuantity INT NOT NULL,
                    Unit          NVARCHAR(30)  NOT NULL,
                    ReorderLevel  INT NOT NULL
                );";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        private const string Columns = "Id, Name, Price, StockQuantity, Unit, ReorderLevel";

        public List<Product> GetAll() =>
            Query($"SELECT {Columns} FROM dbo.Products ORDER BY Id");

        public List<Product> GetLowStock() =>
            Query($"SELECT {Columns} FROM dbo.Products WHERE StockQuantity <= ReorderLevel ORDER BY StockQuantity, Id");

        public Product? GetById(int id) =>
            Query($"SELECT {Columns} FROM dbo.Products WHERE Id = @id",
                  c => c.Parameters.AddWithValue("@id", id)).FirstOrDefault();

        public int Add(Product p)
        {
            const string sql = @"
                INSERT INTO dbo.Products (Name, Price, StockQuantity, Unit, ReorderLevel)
                OUTPUT INSERTED.Id
                VALUES (@name, @price, @stock, @unit, @reorder);";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            AddValues(cmd, p);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Update(Product p)
        {
            const string sql = @"
                UPDATE dbo.Products
                SET Name = @name, Price = @price, StockQuantity = @stock,
                    Unit = @unit, ReorderLevel = @reorder
                WHERE Id = @id;";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            AddValues(cmd, p);
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("DELETE FROM dbo.Products WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ---- mga helper ----
        private static void AddValues(SqlCommand cmd, Product p)
        {
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@price", p.Price);
            cmd.Parameters.AddWithValue("@stock", p.StockQuantity);
            cmd.Parameters.AddWithValue("@unit", p.Unit);
            cmd.Parameters.AddWithValue("@reorder", p.ReorderLevel);
        }

        private List<Product> Query(string sql, Action<SqlCommand>? addParams = null)
        {
            var list = new List<Product>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            addParams?.Invoke(cmd);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Product
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    Price = r.GetDecimal(2),
                    StockQuantity = r.GetInt32(3),
                    Unit = r.GetString(4),
                    ReorderLevel = r.GetInt32(5)
                });
            }
            return list;
        }
    }
}