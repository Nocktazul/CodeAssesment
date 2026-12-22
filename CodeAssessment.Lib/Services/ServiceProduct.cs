
using CodeAssessment.Database.Data;
using CodeAssessment.Database.Models;
using CodeAssessment.Database.Utils;
using CodeAssessment.Lib.DTO;
using CodeAssessment.Lib.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CodeAssessment.Lib.Services;

public class ServiceProduct(AppDbContext context) 
    : ServiceCRUD<DtoProduct, Product>(context), IServiceProduct
{
    public override string RecordNotFoundMessage => "Product not found.";

    public override string InsertFailedMessage => "Failed to insert product.";

    public override string UpdateFailedMessage => "Failed to update product.";

    public override string DeleteFailedMessage => "Failed to delete product.";

    public async Task<OperationResult> IncrementStockAsync(int productId, int quantity, CancellationToken cancellationToken)
    {
        var entity = await this._context.Products
            .Where(x => x.Id == productId)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (entity == null)
        {
            return OperationResult.GetFailure(this.RecordNotFoundMessage);
        }

        entity.Stock += quantity;

        await this._context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return OperationResult<DtoProduct>.GetSuccess(DtoProduct.MapFromEntity(entity));
    }

    public async Task<OperationResult> DecrementStockAsync(int productId, int quantity, CancellationToken cancellationToken)
    {
        var entity = await this._context.Products
            .Where(x => x.Id == productId)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (entity == null)
        {
            return OperationResult.GetFailure(this.RecordNotFoundMessage);
        }

        if (entity.Stock < quantity && !entity.AllowNegativeStock)
        {
            return OperationResult.GetFailure("The product doesn't have sufficient stock.");
        }

        entity.Stock -= quantity;

        await this._context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return OperationResult<DtoProduct>.GetSuccess(DtoProduct.MapFromEntity(entity));
    }

    public async Task<List<DtoProduct>> GetProductsWithStockLevelAsync(int min, int max, CancellationToken cancellationToken)
    {
        return await this._context.Products
            .Where(x => x.Stock >= min && x.Stock <= max)
            .Select(x => DtoProduct.MapFromEntity(x))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<List<DtoProduct>> SearchProductsAsync(string name, CancellationToken cancellationToken)
    {
        return await this._context.Products
            .Where(x => x.Description.Contains(name))
            .Select(x => DtoProduct.MapFromEntity(x))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
