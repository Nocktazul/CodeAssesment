namespace CodeAssessment.Lib.BaseInterfaces;

public interface IMapToEntity<TEntity>
    where TEntity : class
{
    void MapToEntity(TEntity entity);
}
