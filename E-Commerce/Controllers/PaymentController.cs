using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ApiBaseController
    {
        //create or update PaymentIntent
        //post baseUrl/api/payments/basketId
        //basketId => BasketDto updated with paymentintentid and client secret
        //authorized


    }
}
