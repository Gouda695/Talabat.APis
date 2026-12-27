using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;
using Talabat.Core.Entities;
using Talabat.Core.Repositories;
using Talabat.Repository.Data;

namespace Talabat.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreContext _dbContext;
        private Hashtable _repositories;

        public UnitOfWork(StoreContext dbContext)
        {
            _dbContext = dbContext;
            _repositories = new Hashtable();
        }
        public async Task<int> CompleteAsync()
         => await _dbContext.SaveChangesAsync();
        
        

        public async ValueTask DisposeAsync()
         => await _dbContext.DisposeAsync();

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            //hashtable is key and value 
            // key => product , order
            // value => GenaricRepistory<product>
            var type = typeof(TEntity).Name; //product , order
            if (!_repositories.ContainsKey(type))
            {
                var Repository = new GenericRepository<TEntity>(_dbContext); //GenaricRepistory<product>
                _repositories.Add(type, Repository); //store in hashtable
            }
            return _repositories[type] as IGenericRepository<TEntity>;
        }
    }
}
