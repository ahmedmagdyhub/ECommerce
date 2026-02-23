using AutoMapper;
using ECommerce.Shared.BasketDTOs;
using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity.BasketModule;
using ECommercee.Service.Exeptions;
using ECommercee.ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercee.Service
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepository,IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basketDTO)
        {
            var Customerbasket = _mapper.Map<BasketDTO, CustomerBasket>(basketDTO);
            var basketrepo = await _basketRepository.CreateOrUpdateBasketAsync(Customerbasket);
            return  _mapper.Map<CustomerBasket, BasketDTO>(basketrepo);
        }

        public async Task<bool> DeleteBasketAsync(string id) => await _basketRepository.DeleteBasketAsyn(id);
        

        public async Task<BasketDTO> GetBasketAsync(string id)
        {
            var basketrepo =await _basketRepository.GetBasketAsync(id);
            if (basketrepo is null)
                throw new BasketNotFoundExeptions(id);

            return _mapper.Map<CustomerBasket, BasketDTO>(basketrepo!);
        }
        
    }
}
