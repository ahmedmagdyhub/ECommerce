using ECommerce.Presistance.Data.DBContexts;
using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presistance.Repository
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly StoreDbContext _dbContext;

        public GenericRepository(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddAsync(TEntity entity) => await _dbContext.Set<TEntity>().AddAsync(entity);


        public async Task<IEnumerable<TEntity>> GetAllAsync() => await _dbContext.Set<TEntity>().ToListAsync();

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifacation<TEntity, TKey> specifacation)
        {
            return await SpecifacationEvaloater.CreateQuiry(_dbContext.Set<TEntity>(), specifacation).ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(TKey id)=>await   _dbContext.Set<TEntity>().FindAsync(id);

        public async Task<TEntity?> GetByIdAsync(ISpecifacation<TEntity, TKey> specifacation)
        {
            return await SpecifacationEvaloater.CreateQuiry(_dbContext.Set<TEntity>(), specifacation).FirstOrDefaultAsync();
        }

        public void Remove(TEntity entity) => _dbContext.Set<TEntity>().Remove(entity);
        

        public void Update(TEntity entity)=> _dbContext.Set<TEntity>().Update(entity);
        
    }
}
