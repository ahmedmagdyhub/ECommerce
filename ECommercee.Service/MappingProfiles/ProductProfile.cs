using AutoMapper;
using ECommerce.Shared.ProductDTOs;
using ECommercee.Domain.Entity.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Service.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand, BrandDTO>();
            CreateMap<Product, ProductDTO>().
            ForMember(dest=>dest.ProductType,opt=>opt.MapFrom(src=>src.ProductType.Name)).
            ForMember(dest => dest.ProductBrand, opt => opt.MapFrom(src => src.ProductBrand.Name)).
            ForMember(dest=>dest.PictureUrl,opt=>opt.MapFrom<ProductPictureURLResolver>());
            CreateMap<ProductType, TypeDTO>();
            CreateMap<ProductBrand, BrandDTO>();
        }
    }
}
