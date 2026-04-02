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

    public decimal GetTotalInventoryValue()
    {
        return _products.Sum(product => product.Price * product.Stock);
    }

    public Product? GetProductById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public bool AddProduct(Product product)
    {
        try
        {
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
            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing == null)
                return false;

            existing.Name = product.Name;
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
