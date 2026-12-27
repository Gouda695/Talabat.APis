using System.Text.RegularExpressions;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Talabat.APis.DTOs;
using Talabat.APis.Errors;
using Talabat.Core.Entities;
using Talabat.Core.Repositories;

namespace Talabat.APis.Controllers
{
    [Route("api/basket")]
    public class BasketController : ApiBaseController
    {
        private static readonly Regex ValidId = new("^[A-Za-z0-9-]{8,64}$", RegexOptions.Compiled);
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketController(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<CustomerBasket>> GetCustomerBasket(string basketId)
        {
            if (!ValidId.IsMatch(basketId)) return BadRequest(new ApiResponse(400, "Invalid basket id"));
            var basket = await _basketRepository.GetBasketAsync(basketId);
            return basket ?? new CustomerBasket(basketId);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerBasket>> UpdateBasket(CustomerBasketDto basket)
        {
            if (!ValidId.IsMatch(basket.Id)) return BadRequest(new ApiResponse(400, "Invalid basket id"));
            var mapped = _mapper.Map<CustomerBasketDto, CustomerBasket>(basket);

            // Payment fields belong to the server; never take them from the client.
            var stored = await _basketRepository.GetBasketAsync(basket.Id);
            mapped.PaymentIntentId = stored?.PaymentIntentId;
            mapped.ClientSecret = stored?.ClientSecret;

            var saved = await _basketRepository.UpdateBasketAsync(mapped);
            if (saved is null) return BadRequest(new ApiResponse(400));
            return Ok(saved);
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteBasket(string basketId)
        {
            if (!ValidId.IsMatch(basketId)) return BadRequest(new ApiResponse(400, "Invalid basket id"));
            return await _basketRepository.DeleteBasketAsync(basketId);
        }
    }
}
