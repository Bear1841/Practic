using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CRUD_EF_Utility.Data;
using CRUD_EF_Utility.Services;

namespace CRUD_EF_Utility
{
    class Program
    {
        private static ProductService? _productService;

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "CRUD Utility with Entity Framework";

            // Настройка конфигурации
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Настройка DI и контекста БД
            var services = new ServiceCollection();
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<ProductService>();

            var serviceProvider = services.BuildServiceProvider();
            _productService = serviceProvider.GetRequiredService<ProductService>();

            // Проверка подключения и создание БД
            await InitializeDatabase(serviceProvider);

            // Запуск главного меню
            await MainMenu();
        }

        static async Task InitializeDatabase(ServiceProvider serviceProvider)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                Console.WriteLine("Проверка подключения к базе данных...");
                await context.Database.EnsureCreatedAsync();
                Console.WriteLine("База данных успешно инициализирована!\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка подключения к БД: {ex.Message}");
                Console.WriteLine("Проверьте строку подключения в appsettings.json");
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
                Environment.Exit(1);
            }
        }

        static async Task MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════════╗");
                Console.WriteLine("║   CRUD Утилита - Entity Framework    ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine("║ 1. Создать продукт (Create)          ║");
                Console.WriteLine("║ 2. Показать все продукты (Read)      ║");
                Console.WriteLine("║ 3. Найти продукт по ID               ║");
                Console.WriteLine("║ 4. Обновить продукт (Update)         ║");
                Console.WriteLine("║ 5. Удалить продукт (Delete)          ║");
                Console.WriteLine("║ 6. Поиск продуктов по имени          ║");
                Console.WriteLine("║ 0. Выход                             ║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.Write("\nВыберите опцию: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await CreateProduct();
                        break;
                    case "2":
                        await ReadAllProducts();
                        break;
                    case "3":
                        await ReadProductById();
                        break;
                    case "4":
                        await UpdateProduct();
                        break;
                    case "5":
                        await DeleteProduct();
                        break;
                    case "6":
                        await SearchProducts();
                        break;
                    case "0":
                        Console.WriteLine("До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static async Task CreateProduct()
        {
            Console.Clear();
            Console.WriteLine("=== СОЗДАНИЕ НОВОГО ПРОДУКТА ===\n");

            Console.Write("Введите название продукта: ");
            string? Name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(Name))
            {
                Console.WriteLine("Название не может быть пустым!");
                Console.ReadKey();
                return;
            }

            Console.Write("Введите цену (или оставьте пустым): ");
            string? PriceInput = Console.ReadLine();
            decimal? Price = null;
            if (!string.IsNullOrWhiteSpace(PriceInput))
            {
                if (decimal.TryParse(PriceInput, out decimal parsedPrice))
                    Price = parsedPrice;
                else
                    Console.WriteLine("Неверный формат цены. Цена не будет установлена.");
            }

           

            try
            {
                var Product = await _productService!.CreateProductAsync(Name, Price);
                Console.WriteLine($"\n✓ Продукт успешно создан!");
                Console.WriteLine($"  ID: {Product.Id}");
                Console.WriteLine($"  Название: {Product.Name}");
                Console.WriteLine($"  Цена: {Product.Price?.ToString("C") ?? "Не указана"}");
        
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Ошибка при создании: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static async Task ReadAllProducts()
        {
            Console.Clear();
            Console.WriteLine("=== ВСЕ ПРОДУКТЫ ===\n");

            try
            {
                var Products = await _productService!.GetAllProductsAsync();

                if (!Products.Any())
                {
                    Console.WriteLine("Нет продуктов в базе данных.");
                }
                else
                {
                    Console.WriteLine($"Найдено продуктов: {Products.Count}\n");
                    Console.WriteLine("┌─────┬──────────────────────────────┬────────────┐");
                    Console.WriteLine("│ ID  │ Название                     │ Цена       │");
                    Console.WriteLine("├─────┼──────────────────────────────┼────────────┤");

                    foreach (var Product in Products)
                    {
                        string Name = Product.Name.Length > 28 ? Product.Name.Substring(0, 25) + "..." : Product.Name;
                        string Price = Product.Price?.ToString("C") ?? "Не указана";
                       

                        Console.WriteLine($"│ {Product.Id,-3} │ {Name,-28} │ {Price,-10} │");
                    }

                    Console.WriteLine("└─────┴──────────────────────────────┴─────────────┘");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Ошибка при загрузке: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static async Task ReadProductById()
        {
            Console.Clear();
            Console.WriteLine("=== ПОИСК ПРОДУКТА ПО ID ===\n");

            Console.Write("Введите ID продукта: ");
            if (!int.TryParse(Console.ReadLine(), out int Id))
            {
                Console.WriteLine("Неверный формат ID!");
                Console.ReadKey();
                return;
            }

            try
            {
                var Product = await _productService!.GetProductByIdAsync(Id);

                if (Product == null)
                {
                    Console.WriteLine($"\n✗ Продукт с ID {Id} не найден.");
                }
                else
                {
                    Console.WriteLine("\n=== ИНФОРМАЦИЯ О ПРОДУКТЕ ===");
                    Console.WriteLine($"ID:          {Product.Id}");
                    Console.WriteLine($"Название:    {Product.Name}");
                    Console.WriteLine($"Цена:        {Product.Price?.ToString("C") ?? "Не указана"}");
                  
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Ошибка при поиске: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static async Task UpdateProduct()
        {
            Console.Clear();
            Console.WriteLine("=== ОБНОВЛЕНИЕ ПРОДУКТА ===\n");

            Console.Write("Введите ID продукта для обновления: ");
            if (!int.TryParse(Console.ReadLine(), out int Id))
            {
                Console.WriteLine("Неверный формат ID!");
                Console.ReadKey();
                return;
            }

            try
            {
                var Product = await _productService!.GetProductByIdAsync(Id);
                if (Product == null)
                {
                    Console.WriteLine($"\n✗ Продукт с ID {Id} не найден.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"\nТекущая информация:");
                Console.WriteLine($"Название: {Product.Name}");
                Console.WriteLine($"Цена: {Product.Price?.ToString("C") ?? "Не указана"}");

                Console.WriteLine("Оставьте поле пустым, чтобы не менять значение\n");

                Console.Write($"Новое название [{Product.Name}]: ");
                string? Name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(Name)) Name = null;

                Console.Write($"Новая цена [{Product.Price?.ToString() ?? "не указана"}]: ");
                string? PriceInput = Console.ReadLine();
                decimal? Price = null;
                if (!string.IsNullOrWhiteSpace(PriceInput))
                {
                    if (decimal.TryParse(PriceInput, out decimal parsedPrice))
                        Price = parsedPrice;
                    else
                        Console.WriteLine("Неверный формат цены. Цена не будет изменена.");
                }

                

                var success = await _productService.UpdateProductAsync(Id, Name, Price);

                if (success)
                {
                    Console.WriteLine("\n✓ Продукт успешно обновлен!");
                }
                else
                {
                    Console.WriteLine("\n✗ Ошибка при обновлении продукта.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Ошибка при обновлении: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static async Task DeleteProduct()
        {
            Console.Clear();
            Console.WriteLine("=== УДАЛЕНИЕ ПРОДУКТА ===\n");

            Console.Write("Введите ID продукта для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int Id))
            {
                Console.WriteLine("Неверный формат ID!");
                Console.ReadKey();
                return;
            }

            try
            {
                var Product = await _productService!.GetProductByIdAsync(Id);
                if (Product == null)
                {
                    Console.WriteLine($"\n✗ Продукт с ID {Id} не найден.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"\nВы уверены, что хотите удалить продукт?");
                Console.WriteLine($"ID: {Product.Id}");
                Console.WriteLine($"Название: {Product.Name}");
                Console.Write("\n(y/n): ");

                if (Console.ReadLine()?.ToLower() == "y")
                {
                    var success = await _productService.DeleteProductAsync(Id);
                    if (success)
                    {
                        Console.WriteLine("\n✓ Продукт успешно удален!");
                    }
                    else
                    {
                        Console.WriteLine("\n✗ Ошибка при удалении продукта.");
                    }
                }
                else
                {
                    Console.WriteLine("\nОперация отменена.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Ошибка при удалении: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static async Task SearchProducts()
        {
            Console.Clear();
            Console.WriteLine("=== ПОИСК ПРОДУКТОВ ПО ИМЕНИ ===\n");

            Console.Write("Введите текст для поиска: ");
            string? searchTerm = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                Console.WriteLine("Поисковый запрос не может быть пустым!");
                Console.ReadKey();
                return;
            }

            try
            {
                var Products = await _productService!.SearchProductsByNameAsync(searchTerm);

                if (!Products.Any())
                {
                    Console.WriteLine($"\n✗ Продукты, содержащие '{searchTerm}', не найдены.");
                }
                else
                {
                    Console.WriteLine($"\n✓ Найдено продуктов: {Products.Count}\n");

                    foreach (var Product in Products)
                    {
                        Console.WriteLine($"[{Product.Id}] {Product.Name} - {Product.Price?.ToString("C") ?? "Цена не указана"}");
                        
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Ошибка при поиске: {ex.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}