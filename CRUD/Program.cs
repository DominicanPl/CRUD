using CRUD.Models;
using CRUD.Services;

var productService = new ProductService("products.json");
const int LowStockThreshold = 5;

bool running = true;
while (running)
{
    Console.WriteLine("\n=== Aplicación CRUD ===");
    Console.WriteLine("1. Ver todos los productos");
    Console.WriteLine("2. Agregar un producto");
    Console.WriteLine("3. Editar un producto");
    Console.WriteLine("4. Borrar un producto");
    Console.WriteLine("5. Ver productos con stock bajo");
    Console.WriteLine("6. Buscar un producto");
    Console.WriteLine("7. Salir");
    Console.Write("Selecciona una opción: ");

    string option = Console.ReadLine() ?? "";

    switch (option)
    {
        case "1":
            ViewAllProducts();
            break;
        case "2":
            AddProduct();
            break;
        case "3":
            UpdateProduct();
            break;
        case "4":
            DeleteProduct();
            break;
        case "5":
            ViewLowStockProducts();
            break;
        case "6":
            SearchProducts();
            break;
        case "7":
            running = false;
            Console.WriteLine("¡Adiós!");
            break;
        default:
            Console.WriteLine("Opción inválida");
            break;
    }
}

void ViewAllProducts()
{
    var products = productService.GetAllProducts();
    if (products.Count == 0)
    {
        Console.WriteLine("No se encontraron productos.");
        return;
    }

    Console.WriteLine("\n=== Todos los productos ===");
    foreach (var product in products)
    {
        var lowStockWarning = product.Stock <= LowStockThreshold ? " [STOCK BAJO]" : string.Empty;
        Console.WriteLine($"ID: {product.Id}, Nombre: {product.Name}, Precio: ${product.Price}, Stock: {product.Stock}{lowStockWarning}");
    }
}

void ViewLowStockProducts()
{
    var products = productService.GetLowStockProducts(LowStockThreshold);
    if (products.Count == 0)
    {
        Console.WriteLine($"No hay productos con stock menor o igual a {LowStockThreshold}.");
        return;
    }

    Console.WriteLine($"\n=== Productos con stock bajo (<= {LowStockThreshold}) ===");
    foreach (var product in products)
    {
        Console.WriteLine($"ID: {product.Id}, Nombre: {product.Name}, Precio: ${product.Price}, Stock: {product.Stock}");
    }
}

void SearchProducts()
{
    Console.Write("Introduce el nombre o ID del producto a buscar: ");
    string? term = Console.ReadLine();

    var products = productService.SearchProducts(term ?? string.Empty);
    if (products.Count == 0)
    {
        Console.WriteLine("No se encontraron productos que coincidan con la búsqueda.");
        return;
    }

    Console.WriteLine("\n=== Resultados de búsqueda ===");
    foreach (var product in products)
    {
        var lowStockWarning = product.Stock <= LowStockThreshold ? " [STOCK BAJO]" : string.Empty;
        Console.WriteLine($"ID: {product.Id}, Nombre: {product.Name}, Precio: ${product.Price}, Stock: {product.Stock}{lowStockWarning}");
    }
}

void AddProduct()
{
    Console.Write("Introduce el nombre del producto: ");
    string? name = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("El nombre del producto no puede estar vacío.");
        return;
    }

    Console.Write("Introduce el precio del producto: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price < 0)
    {
        Console.WriteLine("Precio inválido. Debe ser un número mayor o igual a cero.");
        return;
    }

    Console.Write("Introduce la cantidad de stock: ");
    if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0)
    {
        Console.WriteLine("Cantidad de stock inválida. Debe ser un número entero mayor o igual a cero.");
        return;
    }

    var product = new Product
    {
        Name = name,
        Price = price,
        Stock = stock,
        CreatedAt = DateTime.UtcNow
    };

    if (productService.AddProduct(product))
    {
        Console.WriteLine("¡Producto agregado exitosamente!");
        if (stock <= LowStockThreshold)
        {
            Console.WriteLine($"Advertencia: el producto fue guardado con stock bajo (<= {LowStockThreshold}).");
        }
    }
    else
    {
        Console.WriteLine("Error al agregar el producto.");
    }
}

void UpdateProduct()
{
    Console.Write("Introduce el ID del producto a editar: ");
    if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
    {
        Console.WriteLine("ID inválido. Debe ser un número entero mayor que cero.");
        return;
    }

    var product = productService.GetProductById(id);
    if (product == null)
    {
        Console.WriteLine("Producto no encontrado.");
        return;
    }

    Console.Write($"Introduce el nuevo nombre (actual: {product.Name}): ");
    string? name = Console.ReadLine()?.Trim();
    if (!string.IsNullOrWhiteSpace(name))
    {
        product.Name = name;
    }

    Console.Write($"Introduce el nuevo precio (actual: ${product.Price}): ");
    string? priceInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(priceInput))
    {
        if (decimal.TryParse(priceInput, out decimal price) && price >= 0)
        {
            product.Price = price;
        }
        else
        {
            Console.WriteLine("Precio inválido. Debe ser un número mayor o igual a cero.");
            return;
        }
    }

    Console.Write($"Introduce la nueva cantidad de stock (actual: {product.Stock}): ");
    string? stockInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(stockInput))
    {
        if (int.TryParse(stockInput, out int stock) && stock >= 0)
        {
            product.Stock = stock;
        }
        else
        {
            Console.WriteLine("Cantidad de stock inválida. Debe ser un número entero mayor o igual a cero.");
            return;
        }
    }

    product.UpdatedAt = DateTime.UtcNow;

    if (productService.UpdateProduct(product))
    {
        Console.WriteLine("¡Producto actualizado exitosamente!");
        if (product.Stock <= LowStockThreshold)
        {
            Console.WriteLine($"Advertencia: este producto tiene stock bajo (<= {LowStockThreshold}).");
        }
    }
    else
    {
        Console.WriteLine("Error al actualizar el producto.");
    }
}

void DeleteProduct()
{
    Console.Write("Introduce el ID del producto a borrar: ");
    if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
    {
        Console.WriteLine("ID inválido. Debe ser un número entero mayor que cero.");
        return;
    }

    if (productService.DeleteProduct(id))
    {
        Console.WriteLine("¡Producto borrado exitosamente!");
    }
    else
    {
        Console.WriteLine("Producto no encontrado o error al borrar.");
    }
}

