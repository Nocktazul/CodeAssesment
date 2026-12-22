using CodeAssessment.Database.Utils;

namespace CodeAssessment.Lib.BaseInterfaces;

public interface IServiceCRUD<TDto, TEntity>
    where TDto : class, IMapToEntity<TEntity>, IMapFromEntity<TDto, TEntity>
    where TEntity : class
{
    Task<List<TDto>> GetAsync(CancellationToken cancellationToken);

    Task<OperationResult<TDto>> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<OperationResult> CreateAsync(TDto item, CancellationToken cancellationToken);

    Task<OperationResult> UpdateAsync(TDto item, CancellationToken cancellationToken);

    Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken);

    string RecordNotFoundMessage { get; }

    string UpdateFailedMessage { get; }

    string InsertFailedMessage { get; }

    string DeleteFailedMessage { get; }
}
