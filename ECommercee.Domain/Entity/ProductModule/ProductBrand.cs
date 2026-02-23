using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ECommercee.Domain.Entity.ProductModule
{
    public class ProductBrand: BaseEntity<int>
    {
        [JsonPropertyName("Name")]
        public string Name { get; set; } = default!;

    }
}
