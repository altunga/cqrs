using CommerceCqrs.Application.Common.Behaviors;
using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Exceptions;
using CommerceCqrs.Application.Common.Options;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Categories;
using CommerceCqrs.Application.Features.Categories.Commands;
using CommerceCqrs.Application.Features.Categories.Models;
using CommerceCqrs.Application.Features.Categories.Queries;
using CommerceCqrs.Infrastructure.Caching;
using FluentValidation;
using Mediator;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace CommerceCqrs.Tests.Behaviors;

public sealed class PipelineBehaviorTests
{
    private static DistributedCacheService CreateCacheService()
    {
        var distributedCache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        return new DistributedCacheService(distributedCache, Options.Create(new CacheOptions()));
    }

    [Fact]
    public async Task ValidationBehavior_Throws_AppValidationException_And_ShortCircuits_Handler()
    {
        var validators = new IValidator<CreateCategoryCommand>[] { new CreateCategoryCommandValidator() };
        var behavior = new ValidationPipelineBehavior<CreateCategoryCommand, Result<CategoryModel>>(validators);

        var nextCalled = false;
        MessageHandlerDelegate<CreateCategoryCommand, Result<CategoryModel>> next = (_, _) =>
        {
            nextCalled = true;
            return ValueTask.FromResult(Result<CategoryModel>.Failure(Error.Failure("Test", "Should not run")));
        };

        var invalidCommand = new CreateCategoryCommand("", "BAD SLUG!", "", -1, true);

        var ex = await Assert.ThrowsAsync<AppValidationException>(
            () => behavior.Handle(invalidCommand, next, CancellationToken.None).AsTask());

        Assert.False(nextCalled);
        Assert.True(ex.Errors.ContainsKey(nameof(CreateCategoryCommand.Name)));
        Assert.True(ex.Errors.ContainsKey(nameof(CreateCategoryCommand.Slug)));
    }

    [Fact]
    public async Task CachingBehavior_Caches_Miss_And_Returns_Cached_Response_On_Hit()
    {
        var cacheService = CreateCacheService();
        var behavior = new CachingPipelineBehavior<GetCategoriesQuery, Result<IReadOnlyList<CategoryModel>>>(
            cacheService,
            Options.Create(new CacheOptions { Enabled = true }),
            NullLogger<CachingPipelineBehavior<GetCategoriesQuery, Result<IReadOnlyList<CategoryModel>>>>.Instance);

        var invocationCount = 0;
        var expected = new List<CategoryModel>
        {
            new(Guid.CreateVersion7(), "Electronics", "electronics", "Desc", 1, true, DateTimeOffset.UtcNow, null)
        };

        MessageHandlerDelegate<GetCategoriesQuery, Result<IReadOnlyList<CategoryModel>>> next = (_, _) =>
        {
            invocationCount++;
            return ValueTask.FromResult(Result<IReadOnlyList<CategoryModel>>.Success(expected));
        };

        var query = new GetCategoriesQuery(false);

        var first = await behavior.Handle(query, next, CancellationToken.None);
        var second = await behavior.Handle(query, next, CancellationToken.None);

        Assert.True(first.IsSuccess);
        Assert.True(second.IsSuccess);
        Assert.Equal(1, invocationCount);
        Assert.Single(second.Value!);
        Assert.Equal("Electronics", second.Value![0].Name);
    }

    [Fact]
    public async Task CacheInvalidationBehavior_Evicts_Group_On_Command_Success_Only()
    {
        var cacheService = CreateCacheService();
        const string cachedKey = "categories:all:inactive=False";
        await cacheService.SetAsync(cachedKey, CacheGroups.Categories, "cached-payload");

        var behavior = new CacheInvalidationPipelineBehavior<CreateCategoryCommand, Result<CategoryModel>>(
            cacheService,
            NullLogger<CacheInvalidationPipelineBehavior<CreateCategoryCommand, Result<CategoryModel>>>.Instance);

        var command = new CreateCategoryCommand("Audio", "audio", "Audio gear", 1, true);

        // Failed command must NOT invalidate cache
        await behavior.Handle(
            command,
            (_, _) => ValueTask.FromResult(Result<CategoryModel>.Failure(Error.Conflict("Dup", "Duplicate"))),
            CancellationToken.None);

        Assert.Equal("cached-payload", await cacheService.GetAsync<string>(cachedKey));

        // Successful command MUST invalidate the Categories group
        var model = new CategoryModel(Guid.CreateVersion7(), "Audio", "audio", "Audio gear", 1, true, DateTimeOffset.UtcNow, null);
        await behavior.Handle(
            command,
            (_, _) => ValueTask.FromResult(Result<CategoryModel>.Success(model)),
            CancellationToken.None);

        Assert.Null(await cacheService.GetAsync<string>(cachedKey));
    }

    [Fact]
    public async Task LoggingBehavior_Forwards_Response_Without_Altering_Result()
    {
        var behavior = new LoggingPipelineBehavior<GetCategoriesQuery, Result<IReadOnlyList<CategoryModel>>>(
            NullLogger<LoggingPipelineBehavior<GetCategoriesQuery, Result<IReadOnlyList<CategoryModel>>>>.Instance);

        var result = await behavior.Handle(
            new GetCategoriesQuery(false),
            (_, _) => ValueTask.FromResult(Result<IReadOnlyList<CategoryModel>>.Success([])),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value!);
    }
}
