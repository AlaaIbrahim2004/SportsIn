using Microsoft.EntityFrameworkCore;
using SportsInBLL.DTOs.OpportunityDtos;
using SportsInBLL.DTOs.Shared;
using SportsInBLL.Interfaces;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Enums;
using SportsInDAL.Data.Entities.Enums.Notifications;
using SportsInDAL.Data.Entities.Opportunities;
using SportsInDAL.Data.Entities.Profile;
using SportsInDAL.Repositories;

namespace SportsInBLL.Services
{
    /// <summary>
    /// Service for managing sports opportunities with high-performance search and pagination.
    /// </summary>
    public class OpportunityService : IOpportunityService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly INotificationService _notificationService;
        private readonly IRecommendationService _recommendationService;
        public OpportunityService(IUnitOfWork unitOfWork,
             ICloudinaryService cloudinaryService,
             INotificationService notificationService,
             IRecommendationService recommendationService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
            _notificationService = notificationService;
            _recommendationService = recommendationService;
        }

        /// <summary>
        /// Gets a paginated list of opportunities for the main feed.
        /// Returning OpportunityReadDto (Lightweight version).
        /// </summary>
        ///  

        //public async Task<PagedResultDto<OpportunityReadDto>> GetAllOpportunitiesAsync(string? searchTerm, int? sportTypeId, int pageNumber, int pageSize, string userId)
        //{
        //    try
        //    {
        //        var query = _unitOfWork.GetRepository<Opportunity>().GetQueryable()
        //            .AsNoTracking()
        //            //.Include(o => o.Publisher)
        //            .Where(o => o.IsActive && o.EndDate > DateTime.UtcNow);

        //        // Search by Title
        //        if (!string.IsNullOrWhiteSpace(searchTerm))
        //        {
        //            searchTerm = searchTerm.Trim().ToLower();
        //            query = query.Where(o => o.Title.ToLower().Contains(searchTerm));
        //        }

        //        // Filter by Sport if provided
        //        if (sportTypeId.HasValue && sportTypeId > 0)
        //        {
        //            query = query.Where(o => o.SportTypeId == sportTypeId);
        //        }

        //        var totalCount = await query.CountAsync();

        //        var items = await query
        //            .OrderByDescending(o => o.CreatedAt)
        //            .Skip((pageNumber - 1) * pageSize)
        //            .Take(pageSize)
        //            .Select(o => new OpportunityReadDto
        //            {
        //                Id = o.Id,
        //                Title = o.Title,
        //                MediaUrl = o.MediaUrl,
        //                PublisherName = o.Publisher.Name.FirstName + " " + o.Publisher.Name.SecondName,
        //                CreatedAt = o.CreatedAt,
        //                // Flag to help mobile UI decide which buttons to show
        //                IsOwner = userId != null && o.PublisherId == userId
        //            })
        //            .ToListAsync();

        //        return new PagedResultDto<OpportunityReadDto>
        //        {
        //            Items = items,
        //            TotalCount = totalCount,
        //            PageNumber = pageNumber,
        //            PageSize = pageSize
        //        };
        //    }
        //    catch (Exception)
        //    {
        //        return new PagedResultDto<OpportunityReadDto> { PageNumber = pageNumber, PageSize = pageSize };
        //    }
        //}


        public async Task<PagedResultDto<OpportunityReadDto>> GetAllOpportunitiesAsync(string? searchTerm, int? sportTypeId, int pageNumber, int pageSize, string userId)
        {
            try
            {
                // 1. التشييك الأول: هل اليوزر بيتصفح عادي ولا بيبحث؟
                bool isBrowsingFeed = string.IsNullOrWhiteSpace(searchTerm) && (!sportTypeId.HasValue || sportTypeId <= 0);

                List<string> gorseIds = new List<string>();
                int offset = (pageNumber - 1) * pageSize;

                // 2. لو بيتصفح عادي، نحاول نجيب من جورس
                if (isBrowsingFeed)
                {
                    if (!string.IsNullOrEmpty(userId))
                    {
                        // ترشيحات مخصصة
                        gorseIds = await _recommendationService.GetRecommendationsAsync(userId, "opp", pageSize, offset);
                    }

                    // 💡 التعديل هنا: لو مفيش UserId (زائر) أو جورس مرجعش ترشيحات مخصصة (يوزر جديد)
                    if (gorseIds == null || !gorseIds.Any())
                    {
                        gorseIds = await _recommendationService.GetPopularAsync("opp", pageSize, offset);
                    }
                }
                var query = _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                .AsNoTracking()
                //.Include(o => o.Publisher)
                .Where(o => o.IsActive && o.EndDate > DateTime.UtcNow);

                // Search by Title
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.Trim().ToLower();
                    query = query.Where(o => o.Title.ToLower().Contains(searchTerm));
                }

                // Filter by Sport if provided
                if (sportTypeId.HasValue && sportTypeId > 0)
                {
                    query = query.Where(o => o.SportTypeId == sportTypeId);
                }

                var totalCount = await query.CountAsync();
                List<OpportunityReadDto> items;
                if (gorseIds != null && gorseIds.Any())
                {
                    var recommendedGuids = gorseIds
                    .Select(id => id.Replace("opp_", ""))
                    .Where(id => Guid.TryParse(id, out _))
                    .Select(Guid.Parse)
                    .ToList();

                    var dbItems = await query
                        .Where(o => recommendedGuids.Contains(o.Id))
                        .Select(o => new OpportunityReadDto
                        {
                            Id = o.Id,
                            Title = o.Title,
                            MediaUrl = o.MediaUrl,
                            PublisherName = o.Publisher.Name.FirstName + " " + o.Publisher.Name.SecondName,
                            CreatedAt = o.CreatedAt,
                            IsOwner = userId != null && o.PublisherId == userId
                        })
                        .ToListAsync();

                    items = dbItems.OrderBy(o => recommendedGuids.IndexOf(o.Id)).ToList();
                }
                else
                {

                    items = await query
                     .OrderByDescending(o => o.CreatedAt)
                     .Skip((pageNumber - 1) * pageSize)
                     .Take(pageSize)
                     .Select(o => new OpportunityReadDto
                     {
                         Id = o.Id,
                         Title = o.Title,
                         MediaUrl = o.MediaUrl,
                         PublisherName = o.Publisher.Name.FirstName + " " + o.Publisher.Name.SecondName,
                         CreatedAt = o.CreatedAt,
                         // Flag to help mobile UI decide which buttons to show
                         IsOwner = userId != null && o.PublisherId == userId
                     })
                     .ToListAsync();
                }

                return new PagedResultDto<OpportunityReadDto>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception)
            {
                return new PagedResultDto<OpportunityReadDto>
                {
                    PageNumber = pageNumber,
                    Items = new List<OpportunityReadDto>(),
                    PageSize = pageSize
                };
            }
        }

        public async Task<bool> ToggleOpportunityActiveStatusAsync(Guid opportunityId, string currentUserId)
        {
            try
            {
                var opportunity = await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .FirstOrDefaultAsync(o => o.Id == opportunityId);

                if (opportunity == null || opportunity.PublisherId != currentUserId)
                    return false;
                opportunity.IsActive = !opportunity.IsActive;

                // Validation: Cannot activate an already expired opportunity
                if (!opportunity.IsActive && opportunity.EndDate < DateTime.UtcNow) return false;

                _unitOfWork.GetRepository<Opportunity>().Update(opportunity);

                bool isSaved = await _unitOfWork.CompleteAsync() > 0;

                if (isSaved)
                {
                    var labels = opportunity.GorseLabels?.Split(',').ToList() ?? new List<string>();

                    await _recommendationService.SyncItemAsync(
                        itemId: opportunity.Id.ToString(),
                        categories: new List<string> { "opp" },
                        labels: labels,
                        isHidden: !opportunity.IsActive
                    );
                }

                return isSaved;
            }
            catch { return false; }
        }



        public async Task<OpportunityDetailsFormDto?> GetOpportunityForEditAsync(Guid id, string userId)
        {
            try
            {
                bool isAlreadyApplied = await _unitOfWork.GetRepository<OpportunityApplication>().GetQueryable()
                    .AnyAsync(a => a.OpportunityId == id && a.ApplicantId == userId);
                // We project directly to the DTO. EF handles the Join for SportType automatically.
                var OpportunityDetailsFormDto = await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .AsNoTracking()
                    .Where(o => o.Id == id)
                    .Select(o => new OpportunityDetailsFormDto
                    {
                        Title = o.Title,
                        Description = o.Description,
                        AdditionalNotes = o.AdditionalNotes,
                        EndDate = o.EndDate,
                        SportTypeId = o.SportTypeId,
                        uploadedMediaUrl = o.MediaUrl,
                        // 🌟 AI INTEGRATION: Map DB Entity to DTO 🌟
                        MatchCriteria = o.MatchCriteria == null ? new OpportunityMatchCriteriaDto() : new OpportunityMatchCriteriaDto
                        {
                            TargetUserType = o.MatchCriteria.TargetUserType,
                            TargetGender = o.MatchCriteria.TargetGender,
                            MinAge = o.MatchCriteria.MinAge,
                            MaxAge = o.MatchCriteria.MaxAge,
                            TargetLocation = o.MatchCriteria.TargetLocation,
                            TargetPosition = o.MatchCriteria.TargetPosition,
                            MinHeight = o.MatchCriteria.MinHeight,
                            MaxHeight = o.MatchCriteria.MaxHeight,
                            MinWeight = o.MatchCriteria.MinWeight,
                            MaxWeight = o.MatchCriteria.MaxWeight,
                            PreferredClubExperience = o.MatchCriteria.PreferredClubExperience,
                            TargetSpecialization = o.MatchCriteria.TargetSpecialization,
                            MinExperienceYears = o.MatchCriteria.MinExperienceYears,
                            RequiredCertifications = o.MatchCriteria.RequiredCertifications
                        }
                    }).FirstOrDefaultAsync();
                OpportunityDetailsFormDto!.isAlreadyApplied = isAlreadyApplied;
                return OpportunityDetailsFormDto;

            }
            catch
            {
                return null;
            }
        }


        #region Application & Management Methods (The logic you missed)

        public async Task<bool> ApplyForOpportunityAsync(Guid opportunityId, string userId)
        {
            try
            {
                var opportunity = await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.Id == opportunityId);

                if (opportunity == null) return false;
                if (!opportunity.IsActive || opportunity.EndDate < DateTime.UtcNow) return false;
                if (opportunity.PublisherId == userId) return false;

                var alreadyApplied = await _unitOfWork.GetRepository<OpportunityApplication>().GetQueryable()
                    .AnyAsync(a => a.OpportunityId == opportunityId && a.ApplicantId == userId);

                if (alreadyApplied) return false;

                var application = new OpportunityApplication
                {
                    OpportunityId = opportunityId,
                    ApplicantId = userId,
                    Status = "Pending",
                    AppliedDate = DateTime.UtcNow
                };

                // تسجيل إن اليوزر ده عمل Apply، عشان جورس يرشحله فرص شبهها!
                var log = new ActivityLog
                {
                    AppUserId = userId,
                    ActionType = ActivityAction.Apply, // تأكدي إن Apply موجودة في الـ Enum
                    EntityType = ActivityEntity.Opportunity,
                    EntityId = opportunityId.ToString(),
                    Timestamp = DateTime.UtcNow
                };

                await _unitOfWork.GetRepository<OpportunityApplication>().AddAsync(application);
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

                bool isSaved = await _unitOfWork.CompleteAsync() > 0;

                if (isSaved)
                {
                    await _recommendationService.SendFeedbackAsync(
                        feedbackType: "Apply",
                        userId: userId,
                        itemId: opportunityId.ToString(),
                        entityType: ActivityEntity.Opportunity,
                        actionType: ActivityAction.Apply
                    );
                }

                // CompleteAsync will hit the database
                // var saved = await _unitOfWork.CompleteAsync() > 0;
                if (isSaved)
                {
                    await _notificationService.SendNotificationAsync(
                        receiverIds: new List<string> { opportunity.PublisherId }, // The Club/Publisher
                        senderId: userId,                                          // The Player/Applicant
                        title: "New Application",
                        body: $"Someone applied for your opportunity: {opportunity.Title}",
                        type: NotificationType.OpportunityApplied,
                        relatedEntityId: opportunityId.ToString()
                    );
                }

                return isSaved;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<PagedResultDto<OpportunityApplicationDto>> GetOpportunityApplicantsAsync(Guid opportunityId, string? status, int pageNumber, int pageSize, string currentUserId)
        {
            try
            {
                var isOwner = await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .AnyAsync(o => o.Id == opportunityId && o.PublisherId == currentUserId);

                if (!isOwner) return new PagedResultDto<OpportunityApplicationDto>(); // Return empty or throw Unauthorized

                var query = _unitOfWork.GetRepository<OpportunityApplication>().GetQueryable()
                    .AsNoTracking()
                    .Where(ap => ap.OpportunityId == opportunityId);

                // Filter by status (Accepted, Rejected, Pending) for the Figma tabs
                if (!string.IsNullOrWhiteSpace(status))
                    query = query.Where(ap => ap.Status == status);

                else
                    query = query.Where(ap => ap.Status == "Pending"); // Default to Pending if no status provided

                var totalCount = await query.CountAsync();

                var items = await query
                    .OrderByDescending(ap => ap.AppliedDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(ap => new OpportunityApplicationDto
                    {
                        ApplicationId = ap.Id,
                        ApplicantId = ap.ApplicantId,
                        ApplicantName = ap.Applicant.Name.FirstName + " " + ap.Applicant.Name.SecondName,
                        ProfilePictureUrl = ap.Applicant.ProfilePicture,
                        Status = ap.Status,
                        // Determine User Type dynamically
                        ApplicantType = ap.Applicant.PlayerProfile != null ? "Player" :
                                        ap.Applicant.CoachProfile != null ? "Coach" :
                                        ap.Applicant.InstituteProfile != null ? "Institute" :
                                        ap.Applicant.ScoutProfile != null ? "Scout" : "User"
                    })
                    .ToListAsync();
                return new PagedResultDto<OpportunityApplicationDto>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

            }
            catch (Exception)
            {
                return new PagedResultDto<OpportunityApplicationDto> { PageNumber = pageNumber, PageSize = pageSize };

            }
        }



        public async Task<bool> UpdateApplicationStatusAsync(Guid applicationId, string status, string currentUserId)
        {
            try
            {
                var validStatuses = new[] { "Accepted", "Rejected", "Pending" };
                var matchedStatus = validStatuses.FirstOrDefault(s => s.Equals(status, StringComparison.OrdinalIgnoreCase));
                // 
                if (matchedStatus == null) return false;
                // 2. Fetch application with its Opportunity to verify ownership
                var application = await _unitOfWork.GetRepository<OpportunityApplication>().GetQueryable()
                    .Include(ap => ap.Opportunity)
                    .FirstOrDefaultAsync(ap => ap.Id == applicationId);

                if (application == null) return false;

                // 3. Security Check: Only the opportunity publisher can perform this action
                if (application.Opportunity.PublisherId != currentUserId) return false;

                // 4. Performance Check: If the status is the same, no need to update
                if (application.Status == matchedStatus) return true;

                // 5. Apply the change
                application.Status = matchedStatus;
                _unitOfWork.GetRepository<OpportunityApplication>().Update(application);

                var saved = await _unitOfWork.CompleteAsync() > 0;
                if (saved && (matchedStatus == "Accepted" || matchedStatus == "Rejected"))
                {
                    await _recommendationService.SendFeedbackAsync(
                    feedbackType: matchedStatus == "Accepted" ? "Accept" : "Reject",
                    userId: currentUserId,
                    itemId: application.ApplicantId,
                    entityType: ActivityEntity.profile,
                    actionType: matchedStatus == "Accepted" ? ActivityAction.Accept : ActivityAction.Reject
                    );
                    var notifType = matchedStatus == "Accepted" ? NotificationType.OpportunityAccepted : NotificationType.OpportunityRejected;
                    var notifBody = matchedStatus == "Accepted"
                        ? $"Your application for '{application.Opportunity.Title}' was Accepted!"
                        : $"Your application for '{application.Opportunity.Title}' was Rejected.";

                    await _notificationService.SendNotificationAsync(
                        receiverIds: new List<string> { application.ApplicantId }, // Sends to the Player
                        senderId: currentUserId,                                   // Sends from the Club
                        title: $"Application {matchedStatus}",
                        body: notifBody,
                        type: notifType,
                        relatedEntityId: application.OpportunityId.ToString()
                    );

                    await _notificationService.DeleteRelatedNotificationsAsync(
                          relatedEntityId: application.OpportunityId.ToString(),
                          type: NotificationType.OpportunityApplied,
                          senderId: application.ApplicantId
                     );
                }

                return saved;
            }
            catch (Exception)
            {
                // In a real app, log the exception here
                return false;
            }
        }

        public async Task<bool> UpdateOpportunityAsync(Guid id, OpportunityDetailsFormDto model, string currentUserId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Title)) return false;
                if (model.SportTypeId <= 0 || model.SportTypeId > 5) return false;
                if (model.EndDate <= DateTime.UtcNow) return false;

                // 1. Age Validation
                if (model.MatchCriteria?.MinAge > model.MatchCriteria?.MaxAge)
                    return false;

                // 2. Height Validation
                if (model.MatchCriteria?.MinHeight > model.MatchCriteria?.MaxHeight)
                    return false;

                // 3. Weight Validation
                if (model.MatchCriteria?.MinWeight > model.MatchCriteria?.MaxWeight)
                    return false;

                var opportunity = await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (opportunity == null || opportunity.PublisherId != currentUserId) return false;
                if (model.EndDate <= opportunity.CreatedAt) return false;

                // 1. نجيب الرياضة عشان نحدث الـ Labels
                var sport = await _unitOfWork.GetRepository<SportTypeEntity>()
                    .GetQueryable()
                    .FirstOrDefaultAsync(s => s.Id == model.SportTypeId);

                if (sport == null) return false;

                var labelsList = new List<string> { "opportunity", $"Sport_{sport.Name.Replace(" ", "")}" };

                if (model.MediaFile != null)
                {
                    if (model.MediaFile.ContentType.StartsWith("video/"))
                    {
                        opportunity.MediaUrl = await _cloudinaryService.UploadVideoAsync(model.MediaFile);
                        labelsList.Add("Video");
                    }
                    else if (model.MediaFile.ContentType.StartsWith("image/"))
                    {
                        opportunity.MediaUrl = await _cloudinaryService.UploadImageAsync(model.MediaFile);
                        labelsList.Add("Image");
                    }
                }
                else if (!string.IsNullOrEmpty(model.uploadedMediaUrl))
                {
                    opportunity.MediaUrl = model.uploadedMediaUrl;
                    labelsList.Add(opportunity.MediaUrl.Contains("video", StringComparison.OrdinalIgnoreCase) ? "Media_Video" : "Media_Image");
                }
                else if (!string.IsNullOrEmpty(opportunity.MediaUrl))
                {
                    // نحافظ على الـ Label القديم لو مفيش ميديا جديدة اترفعت
                    labelsList.Add(opportunity.MediaUrl.Contains("video", StringComparison.OrdinalIgnoreCase) ? "Media_Video" : "Media_Image");
                }
                else
                {
                    labelsList.Add("TextOnly");
                }

                if (model.MatchCriteria != null)
                {
                    var criteriaLabels = GenerateGorseLabelsFromCriteria(model.MatchCriteria);
                    labelsList.AddRange(criteriaLabels);
                }

                opportunity.Title = model.Title;
                opportunity.Description = model.Description;
                opportunity.AdditionalNotes = model.AdditionalNotes;
                opportunity.EndDate = model.EndDate;
                opportunity.SportTypeId = model.SportTypeId;
                opportunity.GorseLabels = string.Join(",", labelsList); // تحديث الـ Labels

                // 2. نسجل الـ Activity إن اليوزر عمل Edit
                var log = new ActivityLog
                {
                    AppUserId = currentUserId,
                    ActionType = ActivityAction.Edit,
                    EntityType = ActivityEntity.Opportunity,
                    EntityId = opportunity.Id.ToString(),
                    Timestamp = DateTime.UtcNow
                };

                // 🌟 AI INTEGRATION: Map DTO to DB Entity 🌟
                if (model.MatchCriteria != null)
                {
                    // Ensure the object exists before setting properties
                    if (opportunity.MatchCriteria == null)
                        opportunity.MatchCriteria = new OpportunityMatchCriteria();

                    opportunity.MatchCriteria.TargetUserType = model.MatchCriteria.TargetUserType;
                    opportunity.MatchCriteria.TargetGender = model.MatchCriteria.TargetGender;
                    opportunity.MatchCriteria.MinAge = model.MatchCriteria.MinAge;
                    opportunity.MatchCriteria.MaxAge = model.MatchCriteria.MaxAge;
                    opportunity.MatchCriteria.TargetLocation = model.MatchCriteria.TargetLocation;
                    opportunity.MatchCriteria.TargetPosition = model.MatchCriteria.TargetPosition;
                    opportunity.MatchCriteria.MinHeight = model.MatchCriteria.MinHeight;
                    opportunity.MatchCriteria.MaxHeight = model.MatchCriteria.MaxHeight;
                    opportunity.MatchCriteria.MinWeight = model.MatchCriteria.MinWeight;
                    opportunity.MatchCriteria.MaxWeight = model.MatchCriteria.MaxWeight;
                    opportunity.MatchCriteria.PreferredClubExperience = model.MatchCriteria.PreferredClubExperience;
                    opportunity.MatchCriteria.TargetSpecialization = model.MatchCriteria.TargetSpecialization;
                    opportunity.MatchCriteria.MinExperienceYears = model.MatchCriteria.MinExperienceYears;
                    opportunity.MatchCriteria.RequiredCertifications = model.MatchCriteria.RequiredCertifications;
                }

                _unitOfWork.GetRepository<Opportunity>().Update(opportunity);
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

                bool isSaved = await _unitOfWork.CompleteAsync() > 0;

                if (isSaved)
                {
                    await _recommendationService.SyncItemAsync(
                        itemId: opportunity.Id.ToString(),
                        categories: new List<string> { "opp" },
                        labels: labelsList
                    );
                }

                return isSaved;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> CreateOpportunityAsync(OpportunityDetailsFormDto model, string currentUserId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Title))
                    return false;

                if (model.SportTypeId <= 0 || model.SportTypeId > 5)
                    return false;

                if (model.EndDate <= DateTime.UtcNow)
                    return false;

                // 1. Age Validation
                if (model.MatchCriteria?.MinAge > model.MatchCriteria?.MaxAge)
                    return false; // 

                // 2. Height Validation
                if (model.MatchCriteria?.MinHeight > model.MatchCriteria?.MaxHeight)
                    return false;

                // 3. Weight Validation
                if (model.MatchCriteria?.MinWeight > model.MatchCriteria?.MaxWeight)
                    return false;

                // 1. نجيب نوع الرياضة عشان الـ Labels
                var sport = await _unitOfWork.GetRepository<SportTypeEntity>()
                    .GetQueryable()
                    .FirstOrDefaultAsync(s => s.Id == model.SportTypeId);

                if (sport == null) return false;

                // 2. نجهز الـ Labels الأساسية
                var labelsList = new List<string> { "opportunity", $"Sport_{sport.Name.Replace(" ", "")}" };

                string? uploadedMediaUrl = null;

                if (model.MediaFile != null)
                {
                    if (model.MediaFile.ContentType.StartsWith("video/"))
                    {
                        uploadedMediaUrl = await _cloudinaryService.UploadVideoAsync(model.MediaFile);
                        labelsList.Add("Video");
                    }
                    else if (model.MediaFile.ContentType.StartsWith("image/"))
                    {
                        uploadedMediaUrl = await _cloudinaryService.UploadImageAsync(model.MediaFile);
                        labelsList.Add("Image");
                    }
                }
                else if (!string.IsNullOrEmpty(model.uploadedMediaUrl))
                {
                    uploadedMediaUrl = model.uploadedMediaUrl;
                    // لو اليوزر باعت رابط جاهز، نحاول نعرف هو صورة ولا فيديو
                    labelsList.Add(uploadedMediaUrl.Contains("video", StringComparison.OrdinalIgnoreCase) ? "Media_Video" : "Media_Image");
                }
                else
                {
                    labelsList.Add("TextOnly");
                }
                if (model.MatchCriteria != null)
                {
                    var criteriaLabels = GenerateGorseLabelsFromCriteria(model.MatchCriteria);
                    labelsList.AddRange(criteriaLabels);
                }
                var opportunity = new Opportunity
                {
                    Id = Guid.NewGuid(),
                    Title = model.Title.Trim(),
                    Description = model.Description,
                    AdditionalNotes = model.AdditionalNotes,
                    EndDate = model.EndDate,
                    SportTypeId = model.SportTypeId,
                    MediaUrl = uploadedMediaUrl,
                    PublisherId = currentUserId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true, // Active by default on creation
                    GorseLabels = string.Join(",", labelsList), // حفظ الـ Labels
                                                                // 🌟 AI INTEGRATION: Initialize Match Criteria upon creation 🌟
                    MatchCriteria = new OpportunityMatchCriteria
                    {
                        TargetUserType = model.MatchCriteria?.TargetUserType,
                        TargetGender = model.MatchCriteria?.TargetGender,
                        MinAge = model.MatchCriteria?.MinAge,
                        MaxAge = model.MatchCriteria?.MaxAge,
                        TargetLocation = model.MatchCriteria?.TargetLocation,
                        TargetPosition = model.MatchCriteria?.TargetPosition,
                        MinHeight = model.MatchCriteria?.MinHeight,
                        MaxHeight = model.MatchCriteria?.MaxHeight,
                        MinWeight = model.MatchCriteria?.MinWeight,
                        MaxWeight = model.MatchCriteria?.MaxWeight,
                        PreferredClubExperience = model.MatchCriteria?.PreferredClubExperience,
                        TargetSpecialization = model.MatchCriteria?.TargetSpecialization,
                        MinExperienceYears = model.MatchCriteria?.MinExperienceYears,
                        RequiredCertifications = model.MatchCriteria?.RequiredCertifications
                    }
                };

                // 3. نسجل الـ Activity إن اليوزر ده عمل كرييت لفرصة
                var log = new ActivityLog
                {
                    AppUserId = currentUserId,
                    ActionType = ActivityAction.Create,
                    EntityType = ActivityEntity.Opportunity,
                    EntityId = opportunity.Id.ToString(),
                    Timestamp = DateTime.UtcNow
                };

                await _unitOfWork.GetRepository<Opportunity>().AddAsync(opportunity);
                await _unitOfWork.GetRepository<ActivityLog>().AddAsync(log);

                bool isSaved = await _unitOfWork.CompleteAsync() > 0;

                if (isSaved)
                {
                    await _recommendationService.SyncItemAsync(
                        itemId: opportunity.Id.ToString(),
                        categories: new List<string> { "opp" },
                        labels: labelsList
                    );
                }
                //var saved = await
                //_unitOfWork.CompleteAsync() > 0;
                if (isSaved)
                {
                    var followerIds = await _unitOfWork.GetRepository<UserFollower>().GetQueryable()
                        .Where(f => f.TargetId == currentUserId)
                        .Select(f => f.ObserverId)
                        .ToListAsync();

                    if (followerIds.Any())
                    {
                        await _notificationService.SendNotificationAsync(
                            receiverIds: followerIds,
                            senderId: currentUserId,
                            title: "New Opportunity Alert",
                            body: $"Published a new opportunity: {opportunity.Title}",
                            type: NotificationType.OpportunityNew,
                            relatedEntityId: opportunity.Id.ToString()
                        );
                    }
                }
                return isSaved;
            }
            catch
            {
                return false;
            }
        }

        private List<string> GenerateGorseLabelsFromCriteria(OpportunityMatchCriteriaDto? criteria)
        {
            var labels = new List<string>();

            if (criteria == null) return labels;

            // ==========================================
            // 1. General Requirements (مطابقة مع الـ Auth)
            // ==========================================
            if (!string.IsNullOrWhiteSpace(criteria.TargetUserType))
                labels.Add($"Role_{criteria.TargetUserType.Trim()}"); // هتطلع: Role_Player

            if (criteria.TargetGender.HasValue)
                labels.Add($"Gender_{criteria.TargetGender.Value}"); // هتطلع: Gender_Male

            if (!string.IsNullOrWhiteSpace(criteria.TargetLocation))
                labels.Add($"Location_{criteria.TargetLocation.Trim().Replace(" ", "")}"); // هتطلع: Location_Cairo

            // --- Age Ranges (الفئات العمرية الاحترافية الدقيقة) ---
            if (!criteria.MinAge.HasValue && !criteria.MaxAge.HasValue)
            {
                // الكشاف سايب العمر فاضي، يبقى الفرصة دي لأي حد
                labels.Add("Age_Any");
            }
            else
            {
                int min = criteria.MinAge ?? 0;
                int max = criteria.MaxAge ?? 99;

                if (min <= 16) labels.Add("Age_U16");
                if (min <= 18 && max >= 17) labels.Add("Age_U18");
                if (min <= 21 && max >= 19) labels.Add("Age_U21");
                if (min <= 24 && max >= 22) labels.Add("Age_22_24");
                if (min <= 28 && max >= 25) labels.Add("Age_25_28");
                if (min <= 32 && max >= 29) labels.Add("Age_29_32");
                if (max >= 33) labels.Add("Age_Veteran");
            }

            // ==========================================
            // 2. Specific Requirements
            // ==========================================
            var userType = criteria.TargetUserType?.Trim().ToLower() ?? "";

            if (userType == "player")
            {
                if (!string.IsNullOrWhiteSpace(criteria.TargetPosition))
                    labels.Add($"Position_{criteria.TargetPosition.Trim().Replace(" ", "")}"); // هتطلع: Position_GK

                if (!string.IsNullOrWhiteSpace(criteria.PreferredClubExperience))
                    labels.Add($"Club_{criteria.PreferredClubExperience.Trim().Replace(" ", "")}"); // هتطلع: Club_AlAhly

                // --- Height Ranges (فئات الطول الرياضية) ---
                if (criteria.MinHeight.HasValue || criteria.MaxHeight.HasValue)
                {
                    double minH = criteria.MinHeight ?? 0;
                    double maxH = criteria.MaxHeight ?? 300;

                    if (minH < 170)
                        labels.Add("Height_Under170");

                    if (minH <= 179 && maxH >= 170)
                        labels.Add("Height_170_179");

                    if (minH <= 189 && maxH >= 180)
                        labels.Add("Height_180_189");

                    if (minH <= 199 && maxH >= 190)
                        labels.Add("Height_190_199");

                    if (maxH >= 200)
                        labels.Add("Height_Over200");
                }

                // --- Weight Ranges (فئات الوزن الرياضية) ---
                if (criteria.MinWeight.HasValue || criteria.MaxWeight.HasValue)
                {
                    double minW = criteria.MinWeight ?? 0;
                    double maxW = criteria.MaxWeight ?? 200;

                    if (minW < 65)
                        labels.Add("Weight_Under65");

                    if (minW <= 74 && maxW >= 65)
                        labels.Add("Weight_65_74");

                    if (minW <= 84 && maxW >= 75)
                        labels.Add("Weight_75_84");

                    if (minW <= 94 && maxW >= 85)
                        labels.Add("Weight_85_94");

                    if (maxW >= 95)
                        labels.Add("Weight_Over95");
                }
            }
            else if (userType == "coach" || userType == "scout")
            {
                if (!string.IsNullOrWhiteSpace(criteria.TargetSpecialization))
                    labels.Add($"Specialization_{criteria.TargetSpecialization.Trim().Replace(" ", "")}");

                // --- Experience Years Ranges (سنين الخبرة) ---
                if (criteria.MinExperienceYears.HasValue)
                {
                    int exp = criteria.MinExperienceYears.Value;
                    if (exp < 3) labels.Add("Experience_Beginner"); // أقل من 3 سنين
                    else if (exp <= 7) labels.Add("Experience_Intermediate"); // من 3 لـ 7 سنين
                    else labels.Add("Experience_Expert"); // أكتر من 7 سنين
                }

                if (!string.IsNullOrWhiteSpace(criteria.RequiredCertifications))
                {
                    var certs = criteria.RequiredCertifications.Split(',', StringSplitOptions.RemoveEmptyEntries);
                    foreach (var cert in certs)
                    {
                        labels.Add($"Cert_{cert.Trim().Replace(" ", "")}");
                    }
                }
            }

            return labels;
        }
        public async Task<bool> DeleteOpportunityAsync(Guid opportunityId, string currentUserId)
        {
            try
            {
                // 1. Verify ownership and existence
                var opportunity = await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .FirstOrDefaultAsync(o => o.Id == opportunityId);

                if (opportunity == null || opportunity.PublisherId != currentUserId)
                    return false;

                // 2. Cascade Soft Delete: Mark all related applications as deleted
                // This prevents "Ghost Applications" from appearing in player feeds
                var applications = await _unitOfWork.GetRepository<OpportunityApplication>().GetQueryable()
                    .Where(ap => ap.OpportunityId == opportunityId)
                    .ToListAsync();

                foreach (var app in applications)
                {
                    app.IsDeleted = true;
                    _unitOfWork.GetRepository<OpportunityApplication>().Update(app);
                }

                // 3. Mark the opportunity itself as deleted
                opportunity.IsDeleted = true;
                _unitOfWork.GetRepository<Opportunity>().Update(opportunity);

                // 4. Save all changes in a single database transaction
                bool isSaved = await _unitOfWork.CompleteAsync() > 0;

                if (isSaved)
                {

                    var labels = opportunity.GorseLabels?.Split(',').ToList() ?? new List<string>();

                    await _recommendationService.SyncItemAsync(
                        itemId: opportunity.Id.ToString(),
                        categories: new List<string> { "opp" },
                        labels: labels,
                        isHidden: true
                    );

                    await _notificationService.DeleteRelatedNotificationsAsync(opportunity.Id.ToString(), NotificationType.OpportunityNew, null);

                    await _notificationService.DeleteRelatedNotificationsAsync(opportunity.Id.ToString(), NotificationType.OpportunityApplied, null);

                    await _notificationService.DeleteRelatedNotificationsAsync(opportunity.Id.ToString(), NotificationType.OpportunityAccepted, null);
                    await _notificationService.DeleteRelatedNotificationsAsync(opportunity.Id.ToString(), NotificationType.OpportunityRejected, null);
                }

                return isSaved;
            }
            catch (Exception)
            {
                // Log exception if logging service is available
                return false;
            }
        }


        /// <summary>
        /// Gets active opportunities published by a specific user.
        /// </summary>
        public async Task<PagedResultDto<OpportunityReadDto>> GetTargetOpportunitiesAsync(string targetId, int pageNumber, int pageSize)
        {
            var query = _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                 .AsNoTracking()
                 .Where(o => o.PublisherId == targetId && o.IsActive);
            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OpportunityReadDto
                {
                    Id = o.Id,
                    Title = o.Title,
                    MediaUrl = o.MediaUrl,
                    PublisherName = o.Publisher.Name.FirstName + " " + o.Publisher.Name.SecondName,
                    CreatedAt = o.CreatedAt,
                    IsOwner = false // This is for viewing another user's profile
                })
                .ToListAsync();
            return new PagedResultDto<OpportunityReadDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
        }
        public async Task<PagedResultDto<OpportunityReadDto>> GetPublisherActiveOpportunitiesAsync(string userId, int pageNumber, int pageSize)
        {
            return await GetPublisherOpportunitiesByStatusAsync(userId, true, pageNumber, pageSize);
        }

        /// <summary>
        /// Gets inactive (paused) opportunities published by a specific user.
        /// </summary>
        public async Task<PagedResultDto<OpportunityReadDto>> GetPublisherInactiveOpportunitiesAsync(string userId, int pageNumber, int pageSize)
        {
            return await GetPublisherOpportunitiesByStatusAsync(userId, false, pageNumber, pageSize);
        }

        /// <summary>
        /// Shared logic for publisher dashboard queries to maintain DRY principle.
        /// </summary>
        private async Task<PagedResultDto<OpportunityReadDto>> GetPublisherOpportunitiesByStatusAsync(string userId, bool isActive, int pageNumber, int pageSize)
        {
            try
            {
                var query = _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .AsNoTracking()
                    .Where(o => o.PublisherId == userId && o.IsActive == isActive);

                var totalCount = await query.CountAsync();

                var items = await query
                    .OrderByDescending(o => o.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(o => new OpportunityReadDto
                    {
                        Id = o.Id,
                        Title = o.Title,
                        MediaUrl = o.MediaUrl,
                        PublisherName = o.Publisher.Name.FirstName + " " + o.Publisher.Name.SecondName,
                        CreatedAt = o.CreatedAt,
                        IsOwner = true // Since this is the publisher's dashboard
                    })
                    .ToListAsync();

                return new PagedResultDto<OpportunityReadDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
            }
            catch { return new PagedResultDto<OpportunityReadDto> { PageNumber = pageNumber, PageSize = pageSize }; }
        }

        #endregion


        public async Task<PagedResultDto<OpportunityApplicationDto>> GetRecommendedCandidatesAsync(Guid opportunityId, string currentUserId, int pageNumber = 1, int pageSize = 10)
        {
            try

            {
                // 1. Fetch Opportunity and its Criteria
                var opportunity = await _unitOfWork.GetRepository<Opportunity>().GetQueryable()
                    .Include(o => o.MatchCriteria)
                    .Include(o => o.Applications) // Include applications to potentially exclude already applied users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.Id == opportunityId);

                if (opportunity == null || opportunity.PublisherId != currentUserId)
                {
                    return new PagedResultDto<OpportunityApplicationDto> { PageNumber = pageNumber, PageSize = pageSize };
                }



                // 2. Get AI Recommendations (Top 100)
                var recommendedIds = await _recommendationService.GetItemNeighborsAsync(opportunityId.ToString(), "profile", 100);
                // Mocked Data for Testing (Uncomment for testing without AI)
                //        var recommendedIds = await _unitOfWork.GetRepository<AppUser>().GetQueryable()
                //.AsNoTracking()
                //.Where(u => u.PlayerProfile != null || u.CoachProfile != null)
                //.OrderByDescending(u => u.CreatedAt) // هات أجدد ناس
                //.Take(50)
                //.Select(u => $"profile_{u.Id}") // حولهم للفورمات اللي الكود متوقعه
                //.ToListAsync();
                if (!recommendedIds.Any())
                    return new PagedResultDto<OpportunityApplicationDto> { PageNumber = pageNumber, PageSize = pageSize };

                //var cleanUserIds = recommendedIds.Select(id => id.Replace("profile_", "")).ToList();

                // 1. اطبع اللي راجع من جورس عشان نقطع الشك باليقين
                Console.WriteLine($"\n[GORSE RETURNED]: {string.Join(", ", recommendedIds)}\n");

                // 2. قص أي Prefix (سواء profile_ أو Player_ أو غيره) وسيب الـ String زي ما هو
                var cleanUserIds = recommendedIds.Select(id =>
                {
                    var parts = id.Split('_');
                    return parts.Length > 1 ? parts[1] : id;
                }).Where(id => !string.IsNullOrWhiteSpace(id)).ToList(); // نتأكد بس إنه مش فاضي

                // 3. اطبع الداتا بعد التنضيف عشان تتأكد إنها شبه الـ IDs بتاعة اليوزرز
                Console.WriteLine($"[CLEANED IDs FOR SQL]: {string.Join(", ", cleanUserIds)}\n");

                // 3. Prepare SQL Query
                var criteria = opportunity.MatchCriteria;
                var query = _unitOfWork.GetRepository<AppUser>().GetQueryable()
                    .AsNoTracking()
                    // Include profiles to avoid N+1 issues and allow filtering
                    .Include(u => u.PlayerProfile)
                    .Include(u => u.CoachProfile)
                    .Where(u => cleanUserIds.Contains(u.Id));

                query = query.Where(u => (u.PlayerProfile != null && (int)u.PlayerProfile.SportType == opportunity.SportTypeId)
                             || (u.CoachProfile != null && (int)u.CoachProfile.SportType == opportunity.SportTypeId));

                // --- Dynamic SQL Filtering (Based on Profiles Presence) ---
                if (criteria != null)
                {
                    //A. Filter by Role (Checking Profile existence instead of UserType string)
                    if (!string.IsNullOrEmpty(criteria.TargetUserType))
                    {
                        var target = criteria.TargetUserType.ToLower();
                        if (target == "player")
                            query = query.Where(u => u.PlayerProfile != null);
                        else if (target == "coach")
                            query = query.Where(u => u.CoachProfile != null);
                    }

                    //    // B. Filter by Location
                    if (!string.IsNullOrEmpty(criteria.TargetLocation))
                        query = query.Where(u => u.Location == criteria.TargetLocation);

                    // C. Filter by Position/Specialization
                    if (!string.IsNullOrEmpty(criteria.TargetPosition))
                    {
                        query = query.Where(u => (u.PlayerProfile != null && u.PlayerProfile.Position == criteria.TargetPosition));
                    }

                    //D. Filter by Age (Only Player and Coach)
                    if (criteria.MinAge.HasValue)
                    {
                        query = query.Where(u => (u.PlayerProfile != null && u.PlayerProfile.Age >= criteria.MinAge.Value) ||
                                                 (u.CoachProfile != null && u.CoachProfile.Age >= criteria.MinAge.Value));
                    }

                    if (criteria.MaxAge.HasValue)
                    {
                        query = query.Where(u => (u.PlayerProfile != null && u.PlayerProfile.Age <= criteria.MaxAge.Value) ||
                                                 (u.CoachProfile != null && u.CoachProfile.Age <= criteria.MaxAge.Value));
                    }

                    if (criteria.TargetGender.HasValue)
                    {
                        query = query.Where(u => u.Gender == criteria.TargetGender.Value);
                    }
                }

                // 4. Execute, Sort by AI Rank, and Paginate
                var filteredCandidates = await query.ToListAsync();

                var items = filteredCandidates
                    .OrderBy(u => cleanUserIds.IndexOf(u.Id))
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                   .Select(u =>
                   {
                       var userApplication = opportunity.Applications.FirstOrDefault(a => a.ApplicantId == u.Id);
                       var dto = new OpportunityApplicationDto
                       {
                           ApplicantId = u.Id,
                           ApplicantName = $"{u.Name.FirstName} {u.Name.SecondName}",
                           ProfilePictureUrl = u.ProfilePicture,
                           ApplicantType = u.PlayerProfile != null ? "Player" : "Coach",
                           Gender = u.Gender.ToString(),
                           City = u.Location,
                           ApplicationId = userApplication != null ? userApplication.Id : Guid.Empty,
                           Status = userApplication != null ? userApplication.Status : "Not Applied",
                           MatchInsights = new List<string>()
                       };

                       // --- Common Insight ---
                       dto.MatchInsights.Add($"Age: {(u.PlayerProfile?.Age ?? u.CoachProfile?.Age)}");

                       // --- Role-Specific Insights ---
                       if (u.PlayerProfile != null)
                       {
                           if (!string.IsNullOrEmpty(u.PlayerProfile.Position))
                               dto.MatchInsights.Add($"Pos: {u.PlayerProfile.Position}");

                           if (u.PlayerProfile.Height > 0)
                               dto.MatchInsights.Add($"Height: {u.PlayerProfile.Height} cm");

                           if (u.PlayerProfile.Weight > 0)
                               dto.MatchInsights.Add($"Weight: {u.PlayerProfile.Weight} kg");
                       }
                       else if (u.CoachProfile != null)
                       {
                           if (!string.IsNullOrEmpty(u.CoachProfile.Specialist))
                               dto.MatchInsights.Add($"Spec: {u.CoachProfile.Specialist}");

                           if (u.CoachProfile.Experience_Years > 0)
                               dto.MatchInsights.Add($"{u.CoachProfile.Experience_Years}y Exp");

                           if (u.CoachProfile.CoachCertifications != null && u.CoachProfile.CoachCertifications.Any())
                           {

                               var certsSummary = string.Join(", ", u.CoachProfile.CoachCertifications.Select(c => c.Certification.Name));
                               dto.MatchInsights.Add($"Certs: {certsSummary}");
                           }
                       }

                       return dto;
                   })
        .ToList();

                return new PagedResultDto<OpportunityApplicationDto>
                {
                    Items = items,
                    TotalCount = filteredCandidates.Count,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }

            catch (Exception)
            {

                return new PagedResultDto<OpportunityApplicationDto>
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Items = new List<OpportunityApplicationDto>(),
                    TotalCount = 0
                };
            }
        }


    }
}