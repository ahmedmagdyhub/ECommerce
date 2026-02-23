using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Service.Specifacations
{
    public abstract class BaseSpecifacation<TEntity, TKey> : ISpecifacation<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {

        #region INCLUDE
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpression { get; } = [];
        protected void AddInclude(Expression<Func<TEntity, object>> includeexpression)
        {
            IncludeExpression.Add(includeexpression);
        }

        #endregion

        #region CRITERIA
        public Expression<Func<TEntity, bool>> Criteria { get; }
        protected BaseSpecifacation(Expression<Func<TEntity, bool>> criteria)
        {
            Criteria = criteria;
        }

        #endregion

        #region ODER
        public Expression<Func<TEntity, object>> OrderBy { get; private set; }
        protected void AddOrderBy(Expression<Func<TEntity, object>> expression)
        {
            OrderBy = expression;
        }
        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }
        

        protected void AddOrderByDecsending(Expression<Func<TEntity, object>> expression)
        {
            OrderByDescending = expression;
        }
        #endregion

        #region Magination
        public int Take { get;  set; }
        public int Skip { get;  set; }
        public bool IsMaginate { get;  set; }

        protected void AddApllyingMagination(int pagesize,int PageIndex)
        {
            Take = pagesize;
            IsMaginate=true;
            Skip = (PageIndex - 1) * pagesize;

        }
        #endregion



    }
}
