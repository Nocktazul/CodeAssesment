namespace CodeAssessment.Database.Interfaces
{
    public interface INew<TEntity>
        where TEntity : class, INew<TEntity>
    {
        static abstract TEntity GetNew();
    }
}
