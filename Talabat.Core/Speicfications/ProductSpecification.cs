using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Core.Speicfications
{
	public class ProductSpecification:BaseOfSpeecifications<Product>
	{
		// ctor is used for get all products
        public ProductSpecification(ProductSpecParams Params) :
			base( p =>
			(string.IsNullOrEmpty(Params.Search ) || p.Name.ToLower().Contains ( Params.Search))
			&&
			(!Params.BrandId.HasValue || p.ProductBrandId == Params.BrandId)
			&& 
			(!Params.TypeId.HasValue || p.ProductTypeId == Params.TypeId)
			)
        {
            Includes.Add(P => P.ProductBrand);
			Includes.Add(P => P.ProductType);
			if (!string.IsNullOrEmpty(Params.Sort))
			{
				switch (Params.Sort)
				{
					case "PriceAsc":
						AddOrderBy(p => p.Price);
						break;
                    case "PriceDesc":
                        AddOrderByDescending(p => p.Price);
                        break;
						default:
                        AddOrderBy(p=>p.Name);
						break;
                }
			}
			ApplyPagination(Params.PageSize *(Params.PageIndex - 1) , Params.PageSize);
		}
		// get product by id
        public ProductSpecification(int Id):base(P=>P.Id ==Id) 
        {

			Includes.Add(P => P.ProductBrand);
			Includes.Add(P => P.ProductType);

		}
	}
}
