using AutoMapper;
using ECommerce.Shared.OrderDTOs;
using ECommercee.Domain.Entity.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Service.MappingProfiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
             CreateMap<AddressDto,OrderAddress>().ReverseMap();
            CreateMap<OrderItem, OredrItemDto>().
        ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.ProductName)).
            ForMember(d => d.PictureUrl, o => o.MapFrom<OrderItemPictureUrlResolver>()).
            ForMember(d => d.Quantity, o => o.MapFrom(s => s.Quantity));


            CreateMap<Order, OrederToReturnDto>().
            ForMember(d => d.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod.ShortName)).
            ForMember(d => d.OredrStatus, o => o.MapFrom(s => s.OrderStatus.ToString())).
            ForMember(d => d.Total, o => o.MapFrom(s => s.GetTotal()));
        }
    }
}
