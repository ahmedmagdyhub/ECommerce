using ECommercee.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Domain.Contracts
{
    public interface ISpecifacation<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
      public  ICollection<Expression<Func<TEntity, object>>> IncludeExpression {get;}
        public Expression<Func<TEntity,bool>> Criteria { get;}
        public Expression<Func<TEntity,object>> OrderBy { get;}
        public Expression<Func<TEntity, object>> OrderByDescending { get; }

        public int Take { get; set;}
        public int Skip { get; set;}
        public bool IsMaginate { get; set;}

    }
}
