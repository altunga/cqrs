using CommerceCqrs.Application.Features.Products;
using CommerceCqrs.Application.Features.Products.Commands;
using CommerceCqrs.Application.Features.Products.Models;
using CommerceCqrs.Domain.Entities;

namespace CommerceCqrs.Application.Common.Mapping;

public interface IProductMapper
{
    ProductModel ToModel(Product entity);
    ProductSummaryModel ToSummaryModel(Product entity);
    IReadOnlyList<ProductModel> ToModelList(IReadOnlyList<Product> entities);
    Product ToEntity(CreateProductCommand command);
    void ApplyUpdate(UpdateProductCommand command, Product target);
}
