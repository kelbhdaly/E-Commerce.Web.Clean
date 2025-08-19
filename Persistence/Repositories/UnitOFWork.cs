using DomainLayer.Contract;
using DomainLayer.Model;
using Persistence.Data.DbContexts;

namespace Persistence.Repositories
{
    public class UnitOFWork(StoreDbContext _dbContext) : IUnitOFWork
    {
        private readonly Dictionary<string, object> _repositories = [];

        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            //Get Type Name
            var TypeName = typeof(TEntity).Name;

            //Dic<String , Object> => String (Key) , Object (Repository)
            if (_repositories.ContainsKey(TypeName))
                return (IGenericRepository<TEntity, TKey>) _repositories[TypeName];
            else
            {
                //Create New Repository
                var Repository = new GenericRepository<TEntity , TKey>(_dbContext);

                //Store 
                _repositories["TypeName"] = Repository;
                return Repository;         
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
