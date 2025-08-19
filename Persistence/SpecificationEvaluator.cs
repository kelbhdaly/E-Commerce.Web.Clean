using DomainLayer.Contract;
using DomainLayer.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    static  class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> InputQuery  , ISpecification<TEntity , TKey> specification) where TEntity :BaseEntity<TKey>
        {
            var query = InputQuery;

            if(specification.Criteria is not null)
            {
                query = query.Where(specification.Criteria);
            }
            if(specification.OrderBy is not null)
            {
                query = query.OrderBy(specification.OrderBy);
            }
            else if (specification.OrderByDescending is not null)
            {
                query = query.OrderByDescending(specification.OrderByDescending);
            }
            if (specification.IncludeExpressions is not null && specification.IncludeExpressions.Count>0)
            {
          
                query = specification.IncludeExpressions.Aggregate(query, (CurrentQuery, IncludeExp) =>
                CurrentQuery.Include(IncludeExp));
                
            }

            if(specification.IsPagination)
            {
                query = query.Skip(specification.Skip).Take(specification.Take);
            }

            return query;
        }
    }
}
