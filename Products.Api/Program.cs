using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Products.Api;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5080, endpoint => endpoint.Protocols = HttpProtocols.Http1);
    options.ListenLocalhost(5081, endpoint => endpoint.Protocols = HttpProtocols.Http2);
});

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddGrpc(options =>
{
    options.Interceptors.Add<GrpcLoggingInterceptor>();
}).AddJsonTranscoding();

builder.Services.AddGrpcSwagger();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IValidator<CreateProductRequest>, CreateProductValidator>();
builder.Services.AddSingleton<IValidator<ProductQuery>, ProductQueryValidator>();
builder.Services.AddSingleton<IValidator<int>, ProductIdValidator>();
builder.Services.AddSingleton<ProductCatalog>();

var app = builder.Build();

app.UseMiddleware<ErrorMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.MapGrpcService<ProductsGrpcService>();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();
