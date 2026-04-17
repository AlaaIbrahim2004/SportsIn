using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using SportsInBLL.DTOs;
using SportsInBLL.DTOs.Payments;
using SportsInBLL.Interfaces;
using SportsInBLL.Settings;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Advertisements;
using SportsInDAL.Data.Entities.Courses;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Enums.Payments;
using SportsInDAL.Data.Entities.Payments;
using SportsInDAL.Data.Entities.VideoAnalysis;
using SportsInDAL.Repositories;

namespace SportsInBLL.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICourseService _courseService;
        private readonly PaymobIntegrationService _paymobService;
        private readonly PaymobSettings _paymobSettings;

        public PaymentService(IUnitOfWork unitOfWork, ICourseService courseService,
            PaymobIntegrationService paymobService, IOptions<PaymobSettings> options)
        {
            _unitOfWork = unitOfWork;
            _courseService = courseService;
            _paymobService = paymobService;
            _paymobSettings = options.Value;
        }

        public async Task<PaymentResponseDto?> InitiatePaymentAsync(InitiatePaymentDto dto, string userId)
        {
            decimal? amount = null;


            if (dto.TargetType == TransactionTarget.Course)
            {
                amount = await _unitOfWork.GetRepository<Course>().GetQueryable()
                    .Where(c => c.Id == dto.TargetId)
                    .Select(c => (decimal?)c.Price)
                    .FirstOrDefaultAsync();
            }
            else if (dto.TargetType == TransactionTarget.Subscription)
            {
                amount = await _unitOfWork.GetRepository<SubscriptionPlan>().GetQueryable()
                    .Where(p => p.Id == dto.TargetId)
                    .Select(p => (decimal?)p.Price)
                    .FirstOrDefaultAsync();
            }

            if (dto.TargetType == TransactionTarget.Ad)
            {
                amount = await _unitOfWork.GetRepository<Advertisement>().GetQueryable()
                    .Where(p => p.Id == dto.TargetId)
                    .Select(p => (decimal?)p.Price)
                    .FirstOrDefaultAsync();
            }
            else if (dto.TargetType == TransactionTarget.VideoAnalysis)
            {
                bool exists = await _unitOfWork.GetRepository<DrillAnalysis>().GetQueryable().AnyAsync(a => a.Id == dto.TargetId && !a.IsDeleted) ||
                               await _unitOfWork.GetRepository<PlayerDrillAnalysis>().GetQueryable().AnyAsync(a => a.Id == dto.TargetId && !a.IsDeleted) ||
                               await _unitOfWork.GetRepository<DribblingDrillAnalysis>().GetQueryable().AnyAsync(a => a.Id == dto.TargetId && !a.IsDeleted) ||
                               await _unitOfWork.GetRepository<MatchAnalysis>().GetQueryable().AnyAsync(a => a.Id == dto.TargetId && !a.IsDeleted);

                if (!exists)
                {
                    return null;
                }

                amount = 100;
            }

            if (amount == null || amount.Value < 0)
            {
                return null;
            }

            if (amount.Value == 0)
            {
                var trans = new Transaction
                {
                    AppUserId = userId,
                    Amount = 0,
                    PaymentMethod = dto.Method,
                    TargetType = dto.TargetType,
                    TargetId = dto.TargetId.ToString(),
                    GatewayTransactionId = "FREE_PLAN_" + Guid.NewGuid().ToString().Substring(0, 8),
                    Status = TransactionStatus.Completed
                };
                await _unitOfWork.GetRepository<Transaction>().AddAsync(trans);

                AuthResponseDto result = AuthResponseDto.Success("");

                switch (dto.TargetType)
                {
                    case TransactionTarget.Course: // Course = 1
                        result = await _courseService.EnrollInCourseAsync(dto.TargetId, userId);
                        break;

                    case TransactionTarget.Subscription:
                        result = await ActivateSubscriptionAsync(userId, dto.TargetId);
                        break;

                    case TransactionTarget.Ad:
                        result = await ActivateAdServiceAsync(userId, dto.TargetId);
                        break;

                    case TransactionTarget.VideoAnalysis:
                        result = await ActivateVideoAnalysisAsync(userId, dto.TargetId);
                        break;
                }

                if (!result.IsSuccess) return null;

                await LogPaymentActivityAsync(trans, "Free Service Activated Directly");
                await _unitOfWork.CompleteAsync();

                return new PaymentResponseDto
                {
                    Status = "Success",
                    TransactionId = trans.GatewayTransactionId
                };
            }

            var token = await _paymobService.GetAuthTokenAsync();
            if (token == null) return null;

            var orderId = await _paymobService.CreateOrderAsync(token, amount.Value);
            if (orderId == null) return null;

            string integrationId = dto.Method switch
            {
                PaymentMethod.CreditCard => _paymobSettings.CardIntegrationId,
                PaymentMethod.Fawry => _paymobSettings.FawryIntegrationId,
                PaymentMethod.MobileWallet => _paymobSettings.WalletIntegrationId,
                _ => ""
            };


            if (string.IsNullOrEmpty(integrationId))
            {
                return null;
            }

            var user = await _unitOfWork.GetRepository<AppUser>().GetByIdAsync(userId);

            if (user == null) return null;

            string userEmail = !string.IsNullOrWhiteSpace(user.Email)
                   ? user.Email  //UserName
                   : "customer@sportsin.com";

            string fName = !string.IsNullOrWhiteSpace(user.Name?.FirstName)
                           ? user.Name.FirstName
                           : "SportsIn";

            string lName = !string.IsNullOrWhiteSpace(user.Name?.SecondName)
                           ? user.Name.SecondName
                           : "User";

            var paymentKey = await _paymobService.GetPaymentKeyAsync(token, orderId.Value, amount.Value, integrationId,
                userEmail, fName, lName);

            if (string.IsNullOrEmpty(paymentKey)) return null;

            var transaction = new Transaction
            {
                AppUserId = userId,
                Amount = amount.Value,
                PaymentMethod = dto.Method,
                TargetType = dto.TargetType,
                TargetId = dto.TargetId.ToString(),
                GatewayTransactionId = orderId.ToString(),
                Status = TransactionStatus.Pending
            };
            await _unitOfWork.GetRepository<Transaction>().AddAsync(transaction);
            await _unitOfWork.CompleteAsync();

            var response = new PaymentResponseDto { TransactionId = orderId.ToString() };


            switch (dto.Method)
            {
                case PaymentMethod.CreditCard:
                    response.PaymentUrl = $"https://accept.paymob.com/api/acceptance/iframes/{_paymobSettings.IframeId}?payment_token={paymentKey}";
                    break;

                case PaymentMethod.Fawry:
                    var fawryCode = await _paymobService.GetFawryCodeAsync(paymentKey!);
                    if (fawryCode == null) return null;

                    response.ReferenceCode = fawryCode;
                    response.Status = "Awaiting Fawry Payment";
                    break;

                case PaymentMethod.MobileWallet:
                    if (string.IsNullOrEmpty(dto.MobileNumber))
                        return null;

                    var walletUrl = await _paymobService.GetWalletPaymentUrlAsync(paymentKey!, dto.MobileNumber);
                    if (walletUrl == null) return null;

                    response.PaymentUrl = walletUrl;
                    break;
            }

            return response;
        }


        public async Task<AuthResponseDto> ProcessPaymentWebhookAsync(Guid transactionId, string gatewayStatus, string hmacHeader, JObject fullPayload)
        {
            if (!_paymobService.VerifyPaymobHmac(hmacHeader, fullPayload))
            {
                return AuthResponseDto.Failure("Security Warning: HMAC mismatch!");
            }

            if (gatewayStatus != "Success")
                return AuthResponseDto.Failure("Payment was not successful on the gateway.");

            var orderId = fullPayload["obj"]?["order"]?["id"]?.ToString();
            var gatewayTransactionId = fullPayload["obj"]?["id"]?.ToString();

            var transactionRepo = _unitOfWork.GetRepository<Transaction>();
            var transaction = await transactionRepo.GetQueryable()
                .FirstOrDefaultAsync(t => t.GatewayTransactionId == orderId);

            if (transaction == null)
                return AuthResponseDto.Failure("The Transaction is not found in local database.");

            if (transaction.Status == TransactionStatus.Completed)
                return AuthResponseDto.Success("Payment already processed.");

            AuthResponseDto activationResult = AuthResponseDto.Success("");

            switch (transaction.TargetType)
            {
                case TransactionTarget.Course: // Course = 1
                    activationResult = await _courseService.EnrollInCourseAsync(Guid.Parse(transaction.TargetId), transaction.AppUserId);
                    break;

                case TransactionTarget.Subscription:
                    activationResult = await ActivateSubscriptionAsync(transaction.AppUserId, Guid.Parse(transaction.TargetId));
                    break;

                case TransactionTarget.Ad:
                    activationResult = await ActivateAdServiceAsync(transaction.AppUserId, Guid.Parse(transaction.TargetId));
                    break;

                case TransactionTarget.VideoAnalysis:
                    activationResult = await ActivateVideoAnalysisAsync(transaction.AppUserId, Guid.Parse(transaction.TargetId));
                    break;
            }

            if (!activationResult.IsSuccess)
            {
                return AuthResponseDto.Failure($"Payment received but service activation failed: {activationResult.Message}");
            }

            transaction.Status = TransactionStatus.Completed;
            transaction.GatewayTransactionId = gatewayTransactionId;
            transactionRepo.Update(transaction);

            await LogPaymentActivityAsync(transaction, "Payment Success via Gateway");

            await _unitOfWork.CompleteAsync();
            return AuthResponseDto.Success("Payment verified and service activated successfully!");
        }


        private async Task<AuthResponseDto> ActivateSubscriptionAsync(string userId, Guid planId)
        {
            var planData = await _unitOfWork.GetRepository<SubscriptionPlan>().GetQueryable()
                .Where(p => p.Id == planId)
                .Select(p => new { p.DurationDays, p.Name })
                .FirstOrDefaultAsync();

            if (planData == null)
            {
                return AuthResponseDto.Failure("Subscription Plan does not exist.");
            }

            //oldActiveSubscriptions
            await _unitOfWork.GetRepository<UserSubscription>().GetQueryable()
                .Where(s => s.AppUserId == userId && s.IsActive)
                .ExecuteUpdateAsync(s => s.SetProperty(sub => sub.IsActive, false));

            var userSub = new UserSubscription
            {
                AppUserId = userId,
                SubscriptionPlanId = planId,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(planData.DurationDays),
                IsActive = true,
                AdsUsedThisMonth = 0
            };
            await _unitOfWork.GetRepository<UserSubscription>().AddAsync(userSub);

            return AuthResponseDto.Success($"Plan '{planData.Name}' plan activated successfully for {planData.DurationDays} days.");
        }

        public async Task<IEnumerable<SubscriptionPlanResponseDto>> GetAvailablePlansAsync()
        {
            return await _unitOfWork.GetRepository<SubscriptionPlan>().GetQueryable()
                .Select(p => new SubscriptionPlanResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Description = p.Description,
                    MonthlyAdLimit = p.MonthlyAdLimit,
                    MonthlyVideoAnalysisLimit = p.MonthlyVideoAnalysisLimit,
                    HasDetailedReports = p.HasDetailedReports,
                    DurationDays = p.DurationDays
                }).ToListAsync();
        }


        public async Task<AuthResponseDto> ManuallyActivatePaymentAsync(string orderId)
        {
            var transactionRepo = _unitOfWork.GetRepository<Transaction>();
            var transaction = await transactionRepo.GetQueryable()
                .FirstOrDefaultAsync(t => t.GatewayTransactionId == orderId);

            if (transaction == null)
                return AuthResponseDto.Failure("The Transaction is not found in table");

            if (transaction.Status == TransactionStatus.Completed)
                return AuthResponseDto.Success("The Transaction is already activated");

            AuthResponseDto activationResult = AuthResponseDto.Success("");

            switch (transaction.TargetType)
            {
                case TransactionTarget.Course: // Course = 1
                    activationResult = await _courseService.EnrollInCourseAsync(Guid.Parse(transaction.TargetId), transaction.AppUserId);
                    break;

                case TransactionTarget.Subscription:
                    activationResult = await ActivateSubscriptionAsync(transaction.AppUserId, Guid.Parse(transaction.TargetId));
                    break;

                case TransactionTarget.Ad:
                    activationResult = await ActivateAdServiceAsync(transaction.AppUserId, Guid.Parse(transaction.TargetId));
                    break;

                case TransactionTarget.VideoAnalysis:
                    activationResult = await ActivateVideoAnalysisAsync(transaction.AppUserId, Guid.Parse(transaction.TargetId));
                    break;
            }

            if (!activationResult.IsSuccess)
            {
                return AuthResponseDto.Failure($"Failed to activate service: {activationResult.Message}");
            }

            transaction.Status = TransactionStatus.Completed;

            transactionRepo.Update(transaction);

            await LogPaymentActivityAsync(transaction, "Manual Activation by Admin");

            await _unitOfWork.CompleteAsync();
            return AuthResponseDto.Success("The Transaction has been successfully activated manually!");
        }

        private async Task<AuthResponseDto> ActivateAdServiceAsync(string userId, Guid adId)
        {
            var adRepo = _unitOfWork.GetRepository<Advertisement>();
            var ad = await adRepo.GetByIdAsync(adId);

            if (ad == null) return AuthResponseDto.Failure("Advertisement not found.");

            ad.IsPaid = true;
            ad.IsActive = true;
            ad.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
            {
                ActionType = ActivityAction.Activate,
                EntityType = ActivityEntity.Advertisement,
                EntityId = adId.ToString(),
                AppUserId = userId,
                AdditionalInfo = "Ad activated after successful individual payment."
            });

            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? AuthResponseDto.Success("Ad activated successfully.")
                : AuthResponseDto.Failure("Failed to save activation changes.");
        }

        private async Task<AuthResponseDto> ActivateVideoAnalysisAsync(string userId, Guid analysisId)
        {
            var drillRepo = _unitOfWork.GetRepository<DrillAnalysis>();
            var playerRepo = _unitOfWork.GetRepository<PlayerDrillAnalysis>();
            var dribbleRepo = _unitOfWork.GetRepository<DribblingDrillAnalysis>();
            var matchRepo = _unitOfWork.GetRepository<MatchAnalysis>();

            var drill = await drillRepo.GetQueryable().FirstOrDefaultAsync(a => a.Id == analysisId && !a.IsDeleted);
            if (drill != null) { drill.IsPaid = true; drillRepo.Update(drill); return await LogAndComplete(drill.Id, "Goalkeeper"); }

            var player = await playerRepo.GetQueryable().FirstOrDefaultAsync(a => a.Id == analysisId && !a.IsDeleted);
            if (player != null) { player.IsPaid = true; playerRepo.Update(player); return await LogAndComplete(player.Id, "Passing"); }

            var dribble = await dribbleRepo.GetQueryable().FirstOrDefaultAsync(a => a.Id == analysisId && !a.IsDeleted);
            if (dribble != null) { dribble.IsPaid = true; dribbleRepo.Update(dribble); return await LogAndComplete(dribble.Id, "Dribbling"); }

            var match = await matchRepo.GetQueryable().FirstOrDefaultAsync(a => a.Id == analysisId && !a.IsDeleted);
            if (match != null) { match.IsPaid = true; matchRepo.Update(match); return await LogAndComplete(match.Id, "Match"); }

            return AuthResponseDto.Failure("Analysis record not found or was deleted.");

            async Task<AuthResponseDto> LogAndComplete(Guid id, string type)
            {
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(new ActivityLog
                {
                    ActionType = ActivityAction.Payment,
                    EntityType = ActivityEntity.VideoAnalysis,
                    EntityId = id.ToString(),
                    AppUserId = userId,
                    AdditionalInfo = $"Paid Activation for {type} analysis"
                });
                await _unitOfWork.CompleteAsync();
                return AuthResponseDto.Success($"{type} analysis activated.");
            }
        }

        public async Task<UserCurrentSubscriptionDetailsDto?> GetUserCurrentSubscriptionAsync(string userId)
        {
            var now = DateTime.UtcNow;

            var subscription = await _unitOfWork.GetRepository<UserSubscription>().GetQueryable()
                .Where(s => s.AppUserId == userId && s.IsActive && s.EndDate > now)
                .OrderByDescending(s => s.StartDate)
                .Select(s => new UserCurrentSubscriptionDetailsDto
                {
                    PlanName = s.SubscriptionPlan.Name,
                    EndDate = s.EndDate,
                    IsActive = s.IsActive,
                    PlanId = s.SubscriptionPlan.Id,
                    Price = s.SubscriptionPlan.Price,
                    MonthlyAdLimit = s.SubscriptionPlan.MonthlyAdLimit,
                    MonthlyVideoAnalysisLimit = s.SubscriptionPlan.MonthlyVideoAnalysisLimit,
                    HasDetailedReports = s.SubscriptionPlan.HasDetailedReports,
                    DurationDays = s.SubscriptionPlan.DurationDays
                })
                .FirstOrDefaultAsync();

            if (subscription == null)
            {
                var freePlan = await _unitOfWork.GetRepository<SubscriptionPlan>().GetQueryable()
                    .FirstOrDefaultAsync(p => p.Price == 0);

                if (freePlan != null)
                {
                    await ActivateSubscriptionAsync(userId, freePlan.Id);
                    await _unitOfWork.CompleteAsync();

                    return new UserCurrentSubscriptionDetailsDto
                    {
                        PlanName = freePlan.Name,
                        EndDate = DateTime.UtcNow.AddDays(freePlan.DurationDays),
                        IsActive = true,
                        PlanId = freePlan.Id,
                        Price = 0,
                        MonthlyAdLimit = freePlan.MonthlyAdLimit,
                        MonthlyVideoAnalysisLimit = freePlan.MonthlyVideoAnalysisLimit,
                        HasDetailedReports = freePlan.HasDetailedReports,
                        DurationDays = freePlan.DurationDays
                    };
                }
            }

            return subscription;
        }


        private async Task LogPaymentActivityAsync(Transaction transaction, string actionDetail)
        {
            var entityType = transaction.TargetType switch
            {
                TransactionTarget.Course => ActivityEntity.Course,
                TransactionTarget.Subscription => ActivityEntity.Subscription,
                TransactionTarget.Ad => ActivityEntity.Advertisement,
                TransactionTarget.VideoAnalysis => ActivityEntity.VideoAnalysis,
                _ => ActivityEntity.Post
            };

            var log = new ActivityLog
            {
                AppUserId = transaction.AppUserId,
                ActionType = ActivityAction.Payment,
                EntityType = entityType,
                EntityId = transaction.TargetId,
                Timestamp = DateTime.UtcNow,
                AdditionalInfo = $"{actionDetail}: {transaction.Amount} EGP"
            };

            await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);
        }


    }
}