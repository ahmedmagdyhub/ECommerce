using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared.IdentityDTO
{
    public record  RegisterDto([EmailAddress]string Email,string DisPlayName,string UserName,string Password,[Phone]string PhoneNumber);
    
}
