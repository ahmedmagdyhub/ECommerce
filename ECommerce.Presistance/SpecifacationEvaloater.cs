using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presistance
{
    public static  class SpecifacationEvaloater
    {
        public static IQueryable<TEntity> CreateQuiry<TEntity,TKey>(IQueryable<TEntity> EntryPoint
            ,ISpecifacation<TEntity,TKey> Specifacation) where TEntity :BaseEntity<TKey>
        {
          var query = EntryPoint;
            if( Specifacation != null)
            {
                if(Specifacation.Criteria != null)
                {
                    query= query.Where(Specifacation.Criteria);
                }
                if(Specifacation.IncludeExpression is not null && Specifacation.IncludeExpression.Any())
                {
                    foreach(var include in Specifacation.IncludeExpression)
                    {
                        query = query.Include(include);
                    }
                } 
                if(Specifacation.OrderBy is not null)
                {
                    query = query.OrderBy(Specifacation.OrderBy);
                }
                if(Specifacation.OrderByDescending is not null)
                {
                    query=query.OrderByDescending(Specifacation.OrderByDescending);
                }
                if(Specifacation.IsMaginate )
                {
                    query = query.Skip(Specifacation.Skip).Take(Specifacation.Take);    
                }
            }
            return query;

        }
    }
}
