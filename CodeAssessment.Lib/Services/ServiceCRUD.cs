using CodeAssessment.Database.Data;
using CodeAssessment.Database.Interfaces;
using CodeAssessment.Database.Utils;
using CodeAssessment.Lib.BaseInterfaces;
using CodeAssessment.Lib.Utils;
using Microsoft.EntityFrameworkCore;

namespace CodeAssessment.Lib.Services
{
    public class ServiceCRUD<TDto, TEntity>(AppDbContext context) 
        : IServiceCRUD<TDto, TEntity>
        where TDto : class, IId, IMapToEntity<TEntity>, IMapFromEntity<TDto, TEntity>
        where TEntity : class, IId, ICreateDateUtc, ILastUpdateUtc, INew<TEntity>, IValidate
    {
        protected AppDbContext _context = context;

        public async Task<List<TDto>> GetAsync(CancellationToken cancellationToken)
        {
            return [.. (await this._context.Set<TEntity>()
                    .AsNoTracking()
                    .OrderBy(x => x.Id)
                    .ToListAsync(cancellationToken)
                    .ConfigureAwait(false))
                    .Select(TDto.MapFromEntity)];
        }

        public async Task<OperationResult<TDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await this._context.Set<TEntity>()
                .Where(x => x.Id == id)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken)
                .ConfigureAwait(false);

            return entity == null ?
                OperationResult<TDto>.GetFailure(this.RecordNotFoundMessage)
                : OperationResult<TDto>.GetSuccess(TDto.MapFromEntity(entity));
        }

        public async Task<OperationResult> CreateAsync(TDto item, CancellationToken cancellationToken)
        {
            return await Operations.ExecuteAsync(async () =>
            {
                var newEntity = TEntity.GetNew();
                item.MapToEntity(newEntity);

                newEntity.CreateDateUtc = DateTime.UtcNow;
                newEntity.LastUpdateUtc = DateTime.UtcNow;

                var validationResult = newEntity.Validate();

                this._context.Set<TEntity>().Add(newEntity);

                if (!validationResult.Success)
                {
                    return validationResult;
                }

                _ = await this._context
                    .SaveChangesAsync(cancellationToken)
                    .ConfigureAwait(false);

                return OperationResult.GetSuccess();
            });
        }

        public async Task<OperationResult> UpdateAsync(TDto item, CancellationToken cancellationToken)
        {
            return await Operations.ExecuteAsync(async () =>
            {
                var entity = await this._context.Set<TEntity>()
                    .Where(x => x.Id == item.Id)
                    .FirstOrDefaultAsync(cancellationToken)
                    .ConfigureAwait(false);

                if (entity is null)
                {
                    return OperationResult.GetFailure(this.RecordNotFoundMessage);
                }

                item.MapToEntity(entity);

                entity.LastUpdateUtc = DateTime.UtcNow;

                var validationResult = entity.Validate();

                if (!validationResult.Success)
                {
                    return validationResult;
                }

                _ = await this._context
                    .SaveChangesAsync(cancellationToken)
                    .ConfigureAwait(false);

                return OperationResult.GetSuccess();
            },
            this.UpdateFailedMessage);
        }

        public async Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            return await Operations.ExecuteAsync(async () =>
            {
                _ = await this._context.Set<TEntity>()
                    .Where(x => x.Id == id)
                    .ExecuteDeleteAsync(cancellationToken)
                    .ConfigureAwait(false);

                return OperationResult.GetSuccess();
            },
            this.DeleteFailedMessage);
        }

        public virtual string RecordNotFoundMessage { get; } = "Record not found.";

        public virtual string UpdateFailedMessage { get; } = "Update failed.";

        public virtual string InsertFailedMessage { get; } = "Insert failed.";

        public virtual string DeleteFailedMessage { get; } = "Delete failed.";
    }
}
