using ECommerce.Shared.BasketDTOs;
using ECommerce.Shared.CommonResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.ServiceAbstraction
{
    public interface IPaymentService
    {
        Task<Result<BasketDTO>> CreatePaymentIntentasync(string BasketId);
    }
}
