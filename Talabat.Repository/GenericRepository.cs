using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Repositories;
using Talabat.Core.Speicfications;
using Talabat.Repository.Data;

namespace Talabat.Repository
{
	public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
	{
		private readonly StoreContext _dbcontext;

		public GenericRepository(StoreContext dbcontext )
        {
			_dbcontext = dbcontext;
		}
		#region with out spec
		public async Task<IReadOnlyList<T>> GetAllAsync()
		{
			if (typeof(T) == typeof(Product))
				return (IReadOnlyList<T>)await _dbcontext.Products.Include(P => P.ProductBrand).Include(P => P.ProductType).ToListAsync();
			return await _dbcontext.Set<T>().ToListAsync();
		}
		public async Task<T> GetByIdAsync(int id)
		{
			return await _dbcontext.Set<T>().FindAsync(id);
		} 
		#endregion

		#region with spec
		public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> Spec)
		{
			return await ApplySpecification(Spec).ToListAsync();
		}


		public async Task<T> GetEntityWithSpecAsync(ISpecification<T> Spec)
		{
			return await ApplySpecification(Spec).FirstOrDefaultAsync();
		}
		private IQueryable<T> ApplySpecification(ISpecification<T> Spec)
		{
			return SpecificationEvalutor<T>.GetQuery(_dbcontext.Set<T>(), Spec);
		}
		#endregion
		public async Task<int> GetCountWithSpecAsync(ISpecification<T> Spec)
		{
			return await ApplySpecification(Spec).CountAsync();
		}

        public async Task AddAsync(T item)
        {
         await _dbcontext.Set<T>().AddAsync(item);
        }

        public void Delete(T item)
        
			=> _dbcontext.Set<T>().Remove(item);
        

        public void Update(T item)
        => _dbcontext.Set<T>().Update(item);
    }
}
