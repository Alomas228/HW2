using System.Globalization;
using FluentValidation;

namespace Products.Api;

public class CreateProductValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty().WithMessage("Укажите название товара.")
            .MaximumLength(200).WithMessage("В названии должно быть не больше 200 символов.");
        RuleFor(request => request.Price)
            .GreaterThan(0).WithMessage("Укажите цену больше нуля.");
        RuleFor(request => request.Weight)
            .Must(weight => double.IsFinite(weight) && weight > 0)
            .WithMessage("Укажите вес больше нуля.");
        RuleFor(request => request.Type)
            .IsInEnum().WithMessage("Укажите один из четырёх видов товара.");
        RuleFor(request => request.WarehouseNumber)
            .GreaterThan(0).WithMessage("Номер склада должен быть больше нуля.");
    }
}

public class ProductQueryValidator : AbstractValidator<ProductQuery>
{
    public ProductQueryValidator()
    {
        RuleFor(query => query.CreatedOn)
            .Must(date => date is null ||
                DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            .WithMessage("Укажите дату в формате yyyy-MM-dd.");
        RuleFor(query => query.Type)
            .IsInEnum().WithMessage("Укажите один из четырёх видов товара.");
        RuleFor(query => query.WarehouseNumber)
            .GreaterThan(0).WithMessage("Номер склада должен быть больше нуля.");
        RuleFor(query => query.Page)
            .GreaterThan(0).WithMessage("Нумерация страниц начинается с 1.");
        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Размер страницы должен быть от 1 до 100.");
    }
}

public class ProductIdValidator : AbstractValidator<int>
{
    public ProductIdValidator()
    {
        RuleFor(id => id).GreaterThan(0)
            .WithMessage("Id должен быть больше нуля.")
            .OverridePropertyName("Id");
    }
}
