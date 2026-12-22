namespace CodeAssessment.Lib.BaseInterfaces;

public interface IMapFromEntity<TDto, TEntity>
    where TDto: class, IMapFromEntity<TDto, TEntity>
    where TEntity : class
{
    static abstract TDto MapFromEntity(TEntity entity);
}
