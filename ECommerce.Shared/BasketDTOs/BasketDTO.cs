using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared.BasketDTOs
{
    public record BasketDTO(string id,ICollection<BasketItemsDTO> items,
         int? DeliveryMethodId ,
     string? PaymentIntentid ,
     string? CliantSecret ,
     decimal? shippingCodt );
    
}
