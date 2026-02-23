using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared
{
    public class ProductQueryParam
    {
        public int? brandId { get; set; }
        public int? typeId { get; set; }

        public string? Search { get; set; }
        public ProductSortingOptions Sort {  get; set; }
        private int _Pageindex = 1;
        public int Pageindex
        {
            get { return _Pageindex; }
            set { _Pageindex = value <= 0 ? 1 : value; }    
        }
        private const int DefaultPageSize = 5;
        private const int MaxPageSize = 10;
        private int _PageSize = DefaultPageSize;
        public int PageSize
        {
            get { return _PageSize; }
            set
            {
                if (value <= 0)
                    _PageSize = DefaultPageSize;
                else if (value >= MaxPageSize)
                    _PageSize = MaxPageSize;
                else _PageSize = value;

            }
        
        
        }


    }
}
