using CodeAssessment.API.Interfaces;
using CodeAssessment.Lib.DTO;

namespace CodeAssessment.API.VM.Product;

public class CreateProductVm : IMapToDto<DtoProduct>
{
    public required string Description { get; set; }

    public decimal? Price { get; set; }

    public required bool AllowNegativeStock { get; set; }

    public int Stock { get; set; }

    public DtoProduct MapToDto()
    {
        return new DtoProduct
        {
            Description = this.Description,
            Price = this.Price,
            AllowNegativeStock = this.AllowNegativeStock,
            Stock = this.Stock
        };
    }
}
