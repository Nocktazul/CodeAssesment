using CodeAssessment.Database.Data;
using CodeAssessment.Database.Models;
using CodeAssessment.Database.Utils;
using CodeAssessment.Lib.DTO;
using CodeAssessment.Lib.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CodeAssessment.Lib.Tests.Services;

public class ServiceProductTests
{
    private static readonly CancellationToken NoCancellation = CancellationToken.None;

    [Fact]
    public async Task IncrementStockAsync_IncreasesStockAndReturnsUpdatedProduct()
    {
        await using var context = CreateContext();
        var product = AddProduct(context, "Keyboard", stock: 5);
        var service = new ServiceProduct(context);

        var result = await service.IncrementStockAsync(product.Id, 3, NoCancellation);

        Assert.True(result.Success);
        var data = Assert.IsType<OperationResult<DtoProduct>>(result).Data!;
        Assert.Equal(8, data.Stock);
        Assert.Equal(8, (await context.Products.FindAsync(product.Id))!.Stock);
    }

    [Fact]
    public async Task IncrementStockAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        await using var context = CreateContext();
        var service = new ServiceProduct(context);

        var result = await service.IncrementStockAsync(42, 3, NoCancellation);

        Assert.False(result.Success);
        Assert.Equal("Product not found.", result.Message);
    }

    [Fact]
    public async Task DecrementStockAsync_WithSufficientStock_DecreasesStock()
    {
        await using var context = CreateContext();
        var product = AddProduct(context, "Mouse", stock: 5);
        var service = new ServiceProduct(context);

        var result = await service.DecrementStockAsync(product.Id, 2, NoCancellation);

        Assert.True(result.Success);
        Assert.Equal(3, Assert.IsType<OperationResult<DtoProduct>>(result).Data!.Stock);
        Assert.Equal(3, (await context.Products.FindAsync(product.Id))!.Stock);
    }

    [Fact]
    public async Task DecrementStockAsync_WithoutSufficientStockAndNegativeStockDisabled_ReturnsFailure()
    {
        await using var context = CreateContext();
        var product = AddProduct(context, "Monitor", stock: 2);
        var service = new ServiceProduct(context);

        var result = await service.DecrementStockAsync(product.Id, 3, NoCancellation);

        Assert.False(result.Success);
        Assert.Equal("The product doesn't have sufficient stock.", result.Message);
        Assert.Equal(2, (await context.Products.FindAsync(product.Id))!.Stock);
    }

    [Fact]
    public async Task DecrementStockAsync_WhenNegativeStockIsAllowed_ProducesNegativeStock()
    {
        await using var context = CreateContext();
        var product = AddProduct(context, "Cable", stock: 2, allowNegativeStock: true);
        var service = new ServiceProduct(context);

        var result = await service.DecrementStockAsync(product.Id, 3, NoCancellation);

        Assert.True(result.Success);
        Assert.Equal(-1, (await context.Products.FindAsync(product.Id))!.Stock);
    }

    [Fact]
    public async Task DecrementStockAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        await using var context = CreateContext();
        var service = new ServiceProduct(context);

        var result = await service.DecrementStockAsync(42, 1, NoCancellation);

        Assert.False(result.Success);
        Assert.Equal("Product not found.", result.Message);
    }

    [Fact]
    public async Task SearchProductsAsync_ReturnsProductsWithMatchingDescription()
    {
        await using var context = CreateContext();
        AddProduct(context, "Wireless Keyboard", stock: 4);
        AddProduct(context, "Wired Mouse", stock: 8);
        AddProduct(context, "Keyboard Cover", stock: 1);
        var service = new ServiceProduct(context);

        var result = await service.SearchProductsAsync("Keyboard", NoCancellation);

        Assert.Equal(2, result.Count);
        Assert.All(result, product => Assert.Contains("Keyboard", product.Description));
    }

    [Fact]
    public async Task GetProductsWithStockLevelAsync_ReturnsProductsWithinInclusiveRange()
    {
        await using var context = CreateContext();
        AddProduct(context, "Low stock", stock: 2);
        AddProduct(context, "At minimum", stock: 3);
        AddProduct(context, "In range", stock: 5);
        AddProduct(context, "At maximum", stock: 7);
        AddProduct(context, "High stock", stock: 8);
        var service = new ServiceProduct(context);

        var result = await service.GetProductsWithStockLevelAsync(3, 7, NoCancellation);

        Assert.Equal(new[] { 3, 5, 7 }, result.Select(product => product.Stock).Order().ToArray());
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"products-tests-{Guid.NewGuid()}")
            .Options;
        return new AppDbContext(options);
    }

    private static Product AddProduct(AppDbContext context, string description, int stock, bool allowNegativeStock = false)
    {
        var product = new Product
        {
            Description = description,
            Price = 10,
            Stock = stock,
            AllowNegativeStock = allowNegativeStock,
            CreateDateUtc = DateTime.UtcNow,
            LastUpdateUtc = DateTime.UtcNow
        };
        context.Products.Add(product);
        context.SaveChanges();
        return product;
    }
}
