using CodeAssessment.API.VM.Product;
using CodeAssessment.Database.Models;
using CodeAssessment.Database.Utils;
using CodeAssessment.Lib.DTO;
using CodeAssessment.Lib.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeAssessment.API.Controllers;

[ApiController]
[Route("products")]
public class ProductController (IServiceProduct service) 
    : CRUDController<IServiceProduct, CreateProductVm, UpdateProductV, DtoProduct, Product>(service)
{

    [HttpPost("{id}/decrement-stock/{quantity}")]
    public async Task<ActionResult<OperationResult>> DecrementStockAsync(
        [FromRoute] int id, 
        [FromRoute] int quantity, 
        CancellationToken cancellationToken)
    {
        var result = await this._service.DecrementStockAsync(id, quantity, cancellationToken);
        return this.HandleOperationResultAsync<OperationResult>(result);
    }

    [HttpPost("{id}/add-to-stock/{quantity}")]
    public async Task<ActionResult<OperationResult>> AddToStockAsync(
        [FromRoute] int id,
        [FromRoute] int quantity,
        CancellationToken cancellationToken)
    {
        var result = await this._service.IncrementStockAsync(id, quantity, cancellationToken);
        return this.HandleOperationResultAsync<OperationResult>(result);
    }


    [HttpGet("search")]
    public async Task<List<DtoProduct>> GetByIdAsync(
        [FromQuery] string name, 
        CancellationToken cancellationToken)
    {
        return await this._service.SearchProductsAsync(name, cancellationToken);
    }

    [HttpGet("stock-level")]
    public async Task<List<DtoProduct>> GetByIdAsync(
        [FromQuery] int min, 
        [FromQuery] int max, 
        CancellationToken cancellationToken)
    {
        if (min > max)
        {
            (min, max) = (max, min);
        }

        return await this._service.GetProductsWithStockLevelAsync(min, max, cancellationToken);
    }
}
