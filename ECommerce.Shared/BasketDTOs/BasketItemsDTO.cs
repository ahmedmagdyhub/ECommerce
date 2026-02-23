using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared.BasketDTOs
{
    public record BasketItemsDTO(int id,string ProductName,string PictureUrl,decimal Price,int Quantity );
    
}
