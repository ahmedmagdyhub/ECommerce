using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared.OrderDTOs
{
    public  class OrederToReturnDto
    {
        public Guid Id { get; set; }
        public string UserEmail { get; set; }=string .Empty;
        public ICollection<OredrItemDto> Items { get; set; } = new List<OredrItemDto>();
        public AddressDto Address { get; set; } = null!;
        public string DeliveryMethod= string .Empty;
        public string OredrStatus {  get; set; }= string .Empty;
        public DateTimeOffset OrderDate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
    }
}
