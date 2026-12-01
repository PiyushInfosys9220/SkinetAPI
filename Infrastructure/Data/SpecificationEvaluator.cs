using Core.Entities;
using Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data
{
    public class SpecificationEvalutor<T> where T:BaseEntity
    {
        public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> spec)
        {
           
            if (spec.Criteria != null)
            {
                inputQuery = inputQuery.Where(spec.Criteria); // x =>x.Brand == brand
            }
            if(spec.OrderBy != null)
            {
                inputQuery = inputQuery.OrderBy(spec.OrderBy);
            }
            if(spec.OrderByDescending != null)
            {
                inputQuery = inputQuery.OrderByDescending(spec.OrderByDescending);
            }
            if (spec.IsDistinct)
            {
                inputQuery = inputQuery.Distinct();
            }

            if(spec.IsPagingEnabled)
            {
                inputQuery = inputQuery.Skip(spec.Skip).Take(spec.Take);
            }
            return inputQuery;
        }

        public static IQueryable<TResult> GetQuery<TSpec,TResult>(IQueryable<T> inputQuery, ISpecification<T ,TResult> spec)
        {

            if (spec.Criteria != null)
            {
                inputQuery = inputQuery.Where(spec.Criteria); // x =>x.Brand == brand
            }
            if (spec.OrderBy != null)
            {
                inputQuery = inputQuery.OrderBy(spec.OrderBy);
            }
            if (spec.OrderByDescending != null)
            {
                inputQuery = inputQuery.OrderByDescending(spec.OrderByDescending);
            }

            var SelectQuery = inputQuery as IQueryable<TResult>; 
            
            if (spec.Select != null)
            {
                SelectQuery = inputQuery.Select(spec.Select);
            }
            if (spec.IsDistinct)
            {
                SelectQuery = SelectQuery?.Distinct();
            }
            if (spec.IsPagingEnabled)
            {
                SelectQuery = SelectQuery?.Skip(spec.Skip).Take(spec.Take);
            }

            return SelectQuery ?? inputQuery.Cast<TResult>();
        }
    }
}
