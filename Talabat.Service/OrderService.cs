using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Order_Aggregate;
using Talabat.Core.Repositories;
using Talabat.Core.Services;
using Talabat.Core.Speicfications.Order_spec;

namespace Talabat.Service
{
    public class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPaymentService _paymentService;

        public OrderService(IBasketRepository basketRepository,
                           IUnitOfWork unitOfWork ,
                           IPaymentService paymentService)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            this._paymentService = paymentService;
        }
        public async Task<Order?> CreateOrderAsync(string buyerEmail, string basketId, int DeliveryMethodId, Address ShippingAddress)
        {
            var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetByIdAsync(DeliveryMethodId);
            if (deliveryMethod is null) return null;

            // Makes sure the basket has a payment intent for the current total.
            var basket = await _paymentService.CreateOrUpdatePaymentIntent(basketId);
            if (basket?.PaymentIntentId is null || basket.Items is null || basket.Items.Count == 0) return null;

            var orderItems = new List<OrderItem>();
            foreach (var item in basket.Items)
            {
                var product = await _unitOfWork.Repository<Product>().GetByIdAsync(item.Id);
                if (product is null || item.Quantity < 1) return null;
                var ordered = new ProductItemOrder(product.Id, product.Name, product.PictureUrl);
                orderItems.Add(new OrderItem(ordered, product.Price, item.Quantity));
            }

            var spec = new OrderWithPaymentIntentSpec(basket.PaymentIntentId);
            var existing = await _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(spec);
            if (existing is not null)
            {
                if (existing.BuyerEmail != buyerEmail || existing.Status != OrderStatus.Pending) return null;
                _unitOfWork.Repository<Order>().Delete(existing);
            }

            var subTotal = orderItems.Sum(item => item.Price * item.Quantity);
            var order = new Order(buyerEmail, ShippingAddress, deliveryMethod, orderItems, subTotal, basket.PaymentIntentId);
            await _unitOfWork.Repository<Order>().AddAsync(order);
            var result = await _unitOfWork.CompleteAsync();
            return result <= 0 ? null : order;
        }

        public async Task<Order?> ConfirmPaymentAsync(string buyerEmail, int orderId)
        {
            var order = await GetOrdersByIdForSpecificUserAsync(buyerEmail, orderId);
            if (order is null) return null;
            if (order.Status == OrderStatus.PaymentReceived) return order;

            // Ask Stripe directly; the browser's word is not trusted.
            if (await _paymentService.IsPaidAsync(order.PaymentIntentId, order.GetTotal()))
            {
                order.Status = OrderStatus.PaymentReceived;
                await _unitOfWork.CompleteAsync();
            }
            return order;
        }

        public async Task<Order> GetOrdersByIdForSpecificUserAsync(string buyerEmail, int orderId)
        {
            var Spec = new OrderSpecifications(buyerEmail , orderId);
            var Order = await _unitOfWork.Repository<Order>().GetEntityWithSpecAsync(Spec);
            return Order; 


        }

        public async Task<IReadOnlyList<Order>> GetOrdersForSpecificUserAsync(string buyerEmail)
        {
            var Spec = new OrderSpecifications(buyerEmail);
            var Orders = await _unitOfWork.Repository<Order>().GetAllWithSpecAsync(Spec);
            return Orders;
        }
    }
}

