using CommerceCqrs.Application.Features.Categories;
using CommerceCqrs.Application.Features.Categories.Commands;
using CommerceCqrs.Application.Features.Categories.Models;
using CommerceCqrs.Domain.Entities;

namespace CommerceCqrs.Application.Common.Mapping;

public interface ICategoryMapper
{
    CategoryModel ToModel(Category entity);
    CategorySummaryModel ToSummaryModel(Category entity);
    IReadOnlyList<CategoryModel> ToModelList(IReadOnlyList<Category> entities);
    Category ToEntity(CreateCategoryCommand command);
    void ApplyUpdate(UpdateCategoryCommand command, Category target);
}
