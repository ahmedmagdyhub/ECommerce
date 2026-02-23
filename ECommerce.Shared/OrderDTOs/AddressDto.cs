using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared.OrderDTOs
{
    public record  AddressDto(string FirstName,string LastName,string Street,string Country,string City);
    
}
