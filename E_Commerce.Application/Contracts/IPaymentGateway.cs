using E_Commerce.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Contracts
{
    public interface IPaymentGateway
    {
        //create payment intent
        //amount , currency => paymentintentid + client secret
        Task<Result<PaymentIntentResult>> CreatePaymentIntentAsync(decimal amount, string currency, CancellationToken ct = default);

        //update payment intent
        //paymentintentid , amount => paymentinentid + client secret
        Task<Result<PaymentIntentResult>> UpdatePaymentIntentAsync(decimal amount,string paymentIntentId ,  CancellationToken ct = default);
    }
}
