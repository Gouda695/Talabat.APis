using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Core.Speicfications
{
	public interface ISpecification<T> where T: BaseEntity
	{
        // sign for property for where condition [where (p => P.id == id ) ]
        public Expression<Func<T,bool>> Criteria { get; set; }
        // sign for property for list of include [include (p = p.productbrand).include (p = p.productType)]
        public List<Expression<Func<T, object>>> Includes { get; set; }
        public Expression<Func<T,object>> OrderBy { get; set; }
        public Expression<Func<T, object>> OrderByDesc { get; set; }

        //skip
        public int Skip { get; set; }
        //take
        public int Take { get; set; }

        public bool IsPaginationEnabled { get; set; }
    }
}
