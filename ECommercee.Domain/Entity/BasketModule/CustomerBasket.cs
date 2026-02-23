using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Domain.Entity.BasketModule
{
    public class CustomerBasket
    {
        public string id { get; set; } = default!;
       public  ICollection<BasketItem> Items { get; set; } = [];
      public int ? DeliveryMethodId { get; set; }
        public string? PaymentIntentid { get; set; }
        public string? CliantSecret { get; set; }
        public decimal ? shippingCost { get; set; }


    }
}
