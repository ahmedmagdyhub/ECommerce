using ECommerce.Presentation.Attributes;
using ECommerce.Shared;
using ECommerce.Shared.ProductDTOs;
using ECommercee.ServiceAbstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace ECommerce.Presentation.Controllers
{

    public class ProductsController : APIBaseController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        [RedisCache]
        [Authorize]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetAllProduct([FromQuery]ProductQueryParam productQueryParam)
        {
            var products = await _productService.GetAllProductAsync(productQueryParam);
            return Ok(products);
        }
        [HttpGet("{id:int}")]

        public async Task<ActionResult<ProductDTO>> GetProduct(int id)
        {

            var result = await _productService.GetProductById(id);
            return HandleResult<ProductDTO>(result);
        }
        [HttpGet("brands")]
        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetBrands()
        {
            var Brands = await _productService.GetAllBrandsAsync();
            return Ok(Brands);
        }
        [HttpGet("types")]

        public async Task<ActionResult<IEnumerable<TypeDTO>>> GetTypes()
        {
            var Types = await _productService.GetAllTypesAsync();
            return Ok(Types);
        }

    }
}
