using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Payments;
using SportsInBLL.Interfaces;
using SportsInBLL.Services;

namespace SportsInPL.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly PaymobIntegrationService _paymobIntegration;

        public PaymentsController(IPaymentService paymentService, PaymobIntegrationService paymobIntegration)
        {
            _paymentService = paymentService;
            _paymobIntegration = paymobIntegration;
        }

        private string GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpPost("initiate")]
        public async Task<IActionResult> InitiatePayment([FromBody] InitiatePaymentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var response = await _paymentService.InitiatePaymentAsync(dto, GetCurrentUserId());

            return response != null
                ? Ok(response)
                : BadRequest(AuthResponseDto.Failure("Failed to initiate the payment process, please try again later."));
        }

        [AllowAnonymous]
        [HttpGet("plans")]
        public async Task<IActionResult> GetPlans()
        {
            var plans = await _paymentService.GetAvailablePlansAsync();
            return Ok(plans);
        }

        [AllowAnonymous]
        [HttpPost("webhook")]
        public async Task<IActionResult> PaymentWebhook([FromQuery] string hmac, [FromBody] JObject payload)
        {
            var success = payload["obj"]?["success"]?.ToString().ToLower() == "true";
            string gatewayStatus = success ? "Success" : "Failed";


            var result = await _paymentService.ProcessPaymentWebhookAsync(Guid.Empty, gatewayStatus, hmac, payload);

            if (!result.IsSuccess)
            {

                return BadRequest(result);
            }


            return Ok(result);
        }


        //[Authorize(Roles = "Admin")] 
        [HttpPost("admin/manual-activate/{orderId}")]
        public async Task<IActionResult> ManualActivate(string orderId)
        {
            var result = await _paymentService.ManuallyActivatePaymentAsync(orderId);

            if (result.IsSuccess)
                return Ok(result);

            return BadRequest(result);
        }


        [Authorize]
        [HttpGet("my-subscription")]
        public async Task<IActionResult> GetMySubscription(string? userId = null)
        {
            userId ??= User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("The user's identity cannot be determined.");
            }

            var subscription = await _paymentService.GetUserCurrentSubscriptionAsync(userId);

            if (subscription == null)
            {
                return Ok(new
                {
                    Message = "The user is currently on the free plan.",
                    IsActive = false,
                    PlanName = "Free Plan",
                    Price = 0
                });
            }

            return Ok(subscription);
        }
    }
}