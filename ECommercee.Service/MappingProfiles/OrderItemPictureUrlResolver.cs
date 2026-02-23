using AutoMapper;
using AutoMapper.Execution;
using ECommerce.Shared.OrderDTOs;
using ECommercee.Domain.Entity.OrderModule;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Service.MappingProfiles
{
    public class OrderItemPictureUrlResolver : IValueResolver<OrderItem, OredrItemDto, string>
    {
        private readonly IConfiguration _configuration;

        public OrderItemPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string Resolve(OrderItem source, OredrItemDto destination, string destMember, ResolutionContext context)
        {
            if(string .IsNullOrEmpty(source .Product.PictureUrl)) return string .Empty;
            if(source.Product.PictureUrl.StartsWith("http")) return source .Product.PictureUrl;
            var BaseUrl = _configuration.GetSection("URLs")["BaseURL"];
            if(string .IsNullOrEmpty(BaseUrl)) return string .Empty;
            return $"{BaseUrl}{source.Product.PictureUrl}";
        }
    }
}
