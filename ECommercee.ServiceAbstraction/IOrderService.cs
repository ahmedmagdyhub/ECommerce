using ECommerce.Shared.CommonResult;
using ECommerce.Shared.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.ServiceAbstraction
{
    public interface IOrderService
    {
        Task<Result<OrederToReturnDto>> CreateOrderAsync(OrederDto orederDto, string Email);
    }
}
