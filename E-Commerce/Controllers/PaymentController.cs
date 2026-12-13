using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ApiBaseController
    {
        private readonly IPaymentService _paymentService;

        //create or update PaymentIntent
        //post baseUrl/api/payments/basketId
        //basketId => BasketDto updated with paymentintentid and client secret
        //authorized
        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }
        [Authorize]
        [HttpPost("{basketId}")]
        public async Task<ActionResult<BasketDto>>CreateOrUpdatePaymentIntent(string basketId , CancellationToken ct)
        {
           return ToActionResult( await _paymentService.CreateOrUpdatePaymentIntentAsync(basketId, ct));
        }
    }
}
