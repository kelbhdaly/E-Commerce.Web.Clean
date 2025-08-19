using DomainLayer.Contract;
using DomainLayer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementation.Specifications
{
    abstract class BaseSpecifications<TEntity, TKey> : ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {

        #region Filtering
        protected BaseSpecifications(Expression<Func<TEntity, bool>>? CriteriaExpression)
        {
            Criteria = CriteriaExpression;
        }
        public Expression<Func<TEntity, bool>>? Criteria { get; private set; }

        #endregion

        #region Includes
        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];

        protected void AddInclude(Expression<Func<TEntity, object>> includeExpressions)
            => IncludeExpressions.Add(includeExpressions);

        #endregion


        #region OrderByAsending && OrderByDescending
        public Expression<Func<TEntity, object>> OrderBy { get; private set; }
        protected void AddOrderBy(Expression<Func<TEntity, object>> orderByExp) => OrderBy = orderByExp;
        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }

        protected void AddOrderByDescending(Expression<Func<TEntity, object>> orderByDescendingExp) => OrderByDescending = orderByDescendingExp;


        #endregion


        #region Pagination

        public int Take { get; private set; }

        public int Skip { get; private set; }

        public bool IsPagination { get; set; }


        public void ApplyPagination(int pageSize , int pageIndex)
        {
            IsPagination = true;
            Take = pageIndex;
            Skip =(pageIndex-1) * pageSize;
        }
        #endregion
    }
}
