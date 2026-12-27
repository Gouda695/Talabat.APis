using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Order_Aggregate;

namespace Talabat.Core.Speicfications.Order_spec
{
    public class OrderWithPaymentIntentSpec : BaseOfSpeecifications<Order>
    {
        public OrderWithPaymentIntentSpec(string PaymentIntentId):base(O=>O.PaymentIntentId == PaymentIntentId)
        {
        
        
        
        }
    }
}
