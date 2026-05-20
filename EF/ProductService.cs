
using CRUD_EF_Utility.Data;
using CRUD_EF_Utility.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUD_EF_Utility.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        // CREATE - Добавление продукта
        public async Task<Product> CreateProductAsync(string Name, decimal? Price, string? description = null)
        {
            var Product = new Product
            {
                Name = Name,
                Price = Price,
                
            };

            await _context.Products.AddAsync(Product);
            await _context.SaveChangesAsync();
            return Product;
        }

        // READ - Получить все продукты
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        // READ - Получить продукт по ID
        public async Task<Product?> GetProductByIdAsync(int Id)
        {
            return await _context.Products.FindAsync(Id);
        }

        // UPDATE - Обновление продукта
        public async Task<bool> UpdateProductAsync(int Id, string? Name = null, decimal? Price = null, string? description = null)
        {
            var Product = await _context.Products.FindAsync(Id);
            if (Product == null)
                return false;

            if (Name != null)
                Product.Name = Name;
            if (Price.HasValue)
                Product.Price = Price;
           

            
            await _context.SaveChangesAsync();
            return true;
        }

        // DELETE - Удаление продукта
        public async Task<bool> DeleteProductAsync(int Id)
        {
            var Product = await _context.Products.FindAsync(Id);
            if (Product == null)
                return false;

            _context.Products.Remove(Product);
            await _context.SaveChangesAsync();
            return true;
        }

        // Поиск продуктов по имени
        public async Task<List<Product>> SearchProductsByNameAsync(string searchTerm)
        {
            return await _context.Products
                .Where(p => p.Name.Contains(searchTerm))
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
    }
}