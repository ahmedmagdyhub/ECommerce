using ECommerce.Presistance.Data.DBContexts;
using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presistance.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbContext;
        private readonly Dictionary<Type, object> _repository=[];
        public UnitOfWork(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var Entitytype = typeof(TEntity);
            if(_repository.TryGetValue(Entitytype, out object? repository))
                return (IGenericRepository<TEntity,TKey >) repository!;

            var NewRepo = new GenericRepository<TEntity,TKey>(_dbContext);
            _repository[Entitytype] = NewRepo;
            return NewRepo;
        }

        public async Task<int> SaveChangeAsync() =>await _dbContext.SaveChangesAsync();
        
    }
}
