namespace Products.Api;

public enum ProductType
{
    General = 1,
    HouseholdChemicals = 2,
    Electronics = 3,
    Food = 4
}

public record Product(
    int Id,
    string Name,
    decimal Price,
    double Weight,
    ProductType Type,
    DateTimeOffset CreatedAt,
    int WarehouseNumber);

public class CreateProductRequest
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public double Weight { get; set; }
    public ProductType Type { get; set; }
    public int WarehouseNumber { get; set; }
}

public class ProductQuery
{
    public string? CreatedOn { get; set; }
    public ProductType? Type { get; set; }
    public int? WarehouseNumber { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public record ProductPage(IReadOnlyList<Product> Items, int Page, int PageSize, int TotalCount);

public record CreatedProduct(int Id);
