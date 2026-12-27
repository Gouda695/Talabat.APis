using Microsoft.Extensions.Configuration;
using Stripe;
using Talabat.Core;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Order_Aggregate;
using Talabat.Core.Repositories;
using Talabat.Core.Services;
using Product = Talabat.Core.Entities.Product;

namespace Talabat.Service
{
    public class PaymentService : IPaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IConfiguration configuration,
                              IBasketRepository basketRepository,
                              IUnitOfWork unitOfWork)
        {
            _configuration = configuration;
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
        }

        // This is a demo shop: refuse anything but a Stripe test key so no real card can be charged.
        private void UseTestKey()
        {
            var key = _configuration["StripeKeys:SecretKey"];
            if (key is null || !key.StartsWith("sk_test_"))
                throw new InvalidOperationException("A Stripe test secret key (sk_test_...) is required.");
            StripeConfiguration.ApiKey = key;
        }

        public async Task<bool> IsPaidAsync(string paymentIntentId, decimal total)
        {
            UseTestKey();
            var intent = await new PaymentIntentService().GetAsync(paymentIntentId);
            return intent.Status == "succeeded" && intent.Amount == (long)(total * 100);
        }

        public async Task<CustomerBasket?> CreateOrUpdatePaymentIntent(string BasketId)
        {
            UseTestKey();

            var basket = await _basketRepository.GetBasketAsync(BasketId);
            if (basket?.Items is null || basket.Items.Count == 0) return null;

            var shippingPrice = 0m;
            if (basket.DeliveryMethodId.HasValue)
            {
                var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>()
                    .GetByIdAsync(basket.DeliveryMethodId.Value);
                shippingPrice = deliveryMethod?.Cost ?? 0m;
            }

            foreach (var item in basket.Items)
            {
                var product = await _unitOfWork.Repository<Product>().GetByIdAsync(item.Id);
                if (product is null || item.Quantity < 1) return null;
                if (item.Price != product.Price)
                {
                    item.Price = product.Price;
                }
            }

            var subTotal = basket.Items.Sum(item => item.Price * item.Quantity);
            var service = new PaymentIntentService();

            PaymentIntent paymentIntent;

            var amount = (long)((subTotal + shippingPrice) * 100);

            if (string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var options = new PaymentIntentCreateOptions
                {
                    Amount = amount,
                    Currency = "usd",
                    PaymentMethodTypes = new List<string> { "card" }
                };
                paymentIntent = await service.CreateAsync(options);
                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClientSecret = paymentIntent.ClientSecret;
            }
            else
            {
                var options = new PaymentIntentUpdateOptions
                {
                    Amount = amount
                };
                paymentIntent = await service.UpdateAsync(basket.PaymentIntentId, options);
                basket.ClientSecret = paymentIntent.ClientSecret; // optional, for frontend refresh
            }

            await _basketRepository.UpdateBasketAsync(basket);
            return basket;
        }
    }
}