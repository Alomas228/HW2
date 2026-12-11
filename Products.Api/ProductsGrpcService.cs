using System.Globalization;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Products.Grpc;

namespace Products.Api;

public class ProductsGrpcService(ProductCatalog catalog) : ProductService.ProductServiceBase
{
    public override Task<CreateProductReply> Create(CreateProductRpcRequest request, ServerCallContext context)
    {
        decimal.TryParse(request.Price, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal price);

        int id = catalog.Create(new CreateProductRequest
        {
            Name = request.Name,
            Price = price,
            Weight = request.Weight,
            Type = (ProductType)request.Type,
            WarehouseNumber = request.WarehouseNumber
        });

        return Task.FromResult(new CreateProductReply { Id = id });
    }

    public override Task<ListProductsReply> List(ListProductsRpcRequest request, ServerCallContext context)
    {
        var result = catalog.List(new ProductQuery
        {
            CreatedOn = request.HasCreatedOn ? request.CreatedOn : null,
            Type = request.HasType ? (ProductType)request.Type : null,
            WarehouseNumber = request.HasWarehouseNumber ? request.WarehouseNumber : null,
            Page = request.HasPage ? request.Page : 1,
            PageSize = request.HasPageSize ? request.PageSize : 10
        });

        var reply = new ListProductsReply
        {
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };

        foreach (var product in result.Items)
            reply.Items.Add(ToMessage(product));

        return Task.FromResult(reply);
    }

    public override Task<ProductMessage> Get(GetProductRpcRequest request, ServerCallContext context)
    {
        return Task.FromResult(ToMessage(catalog.Get(request.Id)));
    }

    private static ProductMessage ToMessage(Product product)
    {
        return new ProductMessage
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price.ToString(CultureInfo.InvariantCulture),
            Weight = product.Weight,
            Type = (ProductKind)product.Type,
            CreatedAt = Timestamp.FromDateTimeOffset(product.CreatedAt),
            WarehouseNumber = product.WarehouseNumber
        };
    }
}
