using CRUD.Models;
using CRUD.Services;
using System.Globalization;

var productService = new ProductService("products.json");
var esCulture = CultureInfo.GetCultureInfo("es-ES");

bool running = true;
while (running)
{
    Console.WriteLine("\n=== Aplicación CRUD ===");
    Console.WriteLine("1. Ver todos los productos");
    Console.WriteLine("2. Agregar un producto");
    Console.WriteLine("3. Editar un producto");
    Console.WriteLine("4. Borrar un producto");
    Console.WriteLine("5. Ver valor total del inventario");
    Console.WriteLine("6. Salir");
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
            ViewInventoryValue();
            break;
        case "6":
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
        Console.WriteLine($"ID: {product.Id}, Nombre: {product.Name}, Precio: {FormatCurrency(product.Price)}, Stock: {product.Stock}, Creado: {FormatDate(product.CreatedAt)}, Actualizado: {FormatNullableDate(product.UpdatedAt)}");
    }
}

void ViewInventoryValue()
{
    decimal totalValue = productService.GetTotalInventoryValue();
    Console.WriteLine($"\nValor total del inventario: {FormatCurrency(totalValue)}");
}

void AddProduct()
{
    Console.Write("Introduce el nombre del producto: ");
    string? name = Console.ReadLine();
    
    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("El nombre del producto no puede estar vacío.");
        return;
    }

    Console.Write("Introduce el precio del producto: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price < 0)
    {
        Console.WriteLine("Precio inválido.");
        return;
    }

    Console.Write("Introduce la cantidad de stock: ");
    if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0)
    {
        Console.WriteLine("Cantidad de stock inválida.");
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
        Console.WriteLine($"Precio registrado: {FormatCurrency(price)}");
    }
    else
    {
        Console.WriteLine("Error al agregar el producto.");
    }
}

void UpdateProduct()
{
    Console.Write("Introduce el ID del producto a editar: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID inválido.");
        return;
    }

    var product = productService.GetProductById(id);
    if (product == null)
    {
        Console.WriteLine("Producto no encontrado.");
        return;
    }

    Console.Write($"Introduce el nuevo nombre (actual: {product.Name}): ");
    string? name = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(name))
        product.Name = name;

    Console.Write($"Introduce el nuevo precio (actual: {FormatCurrency(product.Price)}): ");
    string? priceInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(priceInput))
    {
        if (decimal.TryParse(priceInput, out decimal price) && price >= 0)
            product.Price = price;
        else
        {
            Console.WriteLine("Precio inválido.");
            return;
        }
    }

    Console.Write($"Introduce la nueva cantidad de stock (actual: {product.Stock}): ");
    if (int.TryParse(Console.ReadLine(), out int stock) && stock >= 0)
        product.Stock = stock;

    product.UpdatedAt = DateTime.UtcNow;

    if (productService.UpdateProduct(product))
    {
        Console.WriteLine("¡Producto actualizado exitosamente!");
        Console.WriteLine($"Precio actualizado: {FormatCurrency(product.Price)}");
    }
    else
    {
        Console.WriteLine("Error al actualizar el producto.");
    }
}

void DeleteProduct()
{
    Console.Write("Introduce el ID del producto a borrar: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID inválido.");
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

string FormatCurrency(decimal value) => value.ToString("C2", esCulture);
string FormatDate(DateTime dateTime) => dateTime.ToString("dd/MM/yyyy HH:mm", esCulture);
string FormatNullableDate(DateTime? dateTime) => dateTime.HasValue ? dateTime.Value.ToString("dd/MM/yyyy HH:mm", esCulture) : "N/A";
