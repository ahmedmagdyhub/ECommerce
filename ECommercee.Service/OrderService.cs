using AutoMapper;
using ECommerce.Shared.CommonResult;
using ECommerce.Shared.OrderDTOs;
using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity.OrderModule;
using ECommercee.ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommercee.Domain.Entity.ProductModule;
using ECommercee.Domain.Entity.BasketModule;

namespace ECommercee.Service
{
    public class OrderService : IOrderService
    {
        private readonly IMapper _mapper;
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IMapper mapper,IBasketRepository basketRepository,IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<OrederToReturnDto>> CreateOrderAsync(OrederDto orederDto, string Email)
        {
            var orderaddress=   _mapper.Map<OrderAddress>(orederDto.Address);

            var Basket = await _basketRepository.GetBasketAsync(orederDto.basketId);

            if (Basket is null) 
                return Error.NotFound("Basket Not Found",$"Basket with Id {orederDto.basketId} Not Found");

            List<OrderItem> OrderItems = new List<OrderItem>();
            
            foreach(var item in Basket.Items)
            {
                var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.Id);
                if(product is null)
                    return Error.NotFound("Product Not Found", $"Product with Id {item.Id} Not Found");
                OrderItems.Add(CreateOrderItem(item, product));
            }
            var deliverymethod = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(orederDto.DeliverymethodId);
            if(deliverymethod is null)
                return Error.NotFound("Delivery Method Not Found", $"Delivery Method with Id {orederDto.DeliverymethodId} Not Found");

            var subtotal = OrderItems.Sum(x => x.Quantity * x.Price);
            var order = new Order()
            {
                DeliveryMethod = deliverymethod,
                Address = orderaddress,
                Items = OrderItems,
                SubTotal = subtotal,
                UserEmail=Email
                
            };
            await _unitOfWork.GetRepository<Order,Guid>().AddAsync(order);
            int result = await _unitOfWork.SaveChangeAsync();
            if (result == 0) return Error.Failure();
            return _mapper.Map<OrederToReturnDto>(order);


        }

        private static OrderItem CreateOrderItem(BasketItem item, Product product)
        {
            return new OrderItem()
            {
                Product = new ProductItemOrdered { ProductId = product.Id, ProductName = product.Name, PictureUrl = product.PictureUrl },
                Price = product.Price,
                Quantity = item.Quantity
            };
        }
    }
}
