using AutoMapper;
using ECommerce.Shared.BasketDTOs;
using ECommerce.Shared.CommonResult;
using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity.OrderModule;
using ECommercee.Domain.Entity.ProductModule;
using ECommercee.ServiceAbstraction;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Treasury;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product = ECommercee.Domain.Entity.ProductModule.Product;

namespace ECommercee.Service
{
    public class PaymentService : IPaymentService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public PaymentService(IBasketRepository basketRepository,IUnitOfWork unitOfWork,IConfiguration configuration,IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<Result<BasketDTO>> CreatePaymentIntentasync(string BasketId)
        {
            var Basket =await _basketRepository.GetBasketAsync(BasketId);
            if (Basket is null) return Error.NotFound();
            foreach (var item in Basket.Items)
            {
                var Product =await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.Id);
                if (Product is null) return Error.NotFound();
                item.Price=Product.Price;
            }
            var Subtotal = Basket.Items.Sum(i => i.Price * i.Quantity);
            if(!Basket.DeliveryMethodId.HasValue)return Error.NotFound();
            var delivery = await _unitOfWork.GetRepository<DeliveryMethod,int>().GetByIdAsync(Basket.DeliveryMethodId.Value);
            Basket.shippingCost = delivery!.Price;
            var amount = Subtotal + delivery.Price;

            StripeConfiguration.ApiKey = _configuration["StripeOption:SecretKey"];
            PaymentIntentService paymentIntentService = new PaymentIntentService();
            PaymentIntent paymentIntent;
            if (Basket.PaymentIntentid is null)
            {
                var option = new PaymentIntentCreateOptions()
                {
                    Amount = (long)amount * 100,
                    Currency = "usd",
                    PaymentMethodTypes = new List<string>() { "card" }
                };
                paymentIntent=await paymentIntentService.CreateAsync(option);

            }
            else
            {
                var options = new PaymentIntentUpdateOptions()
                {
                    Amount = (long)amount * 100
                };
                paymentIntent = await paymentIntentService.UpdateAsync(Basket.PaymentIntentid,options);
            }
            Basket.PaymentIntentid = paymentIntent.Id;
            Basket.CliantSecret = paymentIntent.ClientSecret;

            Basket =await _basketRepository.CreateOrUpdateBasketAsync(Basket);
            return _mapper.Map<BasketDTO>(Basket);
        }
    }
}
