using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Core.Services
{
    public interface IPaymentService
    {
        // fun to create or update payment Intent
        Task<CustomerBasket? > CreateOrUpdatePaymentIntent(string BasketId); 
        Task<bool> IsPaidAsync(string paymentIntentId, decimal total);
    }
}
