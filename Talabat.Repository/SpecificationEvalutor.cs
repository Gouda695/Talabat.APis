using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Speicfications;

namespace Talabat.Repository
{
	internal static class SpecificationEvalutor<T> where T: BaseEntity
	{
        // fun to build query
        //_dbcontext.set<T>().where(p=>p.id == id ).Include(P => P.ProductBrand).Include(P => P.ProductType).ToListAsync();
        public static IQueryable<T> GetQuery(IQueryable<T> InputQuery, ISpecification<T> Spec) 
		{

			var Query = InputQuery; //_dbcontext.set<T>()
            if (Spec.Criteria is not null)  //(p=>p.id == id )
            {
			Query=Query.Where(Spec.Criteria); //_dbcontext.set<T>().where(p=>p.id == id )
            }

			#region sort
			if (Spec.OrderBy is not null)
			{
				Query = Query.OrderBy(Spec.OrderBy);
			}
			if (Spec.OrderByDesc is not null)
			{
				Query = Query.OrderByDescending(Spec.OrderByDesc);
			}
			#endregion
			//pagination
			if (Spec.IsPaginationEnabled)
			{
				Query = Query.Skip(Spec.Skip).Take(Spec.Take);
			}
            //  P => P.ProductBrand , P => P.ProductType
            if (Spec.Includes is not null)
			{
				Query = Spec.Includes.Aggregate(Query, 
					(CurrentQuery,IncludeExpression)
					=>CurrentQuery.Include(IncludeExpression));

                //_dbcontext.set<T>().where(p=>p.id == id )   -> currentquery
                //P => P.ProductBrand ,  P => P.ProductType -> IncludeExpression
            }

            return Query;

		}
	}
}
