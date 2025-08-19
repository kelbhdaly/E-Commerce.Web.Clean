using DomainLayer.Model;
namespace DomainLayer.Contract
{
    public interface IUnitOFWork : IDisposable
    {
        IGenericRepository<TEntity,TKey> GetRepository<TEntity , TKey>() where TEntity :BaseEntity<TKey>;
        Task<int> SaveChangesAsync();
    }
}
