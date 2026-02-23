using ECommerce.Shared.OrderDTOs;
using ECommercee.ServiceAbstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Controllers
{
    public class OrderController : APIBaseController
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<OrederToReturnDto>> CreareOrder(OrederDto orderdto)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var order =await _orderService.CreateOrderAsync(orderdto, Email!);
            return HandleResult(order);
        }
    }
}
