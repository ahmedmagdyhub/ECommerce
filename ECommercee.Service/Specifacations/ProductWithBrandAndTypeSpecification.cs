using ECommerce.Shared;
using ECommercee.Domain.Entity.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Service.Specifacations
{
    public class ProductWithBrandAndTypeSpecification : BaseSpecifacation<Product,int>
    {
        public ProductWithBrandAndTypeSpecification(int id) : base(p=>p.Id==id)
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);

        }
        public ProductWithBrandAndTypeSpecification(ProductQueryParam productQueryParam) : base
            (p=>(!productQueryParam.brandId.HasValue||p.BrandId== productQueryParam.brandId.Value)&&
            (!productQueryParam.typeId.HasValue||p.TypeId== productQueryParam.typeId.Value)&&
            (string.IsNullOrEmpty(productQueryParam.Search)||p.Name.ToLower().Contains(productQueryParam.Search.ToLower())))
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
            switch (productQueryParam.Sort)
            {
                case
                ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case
                ProductSortingOptions.NameDesc:
                    AddOrderByDecsending(p => p.Name);
                    break;
                case
                ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case
                ProductSortingOptions.PriceDesc:
                    AddOrderByDecsending(p => p.Price);
                    break;
                
                    default: AddOrderBy(p => p.Id);
                    break;
            }
            AddApllyingMagination(productQueryParam.PageSize, productQueryParam.Pageindex);
        }
    }
}
