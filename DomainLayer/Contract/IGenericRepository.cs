using DomainLayer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contract
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        //Add
        Task AddAsync(TEntity entity);
        //Update
        void Update(TEntity entity);
        //Delete
        void Delete(TEntity entity);
        //Get All
        Task<IEnumerable<TEntity>> GetAllAsync();
        //Get By Id
        Task<TEntity?> GetByIdAsync(TKey id );

        #region With Specification 
        //Get All 
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification);
        //Get By Id
        Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification);

        Task<int> countAsync(ISpecification<TEntity , TKey> specification);

        #endregion 
        
    }
}
