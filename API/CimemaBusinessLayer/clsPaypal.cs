using CinamaDataAccessLayer.Data;
using CinamaDataAccessLayer.Models;
using CinemaApi.Options;
using CinemaBusinessLayer.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaypalServerSdk.Standard;
using PaypalServerSdk.Standard.Authentication;
using PaypalServerSdk.Standard.Controllers;
using PaypalServerSdk.Standard.Exceptions;
using PaypalServerSdk.Standard.Http.Response;
using PaypalServerSdk.Standard.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;



namespace CinemaBusinessLayer
{

    //public class PaypalToken
    //{
    //    public string scope { get; set; }
    //    public string access_token { get; set; }
    //    public string token_type { get; set; }
    //    public string app_id { get; set; }
    //    public int expires_in { get; set; }
    //    public string nonce { get; set; }
    //}

    public class clsPaypal : IPaymentService
    {
        public clsPaypal(IOptions<PaypalOptions> paypalOptions)
        {
            this._paypalOptions = paypalOptions;
            client = new PaypalServerSdkClient.Builder()
    .ClientCredentialsAuth(
        new ClientCredentialsAuthModel.Builder(
            paypalOptions.Value.ClientID,
            paypalOptions.Value.ClientSecret
        )
        .Build())
    .Environment(PaypalServerSdk.Standard.Environment.Sandbox)
    .LoggingConfig(config => config
        .LogLevel(LogLevel.Information)
        .RequestConfig(reqConfig => reqConfig.Body(true))
        .ResponseConfig(respConfig => respConfig.Headers(true))
    )
    .Build();
        }
        private readonly IOptions<PaypalOptions> _paypalOptions;

        PaypalServerSdkClient client;

        public string PaymentGateway { get => "Paypal";  }

        private double CalculateTotalAmountWithFees(double Amount)
        {
            Amount = (Amount + ((Amount * .044) + .3));
            int i = (int)Amount;
            int f = (int)((Amount - i) * 100);
            return i + (f / 100.0);
        }

        async public Task<PaymentOrder> CreateOrder(FullMovieBookingDTO Booking , double Cost)
        {
            if (Booking == null) return null;


            
          

            var Amount = CalculateTotalAmountWithFees(Cost);

            CreateOrderInput createOrderInput = new CreateOrderInput()
            {

                Body = new OrderRequest
                {
                    Intent = CheckoutPaymentIntent.Capture,
                    PurchaseUnits = new List<PurchaseUnitRequest>
                    {
                        new PurchaseUnitRequest
                        {
                            ReferenceId = Booking.Booking.Id.ToString(),
                            Description = Booking.Movie.Description,
                            Amount= new AmountWithBreakdown
                            {
                                CurrencyCode = "USD",
                                MValue =Amount.ToString()

                            }
                        },

                    },
                    ApplicationContext = new OrderApplicationContext
                    {
                        ReturnUrl = _paypalOptions.Value.ReturnURL,
                        CancelUrl = _paypalOptions.Value.CancelURL
                    }
                    


                },

            };
            try
            {
                ApiResponse<Order> result = await client.OrdersController.CreateOrderAsync(createOrderInput);

                PaymentOrder order = new PaymentOrder
                {
                    ApprovalLink = result.Data.Links.Where(l => l.Rel == "approve").FirstOrDefault()?.Href,
                    ID = result.Data.Id,
                    Status = result.Data.Status.ToString(),
                    PaymentGateway = "Paypal"

                };
                return order;
            }
            catch (ErrorException e)
            {
                return null;
            }


        }

        async public Task<PaymentOrder> GetOrder(string ID)
        {
            GetOrderInput getOrderInput = new GetOrderInput
            {
                Id = ID
            };

            try
            {
                ApiResponse<Order> result = await client.OrdersController.GetOrderAsync(getOrderInput);
                PaymentOrder order = new PaymentOrder
                {
                    ApprovalLink = result.Data.Links.Where(l => l.Rel == "approve").FirstOrDefault()?.Href,
                    ID = result.Data.Id,
                    Status = result.Data.Status.ToString(),
                    PaymentGateway = "Paypal",
                    CaptureID = result.Data?.PurchaseUnits[0].Payments.Captures[0].Id,
                    Amount = Convert.ToDouble(result.Data?.PurchaseUnits[0].Payments.Captures[0].SellerReceivableBreakdown
                    .NetAmount.MValue)

                };
                return order;
            }
            catch (ErrorException ex)
            {
                return null;
            }
        }

        async public Task<PaymentOrder> CaptureOrder(string ID)

        {

            CaptureOrderInput input = new CaptureOrderInput
            {
                Id = ID,
            };

            ApiResponse<Order> result;
            try
            {
                result = await client.OrdersController.CaptureOrderAsync(input);
                PaymentOrder order = new PaymentOrder
                {
                    ApprovalLink = result.Data.Links.Where(l => l.Rel == "approve").FirstOrDefault()?.Href,
                    ID = result.Data.Id,
                    Status = result.Data.Status.ToString(),
                    PaymentGateway = "Paypal",
                    CaptureID = result.Data?.PurchaseUnits[0].Payments.Captures[0].Id,
                    Amount = Convert.ToDouble(result.Data?.PurchaseUnits[0].Payments.Captures[0].SellerReceivableBreakdown
                    .NetAmount.MValue)
                };
                return order;
            }
            catch (PaypalServerSdk.Standard.Exceptions.ErrorException ex)
            {
                return null;
            }




        }

        async public Task<bool> RefundOrder(string ID, double Amount)
        {

            

            RefundCapturedPaymentInput input = new RefundCapturedPaymentInput
            {
                CaptureId = ID,
                Body = new RefundRequest
                {
                    Amount = new Money
                    {
                        CurrencyCode = "USD",
                        MValue = Amount.ToString()
                    }
                }
            };

            try
            {
                var Result = await client.PaymentsController.RefundCapturedPaymentAsync
                    (input);
                if (Result.Data.Status == RefundStatus.Completed) return true;
                else return false;
            }
            catch (ErrorException ex) { return false; }
        }

    }
}

