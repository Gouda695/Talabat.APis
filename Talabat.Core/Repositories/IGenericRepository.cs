using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Speicfications;

namespace Talabat.Core.Repositories
{
	public interface IGenericRepository<T> where T : BaseEntity
	{

		#region without spec
		public Task<IReadOnlyList<T>> GetAllAsync();
		public Task<T> GetByIdAsync(int id); 
		#endregion

		#region with spec
		public Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> Spic);
		public Task<T> GetEntityWithSpecAsync(ISpecification<T> Spic);
		#endregion
		Task<int> GetCountWithSpecAsync(ISpecification<T> Spec);
        Task AddAsync(T item);

		void Delete(T item);

	     void Update(T item);
    }
}
