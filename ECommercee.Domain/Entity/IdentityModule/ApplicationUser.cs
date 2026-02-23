using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Domain.Entity.IdentityModule
{
    public class ApplicationUser : IdentityUser
    {
        public string DisPlayName { get; set; } = default!;
        public Address? Address {  get; set; }
    }
}
