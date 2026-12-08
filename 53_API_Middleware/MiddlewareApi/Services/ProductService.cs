using System.Collections.Concurrent;

namespace MiddlewareApi.Services;

public record Product(int Id, string Name, decimal Price);

public record ProductRequest(string Name, decimal Price);

public interface IProductService
{
    IEnumerable<Product> GetAll();
    Product? Get(int id);
    Product Create(ProductRequest request);
    bool Delete(int id);
}

// Простий сервіс у пам'яті — у цьому ДЗ головне middleware, а не база даних
public class InMemoryProductService : IProductService
{
    private readonly ConcurrentDictionary<int, Product> _products = new();
    private int _nextId;

    public InMemoryProductService()
    {
        Create(new ProductRequest("Ноутбук", 32999));
        Create(new ProductRequest("Мишка", 799));
        Create(new ProductRequest("Клавіатура", 1899));
    }

    public IEnumerable<Product> GetAll() => _products.Values.OrderBy(p => p.Id);

    public Product? Get(int id) => _products.GetValueOrDefault(id);

    public Product Create(ProductRequest request)
    {
        int id = Interlocked.Increment(ref _nextId);
        var product = new Product(id, request.Name, request.Price);
        _products[id] = product;
        return product;
    }

    public bool Delete(int id) => _products.TryRemove(id, out _);
}
