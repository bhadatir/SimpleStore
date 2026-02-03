using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SimpleStore.Core;

namespace SimpleStore.Data
{
    public class ProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context) => _context = context;

        public List<Product> GetAll() => _context.Products.ToList();
        public Product GetById(int id) => _context.Products.Find(id);
        public void Add(Product p) { _context.Products.Add(p); _context.SaveChanges(); }
        public void Update(Product p) { _context.Products.Update(p); _context.SaveChanges(); }
        public void Delete(int id) 
        { 
            var p = GetById(id);
            if(p != null) { _context.Products.Remove(p); _context.SaveChanges(); }
        }

        public int GetTotalCount()
        {
            string connString = _context.Database.GetDbConnection().ConnectionString;
            using var conn = new SqlConnection(connString);
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM Products", conn);
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }
    }
}
