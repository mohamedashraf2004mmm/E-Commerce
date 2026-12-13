using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPaymentGateway _paymentGateway;
        private readonly IMapper _mapper;
        private readonly PaymentGatewaySettings _paymentoptions;

        public PaymentService(IBasketRepository basketRepository
            , IUnitOfWork unitOfWork
            , IPaymentGateway paymentGateway,IOptions<PaymentGatewaySettings>options
            ,IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _paymentGateway = paymentGateway;
            _mapper = mapper;
            _paymentoptions = options.Value;
        }
        public async Task<Result<BasketDto>> CreateOrUpdatePaymentIntentAsync(string basketId, CancellationToken ct = default)
        {
            //1.get basket and validate
            var basket = await _basketRepository.GetBasketAsync(basketId , ct);
            if (basket == null)
                return Error.NotFound("Basket is not found", $"Basket with id {basketId} is not found");

            if (basket.BasketItems.Count == 0)
                return Error.Validation("Basket is empty");
            //2.get delivery method and its cost
            if (!basket.DeliveryMethodId.HasValue)
                return Error.Validation("Delivery Method Id is required");

            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(basket.DeliveryMethodId.Value , ct);
            if (deliveryMethod == null)
                return Error.NotFound("delivery method is not found");

            basket.ShippingPrice = deliveryMethod.Cost;

            //3.product prices
            var productIds = basket.BasketItems.Select(e => e.Id).ToHashSet();
            var products =( await _unitOfWork.GetRepository<Product, int>()
                .GetAllAsync(new ProductWithIdSpecifications(productIds))).ToDictionary(p => p.id);

            foreach(var item in basket.BasketItems)
            {
                if (!products.TryGetValue(item.Id, out var product))
                    return Error.NotFound("Product not found");
                item.Price = product.Price;
            }
            //4.total amount
            var subtotal = basket.BasketItems.Sum(i => i.Price * i.Quantity);
            var amount = (long)(subtotal + deliveryMethod.Cost) * 100m;
            //5.1 paymentintentid empty => create - put paymmentintentid + client sectret in basket

            if (string.IsNullOrEmpty(basket.PaymnetIntentId))
            {
              var result = await _paymentGateway.CreatePaymentIntentAsync(amount, _paymentoptions.DefaultCurrency, ct);
                basket.PaymnetIntentId = result.data.PaymentIntentId;
                basket.ClientSecret = result.data.ClientSecret;
            }
            //5.2 paymentintentid not empty => update paymmentintentid
            else
            {
               var result = await _paymentGateway.UpdatePaymentIntentAsync(amount, basket.PaymnetIntentId, ct);
            }

            await _basketRepository.CreateOrUpdateBasketAsync(basket);

            return _mapper.Map<BasketDto>(basket);
         }

        public async Task PaymentFailed(string paymentIntentId)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>()
                .GetByIdAsync(new PaymentIntentSpec(paymentIntentId));
            if (order == null)
                return;
            order.Status = OrderStatus.PaymentFailed;
           await _unitOfWork.SaveChangesAsync();
        }

        public async Task PaymentSucceeded(string paymentIntentId)
        {
            var order = await _unitOfWork.GetRepository<Order, Guid>()
                 .GetByIdAsync(new PaymentIntentSpec(paymentIntentId));
            if (order == null)
                return;
            order.Status = OrderStatus.PaymentReceived;
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
