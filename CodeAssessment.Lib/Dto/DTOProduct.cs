using CodeAssessment.Database.Interfaces;
using CodeAssessment.Database.Models;
using CodeAssessment.Lib.BaseInterfaces;

namespace CodeAssessment.Lib.DTO;

public class DtoProduct : IId, IMapToEntity<Product>, IMapFromEntity<DtoProduct, Product>
{
    public int Id { get; set; }

    public required string Description { get; set; }

    public decimal? Price { get; set; }

    public required bool AllowNegativeStock { get; set; }

    public int Stock { get; set; }

    public DateTime CreateDateUTC { get; set; } = DateTime.UtcNow;

    public DateTime LastUpdateUTC { get; set; } = DateTime.UtcNow;

    public void MapToEntity(Product entity)
    {
        entity.Id = this.Id;
        entity.Description = this.Description;
        entity.Price = this.Price;
        entity.AllowNegativeStock = this.AllowNegativeStock;
        entity.Stock = this.Stock;
    }

    public static DtoProduct MapFromEntity(Product entity)
    {
        return new DtoProduct
        {
            Id = entity.Id,
            Description = entity.Description,
            Price = entity.Price,
            AllowNegativeStock = entity.AllowNegativeStock,
            Stock = entity.Stock,
            CreateDateUTC = entity.CreateDateUtc,
            LastUpdateUTC = entity.LastUpdateUtc
        };
    }
}
