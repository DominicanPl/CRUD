using CRUD.Models;
using System.Text.Json;

namespace CRUD.Services;

public class ProductService
{
    private readonly string _filePath;
    private List<Product> _products = [];

    public ProductService(string filePath)
    {
        _filePath = filePath;
        LoadProducts();
    }

    public List<Product> GetAllProducts()
    {
        return _products.OrderBy(p => p.Id).ToList();
    }

    public List<Product> GetLowStockProducts(int threshold = 5)
    {
        return _products
            .Where(p => p.Stock <= threshold)
            .OrderBy(p => p.Stock)
            .ThenBy(p => p.Id)
            .ToList();
    }

    public List<Product> SearchProducts(string term)
    {
        if (string.IsNullOrWhiteSpace(term))
            return [];

        term = term.Trim();
        var matches = _products.Where(p => p.Name.Contains(term, StringComparison.OrdinalIgnoreCase));

        if (int.TryParse(term, out int id))
        {
            matches = matches.Concat(_products.Where(p => p.Id == id));
        }

        return matches
            .DistinctBy(p => p.Id)
            .OrderBy(p => p.Id)
            .ToList();
    }

    public Product? GetProductById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public bool AddProduct(Product product)
    {
        try
        {
            if (!IsValidProduct(product))
                return false;

            product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(product);
            SaveProducts();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool UpdateProduct(Product product)
    {
        try
        {
            if (!IsValidProduct(product))
                return false;

            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing == null)
                return false;

            existing.Name = product.Name.Trim();
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.UpdatedAt = DateTime.UtcNow;
            SaveProducts();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool DeleteProduct(int id)
    {
        try
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return false;

            _products.Remove(product);
            SaveProducts();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static bool IsValidProduct(Product product)
    {
        return product is not null
            && !string.IsNullOrWhiteSpace(product.Name)
            && product.Price >= 0
            && product.Stock >= 0;
    }

    private void LoadProducts()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                _products = JsonSerializer.Deserialize<List<Product>>(json) ?? [];
            }
        }
        catch
        {
            _products = [];
        }
    }

    private void SaveProducts()
    {
        try
        {
            var json = JsonSerializer.Serialize(_products, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            throw;
        }
    }
}
