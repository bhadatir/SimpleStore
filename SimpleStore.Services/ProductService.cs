using SimpleStore.Core;
using SimpleStore.Data;

namespace SimpleStore.Services
{
    public class ProductService
    {
        private readonly ProductRepository _repo;
        public ProductService(ProductRepository repo) => _repo = repo;

        public List<Product> GetAllProducts() => _repo.GetAll();
        public Product GetProduct(int id) => _repo.GetById(id);
        public int GetCount() => _repo.GetTotalCount();

        public void ProcessCreate(Product p)
        {
            if (p.Name.Contains("Price must be positive")) 
                throw new Exception("Invalid Product Name based on BLL rules.");
            
            _repo.Add(p);
        }

        public void ProcessUpdate(Product p) => _repo.Update(p);
        public void ProcessDelete(int id) => _repo.Delete(id);
    }
}