using AutoMapper;
using ECommerce.Shared.BasketDTOs;
using ECommercee.Domain.Entity.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Service.MappingProfiles
{
    public  class BAsketProfile : Profile
    {
        public BAsketProfile()
        {
         CreateMap<CustomerBasket,BasketDTO>().ReverseMap();
            CreateMap <BasketItem,BasketItemsDTO>().ReverseMap();
        }
    }
}
