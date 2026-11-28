using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Categories.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace CommerceCqrs.Application.Features.Categories.Queries;

public sealed class GetCategoriesQueryHandler : IQueryHandler<GetCategoriesQuery, Result<IReadOnlyList<CategoryModel>>>
{
    private readonly IReadDbContext _readDb;
    private readonly ICategoryMapper _mapper;

    public GetCategoriesQueryHandler(IReadDbContext readDb, ICategoryMapper mapper)
    {
        _readDb = readDb;
        _mapper = mapper;
    }

    public async ValueTask<Result<IReadOnlyList<CategoryModel>>> Handle(
        GetCategoriesQuery query,
        CancellationToken cancellationToken)
    {
        var dbQuery = _readDb.Categories;
        if (!query.IncludeInactive)
        {
            dbQuery = dbQuery.Where(c => c.IsActive);
        }

        var categories = await dbQuery
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CategoryModel>>.Success(_mapper.ToModelList(categories));
    }
}
