using CommerceCqrs.Application.Common.Extensions;
using CommerceCqrs.Application.Common.Models;
using CommerceCqrs.Application.Common.Results;
using CommerceCqrs.Application.Features.Products.Models;
using CommerceCqrs.Domain.Entities;
using Xunit;

namespace CommerceCqrs.Tests.Language;

public sealed class CSharp15FeaturesTests
{
    [Fact]
    public void ProductLookup_Union_Supports_Implicit_Conversions_And_Exhaustive_Switch()
    {
        var id = Guid.CreateVersion7();
        ProductLookup byId = id;
        ProductLookup bySku = "elc-0001";

        static string Describe(ProductLookup lookup) => lookup switch
        {
            Guid productId => $"ID:{productId}",
            string sku => $"SKU:{sku.ToUpperInvariant()}"
        };

        Assert.Equal($"ID:{id}", Describe(byId));
        Assert.Equal("SKU:ELC-0001", Describe(bySku));
    }

    [Fact]
    public void Outcome_And_Closed_Error_Support_Exhaustive_Matching()
    {
        Result<int> ok = 42;
        Result<int> missing = Error.NotFound("Item.Missing", "Not found");

        static string Format(Outcome<int> outcome) => outcome switch
        {
            OkValue<int>(var val) => $"OK:{val}",
            NotFoundError(var code, _) => $"404:{code}",
            ConflictError(var code, _) => $"409:{code}",
            ValidationError(var code, _) => $"400:{code}",
            FailureError(var code, _) => $"500:{code}"
        };

        Assert.Equal("OK:42", Format(ok.ToOutcome()));
        Assert.Equal("404:Item.Missing", Format(missing.ToOutcome()));
    }

    [Fact]
    public void PagedResult_Extension_Indexer_And_Properties_Work()
    {
        var page = new PagedResult<string>(["alpha", "beta"], Skip: 0, Take: 2, TotalCount: 5);
        var emptyPage = new PagedResult<string>([], Skip: 0, Take: 2, TotalCount: 0);

        Assert.False(page.IsEmpty);
        Assert.True(page.HasMore);
        Assert.Equal("alpha", page[0]);
        Assert.Equal("beta", page[1]);
        Assert.True(emptyPage.IsEmpty);
        Assert.False(emptyPage.HasMore);
    }

    [Fact]
    public void Field_Backed_Properties_Normalize_Domain_Values()
    {
        var category = new Category { Slug = "  Smart-Home  " };
        var product = new Product { Sku = "  elc-0042 ", Currency = " usd " };
        var customer = new Customer { Email = "  Ada.Lovelace@Example.COM  " };

        Assert.Equal("smart-home", category.Slug);
        Assert.Equal("ELC-0042", product.Sku);
        Assert.Equal("USD", product.Currency);
        Assert.Equal("ada.lovelace@example.com", customer.Email);
    }

    [Fact]
    public void Collection_Expression_With_Comparer_Deduplicates_Case_Insensitively()
    {
        HashSet<string> tags = [with(StringComparer.OrdinalIgnoreCase), "Electronics", "ELECTRONICS", "electronics"];

        Assert.Single(tags);
        Assert.Contains("electronics", tags);
    }
}
