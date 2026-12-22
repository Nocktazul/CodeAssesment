using CodeAssessment.Database.Models;
using CodeAssessment.Database.Utils;
using CodeAssessment.Lib.BaseInterfaces;
using CodeAssessment.Lib.DTO;


namespace CodeAssessment.Lib.Interfaces;

public interface IServiceProduct : IServiceCRUD<DtoProduct, Product>
{
    Task<OperationResult> DecrementStockAsync(int productId, int quantity, CancellationToken cancellationToken);
    
    Task<OperationResult> IncrementStockAsync(int productId, int quantity, CancellationToken cancellationToken);
    
    Task<List<DtoProduct>> SearchProductsAsync(string name, CancellationToken cancellationToken);
    
    Task<List<DtoProduct>> GetProductsWithStockLevelAsync(int min, int max, CancellationToken cancellationToken);
}
