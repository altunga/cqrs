using CommerceCqrs.Application.Features.Products;
using CommerceCqrs.Application.Features.Products.Commands;
using CommerceCqrs.Application.Features.Products.Models;
using CommerceCqrs.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace CommerceCqrs.Application.Common.Mapping;

[Mapper]
public partial class ProductMapper : IProductMapper
{
    [MapProperty(new[] { nameof(Product.Category), nameof(Category.Name) }, new[] { nameof(ProductModel.CategoryName) })]
    [MapperIgnoreSource(nameof(Product.OrderItems))]
    [MapperIgnoreSource(nameof(Product.IsDeleted))]
    [MapperIgnoreSource(nameof(Product.DeletedAtUtc))]
    public partial ProductModel ToModel(Product entity);

    [MapperIgnoreSource(nameof(Product.Description))]
    [MapperIgnoreSource(nameof(Product.ReorderLevel))]
    [MapperIgnoreSource(nameof(Product.WeightKg))]
    [MapperIgnoreSource(nameof(Product.CategoryId))]
    [MapperIgnoreSource(nameof(Product.Category))]
    [MapperIgnoreSource(nameof(Product.OrderItems))]
    [MapperIgnoreSource(nameof(Product.CreatedAtUtc))]
    [MapperIgnoreSource(nameof(Product.UpdatedAtUtc))]
    [MapperIgnoreSource(nameof(Product.IsDeleted))]
    [MapperIgnoreSource(nameof(Product.DeletedAtUtc))]
    public partial ProductSummaryModel ToSummaryModel(Product entity);

    public partial IReadOnlyList<ProductModel> ToModelList(IReadOnlyList<Product> entities);

    [MapperIgnoreSource(nameof(CreateProductCommand.CacheGroupsToInvalidate))]
    [MapperIgnoreTarget(nameof(Product.Id))]
    [MapperIgnoreTarget(nameof(Product.Category))]
    [MapperIgnoreTarget(nameof(Product.OrderItems))]
    [MapperIgnoreTarget(nameof(Product.CreatedAtUtc))]
    [MapperIgnoreTarget(nameof(Product.UpdatedAtUtc))]
    [MapperIgnoreTarget(nameof(Product.IsDeleted))]
    [MapperIgnoreTarget(nameof(Product.DeletedAtUtc))]
    public partial Product ToEntity(CreateProductCommand command);

    [MapperIgnoreSource(nameof(UpdateProductCommand.Id))]
    [MapperIgnoreSource(nameof(UpdateProductCommand.CacheGroupsToInvalidate))]
    [MapperIgnoreTarget(nameof(Product.Id))]
    [MapperIgnoreTarget(nameof(Product.Sku))]
    [MapperIgnoreTarget(nameof(Product.Category))]
    [MapperIgnoreTarget(nameof(Product.OrderItems))]
    [MapperIgnoreTarget(nameof(Product.CreatedAtUtc))]
    [MapperIgnoreTarget(nameof(Product.UpdatedAtUtc))]
    [MapperIgnoreTarget(nameof(Product.IsDeleted))]
    [MapperIgnoreTarget(nameof(Product.DeletedAtUtc))]
    public partial void ApplyUpdate(UpdateProductCommand command, Product target);
}
