using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using Talabat.APis.DTOs;
using Talabat.APis.Errors;
using Talabat.APis.Helpers;
using Talabat.Core;
using Talabat.Core.Entities;
using Talabat.Core.Repositories;
using Talabat.Core.Speicfications;

namespace Talabat.APis.Controllers
{

    public class ProductsController : ApiBaseController
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public ProductsController(IMapper mapper,
                                   IUnitOfWork unitOfWork )
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }
        [Authorize]
        [Cached(300)]
        [HttpGet]
        public async Task<ActionResult<Pagination<ProductToReturnDTO>>> GetAllProducts([FromQuery] ProductSpecParams Params)
        {
            //var Spec = new BaseOfSpeecifications<Product>();
            var Spec = new ProductSpecification(Params);
            var Products = await _unitOfWork.Repository<Product>().GetAllWithSpecAsync(Spec);
            var MappedProduct = _mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductToReturnDTO>>(Products);
            var CountSpec = new ProductWithFiltrationForCountSpec(Params);
            var Count = await _unitOfWork.Repository<Product>().GetCountWithSpecAsync(CountSpec);
            //var ReturnedObject = new Pagination<ProductToReturnDTO>()
            //{
            //    PageIndex = Params.PageIndex,
            //    PageSize = Params.PageSize,
            //    Data = MappedProduct
            //};
            return Ok(new Pagination<ProductToReturnDTO>(Params.PageIndex , Params.PageSize , MappedProduct , Count));
        }

        [Cached(300)]
        [HttpGet("{Id}")]
        [ProducesResponseType(typeof(ProductToReturnDTO), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        public async Task<ActionResult<ProductToReturnDTO>> GetProductById(int Id)
        {
            var Spec = new ProductSpecification(Id);
            var Product = await _unitOfWork.Repository<Product>().GetEntityWithSpecAsync(Spec);
            if (Product is null) return NotFound(new ApiResponse(404));
            var MappedProduct = _mapper.Map<Product, ProductToReturnDTO>(Product);
            return Ok(MappedProduct);
        }
        [Cached(600)]
        [HttpGet("Types")]
        public async Task<ActionResult<IReadOnlyList<ProductType>>> GetTypes()
        {
            var ProductTypes = await _unitOfWork.Repository<ProductType>().GetAllAsync();
            return Ok(ProductTypes);
        }
        [Cached(600)]
        [HttpGet("Brands")]
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> GetBrands()
        {
            var ProductBrands = await _unitOfWork.Repository<ProductBrand>().GetAllAsync();
            return Ok(ProductBrands);
        }
    }
}
