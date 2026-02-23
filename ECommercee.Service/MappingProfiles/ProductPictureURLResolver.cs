using AutoMapper;
using AutoMapper.Execution;
using AutoMapper.Internal;
using ECommerce.Shared.ProductDTOs;
using ECommercee.Domain.Entity.ProductModule;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Service.MappingProfiles
{
    public class ProductPictureURLResolver : IValueResolver<Product, ProductDTO, string>
    {
        private readonly IConfiguration _configuration;

        public ProductPictureURLResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string Resolve(Product source, ProductDTO destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl)) return string.Empty;

            if(source.PictureUrl.StartsWith("http")) return source.PictureUrl;

            var BaseURL = _configuration.GetSection("URLs")["BaseURL"];

            if(string.IsNullOrEmpty(BaseURL)) return string.Empty;

            var PicURL = $"{BaseURL}/{source.PictureUrl}";
            return PicURL;
        }
    }
}
