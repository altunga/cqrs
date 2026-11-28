using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Categories.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Application.Features.Categories.Queries;

public sealed class GetCategoryByIdQueryHandler : IQueryHandler<GetCategoryByIdQuery, Result<CategoryModel>>
{
    private readonly IReadDbContext _readDb;
    private readonly ICategoryMapper _mapper;

    public GetCategoryByIdQueryHandler(IReadDbContext readDb, ICategoryMapper mapper)
    {
        _readDb = readDb;
        _mapper = mapper;
    }

    public async ValueTask<Result<CategoryModel>> Handle(
        GetCategoryByIdQuery query,
        CancellationToken cancellationToken)
    {
        var category = await _readDb.Categories
            .FirstOrDefaultAsync(c => c.Id == query.Id, cancellationToken);

        return category is null
            ? Error.NotFound("Category.NotFound", $"Category '{query.Id}' was not found.")
            : _mapper.ToModel(category);
    }
}
