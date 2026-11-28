using CommerceCqrs.Application.Features.Categories;
using CommerceCqrs.Application.Features.Categories.Commands;
using CommerceCqrs.Application.Features.Categories.Models;
using CommerceCqrs.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace CommerceCqrs.Application.Common.Mapping;

[Mapper]
public partial class CategoryMapper : ICategoryMapper
{
    [MapperIgnoreSource(nameof(Category.Products))]
    [MapperIgnoreSource(nameof(Category.IsDeleted))]
    [MapperIgnoreSource(nameof(Category.DeletedAtUtc))]
    public partial CategoryModel ToModel(Category entity);

    [MapperIgnoreSource(nameof(Category.Description))]
    [MapperIgnoreSource(nameof(Category.Products))]
    [MapperIgnoreSource(nameof(Category.CreatedAtUtc))]
    [MapperIgnoreSource(nameof(Category.UpdatedAtUtc))]
    [MapperIgnoreSource(nameof(Category.IsDeleted))]
    [MapperIgnoreSource(nameof(Category.DeletedAtUtc))]
    public partial CategorySummaryModel ToSummaryModel(Category entity);

    public partial IReadOnlyList<CategoryModel> ToModelList(IReadOnlyList<Category> entities);

    [MapperIgnoreSource(nameof(CreateCategoryCommand.CacheGroupsToInvalidate))]
    [MapperIgnoreTarget(nameof(Category.Id))]
    [MapperIgnoreTarget(nameof(Category.Products))]
    [MapperIgnoreTarget(nameof(Category.CreatedAtUtc))]
    [MapperIgnoreTarget(nameof(Category.UpdatedAtUtc))]
    [MapperIgnoreTarget(nameof(Category.IsDeleted))]
    [MapperIgnoreTarget(nameof(Category.DeletedAtUtc))]
    public partial Category ToEntity(CreateCategoryCommand command);

    [MapperIgnoreSource(nameof(UpdateCategoryCommand.Id))]
    [MapperIgnoreSource(nameof(UpdateCategoryCommand.CacheGroupsToInvalidate))]
    [MapperIgnoreTarget(nameof(Category.Id))]
    [MapperIgnoreTarget(nameof(Category.Products))]
    [MapperIgnoreTarget(nameof(Category.CreatedAtUtc))]
    [MapperIgnoreTarget(nameof(Category.UpdatedAtUtc))]
    [MapperIgnoreTarget(nameof(Category.IsDeleted))]
    [MapperIgnoreTarget(nameof(Category.DeletedAtUtc))]
    public partial void ApplyUpdate(UpdateCategoryCommand command, Category target);
}
