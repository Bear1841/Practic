using Microsoft.EntityFrameworkCore;
using CRUD_EF_Utility.Data;
using CRUD_EF_Utility.Models;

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
        public async Task<Product> CreateProductAsync(string name, decimal? price, string? description = null)
        {
            var product = new Product
            {
                Name = name,
                Price = price,
                Description = description,
                CreatedAt = DateTime.Now
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }

        // READ - Получить все продукты
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        // READ - Получить продукт по ID
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        // UPDATE - Обновление продукта
        public async Task<bool> UpdateProductAsync(int id, string? name = null, decimal? price = null, string? description = null)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            if (name != null)
                product.Name = name;
            if (price.HasValue)
                product.Price = price;
            if (description != null)
                product.Description = description;

            product.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        // DELETE - Удаление продукта
        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            _context.Products.Remove(product);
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