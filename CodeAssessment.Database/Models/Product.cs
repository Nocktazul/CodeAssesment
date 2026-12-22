using CodeAssessment.Database.Interfaces;
using CodeAssessment.Database.Utils;

namespace CodeAssessment.Database.Models
{
    public class Product : IId, INew<Product>, IValidate, ICreateDateUtc, ILastUpdateUtc
    {
        public int Id { get; set; }

        public required string Description { get; set; }

        public decimal? Price { get; set; }

        public int Stock { get; set; }

        public bool AllowNegativeStock { get; set; }

        public required DateTime CreateDateUtc { get; set; }

        public required DateTime LastUpdateUtc { get; set; }

        public static Product GetNew()
        {
            return new Product()
            {
                Description = string.Empty,
                Price = 0,
                Stock = 0,
                CreateDateUtc = DateTime.UtcNow,
                LastUpdateUtc = DateTime.UtcNow
            };
        }

        public OperationResult Validate()
        {
            if (string.IsNullOrWhiteSpace(Description))
            {
                return OperationResult.GetFailure("Product description is required");
            }

            return OperationResult.GetSuccess();
        }
    }
}
