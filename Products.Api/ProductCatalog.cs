using System.Globalization;
using FluentValidation;

namespace Products.Api;

public class ProductCatalog(
    IValidator<CreateProductRequest> createValidator,
    IValidator<ProductQuery> queryValidator,
    IValidator<int> idValidator)
{
    private readonly List<Product> products = [];
    private readonly object sync = new();
    private int nextId = 1;

    public int Create(CreateProductRequest request)
    {
        createValidator.ValidateAndThrow(request);

        lock (sync)
        {
            var product = new Product(
                nextId++, request.Name.Trim(), request.Price, request.Weight,
                request.Type, DateTimeOffset.UtcNow, request.WarehouseNumber);

            products.Add(product);
            return product.Id;
        }
    }

    public Product Get(int id)
    {
        idValidator.ValidateAndThrow(id);

        lock (sync)
        {
            return products.Find(product => product.Id == id)
                ?? throw new ProductNotFoundException(id);
        }
    }

    public ProductPage List(ProductQuery query)
    {
        queryValidator.ValidateAndThrow(query);

        lock (sync)
        {
            IEnumerable<Product> filtered = products;

            if (query.CreatedOn is not null)
            {
                var date = DateOnly.ParseExact(query.CreatedOn, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                filtered = filtered.Where(product => DateOnly.FromDateTime(product.CreatedAt.UtcDateTime) == date);
            }

            if (query.Type.HasValue)
                filtered = filtered.Where(product => product.Type == query.Type.Value);

            if (query.WarehouseNumber.HasValue)
                filtered = filtered.Where(product => product.WarehouseNumber == query.WarehouseNumber.Value);

            var matches = filtered.ToList();
            long offset = (query.Page - 1L) * query.PageSize;
            List<Product> items = [];

            if (offset < matches.Count)
                items = matches.Skip((int)offset).Take(query.PageSize).ToList();

            return new ProductPage(items, query.Page, query.PageSize, matches.Count);
        }
    }
}

public class ProductNotFoundException(int id) : Exception($"Товар с Id {id} не найден.");
