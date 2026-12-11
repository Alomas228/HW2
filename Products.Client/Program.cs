using System.Net.Http.Json;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
using var client = new HttpClient { BaseAddress = new Uri("http://localhost:5080") };

try
{
    using var createResponse = await client.PostAsJsonAsync("/api/products", new
    {
        name = "Чай",
        price = 149.90m,
        weight = 0.1,
        type = "Food",
        warehouseNumber = 1
    });

    createResponse.EnsureSuccessStatusCode();
    var created = await createResponse.Content.ReadFromJsonAsync<CreatedProduct>();
    Console.WriteLine($"Создан товар с Id {created!.Id}.");

    string product = await client.GetStringAsync($"/api/products/{created.Id}");
    Console.WriteLine($"Товар: {product}");

    string page = await client.GetStringAsync("/api/products?type=Food&warehouseNumber=1&page=1&pageSize=5");
    Console.WriteLine($"Список товаров: {page}");
    return 0;
}
catch (HttpRequestException error)
{
    Console.Error.WriteLine($"Ошибка запроса: {error.Message}");
    return 1;
}

record CreatedProduct(int Id);
