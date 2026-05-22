using Microsoft.AspNetCore.Mvc;
using PizzaApp.API.Contracts;
using PizzaApp.Application.Interfaces;
using PizzaApp.Domain.Enums;
using Stripe;
using Stripe.Checkout;

[ApiController]
[Route("api/v1/[controller]")]
public class StripePaymentController(IConfiguration config, IOrderRepository orderRepository) : ControllerBase
{

    [HttpPost("create-checkout/{orderId}")]
    public async Task<IActionResult> CreateCheckout(int orderId)
    {
        StripeConfiguration.ApiKey = config["Stripe:SecretKey"];

        var order = await orderRepository.GetOrderByIdAsync(orderId);
        if (order is null)
        {
            return NotFound();
        }
        var total = order.OrderItems.Sum(item => item.UnitPrice * item.Quantity);
        var totalInCents = (long)Math.Round(total * 100m, MidpointRounding.AwayFromZero);

        var options = new SessionCreateOptions
        {
            PaymentMethodTypes = ["card"],
            Mode = "payment",

            SuccessUrl = "http://localhost:5255",
            CancelUrl = "https://localhost:5255",


            LineItems =
            [
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "eur",
                        UnitAmount = decimal.ToInt64(totalInCents),
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "Pizza Order"
                        }
                    },
                    Quantity = 1
                }
            ],

            Metadata = new Dictionary<string, string>
            {
                { "orderId", orderId.ToString() }
            }
        };

        var service = new SessionService();
        var session = service.Create(options);

        return Ok(new { url = session.Url });
    }

    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        try
        {
            var stripeEvent = EventUtility.ConstructEvent(
                json,
                Request.Headers["Stripe-Signature"],
                config["Stripe:WebhookSecret"]
            );
            if (stripeEvent.Type == "checkout.session.completed")
            {
                if (stripeEvent.Data.Object is not Session session)
                {
                    return BadRequest(ApiResponse<string>.Fail("Invalid session object."));
                }

                if (!session.Metadata.TryGetValue("orderId", out var orderIdValue))
                {
                    return BadRequest(ApiResponse<string>.Fail("orderId metadata missing."));
                }

                if (!int.TryParse(orderIdValue, out var orderId))
                {
                    return BadRequest(ApiResponse<string>.Fail("Invalid orderId metadata."));
                }

                var order = await orderRepository.GetOrderByIdAsync(orderId);

                if (order is null)
                {
                    return NotFound($"Order {orderId} not found.");
                }

                order.Status = OrderStatus.Paid;
                order.UpdatedOrderDateTime = DateTime.UtcNow;
                await orderRepository.UpdateOrderAsync(order);
            }
            return Ok();
        }
        catch (StripeException ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return StatusCode(ApiResponse<int>.Fail(ex.Message).Data);
        }
    }
}