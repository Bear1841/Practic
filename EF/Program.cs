using CRUD_EF_Utility.Data;
using CRUD_EF_Utility.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

ProductService? _productService = null;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Title = " Entity Framework";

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

async Task InitializeDatabase(ServiceProvider serviceProvider)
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

async Task MainMenu()
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════╗");
        Console.WriteLine("║   CRUD Утилита - Entity Framework   ║");
        Console.WriteLine("╠══════════════════════════════════════╣");
        Console.WriteLine("║ 1. Создать продукт (Create)         ║");
        Console.WriteLine("║ 2. Показать все продукты (Read)     ║");
        Console.WriteLine("║ 3. Найти продукт по ID              ║");
        Console.WriteLine("║ 4. Обновить продукт (Update)        ║");
        Console.WriteLine("║ 5. Удалить продукт (Delete)         ║");
        Console.WriteLine("║ 6. Поиск продуктов по имени         ║");
        Console.WriteLine("║ 0. Выход                            ║");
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

async Task CreateProduct()
{
    Console.Clear();
    Console.WriteLine("=== СОЗДАНИЕ НОВОГО ПРОДУКТА ===\n");

    Console.Write("Введите название продукта: ");
    string? name = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Название не может быть пустым!");
        Console.ReadKey();
        return;
    }

    Console.Write("Введите цену (или оставьте пустым): ");
    string? priceInput = Console.ReadLine();
    decimal? price = null;
    if (!string.IsNullOrWhiteSpace(priceInput))
    {
        if (decimal.TryParse(priceInput, out decimal parsedPrice))
            price = parsedPrice;
        else
            Console.WriteLine("Неверный формат цены. Цена не будет установлена.");
    }

    Console.Write("Введите описание (необязательно): ");
    string? description = Console.ReadLine();

    try
    {
        var product = await _productService!.CreateProductAsync(name, price, description);
        Console.WriteLine($"\n✓ Продукт успешно создан!");
        Console.WriteLine($"  ID: {product.Id}");
        Console.WriteLine($"  Название: {product.Name}");
        Console.WriteLine($"  Цена: {product.Price?.ToString("C") ?? "Не указана"}");
        Console.WriteLine($"  Описание: {product.Description ?? "Нет"}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n✗ Ошибка при создании: {ex.Message}");
    }

    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
    Console.ReadKey();
}

async Task ReadAllProducts()
{
    Console.Clear();
    Console.WriteLine("=== ВСЕ ПРОДУКТЫ ===\n");

    try
    {
        var products = await _productService!.GetAllProductsAsync();

        if (!products.Any())
        {
            Console.WriteLine("Нет продуктов в базе данных.");
        }
        else
        {
            Console.WriteLine($"Найдено продуктов: {products.Count}\n");
            Console.WriteLine("┌─────┬──────────────────────────────┬────────────┬────────────────────────────┐");
            Console.WriteLine("│ ID  │ Название                     │ Цена       │ Описание                   │");
            Console.WriteLine("├─────┼──────────────────────────────┼────────────┼────────────────────────────┤");

            foreach (var product in products)
            {
                string name = product.Name.Length > 28 ? product.Name.Substring(0, 25) + "..." : product.Name;
                string price = product.Price?.ToString("C") ?? "Не указана";
                string desc = product.Description?.Length > 26 ? product.Description.Substring(0, 23) + "..." : (product.Description ?? "Нет");

                Console.WriteLine($"│ {product.Id,-3} │ {name,-28} │ {price,-10} │ {desc,-26} │");
            }

            Console.WriteLine("└─────┴──────────────────────────────┴────────────┴────────────────────────────┘");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n✗ Ошибка при загрузке: {ex.Message}");
    }

    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
    Console.ReadKey();
}

async Task ReadProductById()
{
    Console.Clear();
    Console.WriteLine("=== ПОИСК ПРОДУКТА ПО ID ===\n");

    Console.Write("Введите ID продукта: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Неверный формат ID!");
        Console.ReadKey();
        return;
    }

    try
    {
        var product = await _productService!.GetProductByIdAsync(id);

        if (product == null)
        {
            Console.WriteLine($"\n✗ Продукт с ID {id} не найден.");
        }
        else
        {
            Console.WriteLine("\n=== ИНФОРМАЦИЯ О ПРОДУКТЕ ===");
            Console.WriteLine($"ID:          {product.Id}");
            Console.WriteLine($"Название:    {product.Name}");
            Console.WriteLine($"Цена:        {product.Price?.ToString("C") ?? "Не указана"}");
            Console.WriteLine($"Описание:    {product.Description ?? "Нет"}");
            Console.WriteLine($"Создан:      {product.CreatedAt:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Обновлен:    {product.UpdatedAt?.ToString("dd.MM.yyyy HH:mm") ?? "Никогда"}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n✗ Ошибка при поиске: {ex.Message}");
    }

    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
    Console.ReadKey();
}

async Task UpdateProduct()
{
    Console.Clear();
    Console.WriteLine("=== ОБНОВЛЕНИЕ ПРОДУКТА ===\n");

    Console.Write("Введите ID продукта для обновления: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Неверный формат ID!");
        Console.ReadKey();
        return;
    }

    try
    {
        var product = await _productService!.GetProductByIdAsync(id);
        if (product == null)
        {
            Console.WriteLine($"\n✗ Продукт с ID {id} не найден.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"\nТекущая информация:");
        Console.WriteLine($"Название: {product.Name}");
        Console.WriteLine($"Цена: {product.Price?.ToString("C") ?? "Не указана"}");
        Console.WriteLine($"Описание: {product.Description ?? "Нет"}\n");

        Console.WriteLine("Оставьте поле пустым, чтобы не менять значение\n");

        Console.Write($"Новое название [{product.Name}]: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name)) name = null;

        Console.Write($"Новая цена [{product.Price?.ToString() ?? "не указана"}]: ");
        string? priceInput = Console.ReadLine();
        decimal? price = null;
        if (!string.IsNullOrWhiteSpace(priceInput))
        {
            if (decimal.TryParse(priceInput, out decimal parsedPrice))
                price = parsedPrice;
            else
                Console.WriteLine("Неверный формат цены. Цена не будет изменена.");
        }

        Console.Write($"Новое описание [{product.Description ?? "нет"}]: ");
        string? description = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(description)) description = null;

        var success = await _productService.UpdateProductAsync(id, name, price, description);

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

async Task DeleteProduct()
{
    Console.Clear();
    Console.WriteLine("=== УДАЛЕНИЕ ПРОДУКТА ===\n");

    Console.Write("Введите ID продукта для удаления: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Неверный формат ID!");
        Console.ReadKey();
        return;
    }

    try
    {
        var product = await _productService!.GetProductByIdAsync(id);
        if (product == null)
        {
            Console.WriteLine($"\n✗ Продукт с ID {id} не найден.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"\nВы уверены, что хотите удалить продукт?");
        Console.WriteLine($"ID: {product.Id}");
        Console.WriteLine($"Название: {product.Name}");
        Console.Write("\n(y/n): ");

        if (Console.ReadLine()?.ToLower() == "y")
        {
            var success = await _productService.DeleteProductAsync(id);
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

async Task SearchProducts()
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
        var products = await _productService!.SearchProductsByNameAsync(searchTerm);

        if (!products.Any())
        {
            Console.WriteLine($"\n✗ Продукты, содержащие '{searchTerm}', не найдены.");
        }
        else
        {
            Console.WriteLine($"\n✓ Найдено продуктов: {products.Count}\n");

            foreach (var product in products)
            {
                Console.WriteLine($"[{product.Id}] {product.Name} - {product.Price?.ToString("C") ?? "Цена не указана"}");
                if (!string.IsNullOrEmpty(product.Description))
                    Console.WriteLine($"    Описание: {product.Description}");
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
