using AutoMapper;
using ECommerce.Shared;
using ECommerce.Shared.CommonResult;
using ECommerce.Shared.ProductDTOs;
using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity.ProductModule;
using ECommercee.Service.Exeptions;
using ECommercee.Service.Specifacations;
using ECommercee.ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Service
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<BrandDTO>> GetAllBrandsAsync()
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<BrandDTO>>(brands);
        }

        public async Task<IEnumerable<ProductDTO>> GetAllProductAsync(ProductQueryParam productQueryParam)
        {
            var spec = new ProductWithBrandAndTypeSpecification(productQueryParam);
            var products =await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec);
            return _mapper.Map<IEnumerable<ProductDTO>>(products);
        }

        public async Task<IEnumerable<TypeDTO>> GetAllTypesAsync()
        {
            var types =await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<TypeDTO>>(types);
        }

        public async Task<Result<ProductDTO>> GetProductById(int id)
        {
            var spec = new ProductWithBrandAndTypeSpecification(id);
            var product= await _unitOfWork.GetRepository<Product,int>().GetByIdAsync(spec);
            if (product is null)
                Error.NotFound("Product Not Found", $"Product with {id} Not Found");
            return _mapper.Map<ProductDTO>(product); 
        }
    }
}
