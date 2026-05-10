using FirebaseAdmin.Auth;
﻿using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SportsInBLL.DTOs;
using SportsInBLL.Interfaces;
using SportsInDAL.Data;
using SportsInDAL.Data.DBContexts;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Enums;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace SportsInBLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager; // (هنحتاجه للـ Roles)
        private readonly ApplicationDBContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailSender _emailSender;
        private readonly IMemoryCache _memoryCache;
        private readonly IRecommendationService _recommendationService;
        public AuthService(
          UserManager<AppUser> userManager,
          RoleManager<IdentityRole> roleManager,
          ApplicationDBContext context,
      IConfiguration configuration,
      IEmailSender emailSender, IMemoryCache memoryCache,
      IRecommendationService recommendationService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _configuration = configuration;
            _emailSender = emailSender;
            _memoryCache = memoryCache;
            _recommendationService = recommendationService;
        }

        // =================================================================================
        // 1. PLAYER REGISTRATION
        // =================================================================================
        public async Task<AuthResponseDto> RegisterPlayerAsync(PlayerRegisterDto model)
        {
            // 1. Check if user already exists
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
                return AuthResponseDto.Failure("User with this email already exists.");

            // 2. Begin Database Transaction to ensure atomicity (User + Profile + Role)
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Create base Identity User
                var user = new AppUser
                {
                    Name = new Name { FirstName = model.FirstName, SecondName = model.LastName },
                    Email = model.Email,
                    UserName = model.Email,
                    Location = model.Location,
                    Gender = model.Gender,
                    IsAgree = model.IsAgree,
                    ProfilePicture = model.ProfilePictureUrl // 
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded) return AuthResponseDto.FromIdentityResult(result, null!);

                // Create Player specific profile
                var playerProfile = new Player
                {
                    AppUserId = user.Id,
                    Height = model.Height,
                    Weight = model.Weight,
                    SportType = model.SportName,
                    Age = model.Age,
                    Position = model.Position,
                    Club = model.Club,
                    CurrentClubName = model.CurrentClubName
                };

                // --- بداية إضافة Gorse Labels للاعب ---
                var playerLabels = new List<string>
                {
                    "Profile",
                    "Role_Player", // وحدنا الـ Role
                    $"Sport_{model.SportName.ToString()}", // ضفنا Sport_
                    $"Gender_{model.Gender.ToString()}", // ضفنا Gender_
                    $"HasClub_{model.Club.ToString()}",
                    !string.IsNullOrEmpty(model.Position) ? $"Position_{model.Position.Replace(" ", "")}" : null, // ضفنا Position_
                    !string.IsNullOrEmpty(model.Location) ? $"Location_{model.Location.Replace(" ", "")}" : null,
                    !string.IsNullOrWhiteSpace(model.CurrentClubName) ? $"Club_{model.CurrentClubName.Trim().Replace(" ", "")}" : null                }.Where(l => !string.IsNullOrEmpty(l)).ToList();
                // 1. Age Labels (اللاعب بياخد ليبل Any + فئته العمرية فقط)
                playerLabels.Add("Age_Any");
                if (model.Age <= 16) playerLabels.Add("Age_U16");
                else if (model.Age <= 18) playerLabels.Add("Age_U18");
                else if (model.Age <= 21) playerLabels.Add("Age_U21");
                else if (model.Age <= 24) playerLabels.Add("Age_22_24");
                else if (model.Age <= 28) playerLabels.Add("Age_25_28");
                else if (model.Age <= 32) playerLabels.Add("Age_29_32");
                else playerLabels.Add("Age_Veteran");

                // 2. Height Labels (اللاعب بياخد ليبل Any + فئة طوله فقط)
                playerLabels.Add("Height_Any");
                if (model.Height < 170) playerLabels.Add("Height_Under170");
                else if (model.Height <= 179) playerLabels.Add("Height_170_179");
                else if (model.Height <= 189) playerLabels.Add("Height_180_189");
                else if (model.Height <= 199) playerLabels.Add("Height_190_199");
                else playerLabels.Add("Height_Over200");

                // 3. Weight Labels (اللاعب بياخد ليبل Any + فئة وزنه فقط)
                playerLabels.Add("Weight_Any");
                if (model.Weight < 65) playerLabels.Add("Weight_Under65");
                else if (model.Weight <= 74) playerLabels.Add("Weight_65_74");
                else if (model.Weight <= 84) playerLabels.Add("Weight_75_84");
                else if (model.Weight <= 94) playerLabels.Add("Weight_85_94");
                else playerLabels.Add("Weight_Over95");

                // فلترة الليبلز الفاضية (null) ودمجها
                var finalLabels = playerLabels.Where(l => !string.IsNullOrEmpty(l)).ToList();
                playerProfile.GorseLabels = string.Join(",", finalLabels);
                // --- نهاية إضافة Gorse Labels ---

                _context.Players.Add(playerProfile);
                await _userManager.AddToRoleAsync(user, SeedData.Roles.Player);

                await _context.SaveChangesAsync();

                // Commit transaction if all steps succeeded
                _ = _recommendationService.SyncUserAsync(user.Id, playerProfile.GorseLabels);
                _ = _recommendationService.SyncItemAsync(user.Id, new List<string> { "profile", "Player" }, playerLabels);
                await transaction.CommitAsync();

                return AuthResponseDto.Success("Player registered successfully! Please login.");
            }
            catch (Exception ex)
            {
                // Transaction is automatically rolled back on exception
                return AuthResponseDto.Failure($"An error occurred during registration: {ex.Message}");
            }
        }


        // =================================================================================
        // 2. COACH REGISTRATION
        // =================================================================================
        public async Task<AuthResponseDto> RegisterCoachAsync(CoachRegisterDto model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null) return AuthResponseDto.Failure("User with this email already exists.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var user = new AppUser
                {
                    Name = new Name { FirstName = model.FirstName, SecondName = model.LastName },
                    Email = model.Email,
                    UserName = model.Email,
                    Location = model.Location,
                    Gender = model.Gender,
                    IsAgree = model.IsAgree,
                    ProfilePicture = model.ProfilePictureUrl
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded) return AuthResponseDto.FromIdentityResult(result, null!);

                var coachProfile = new Coach
                {
                    AppUserId = user.Id,
                    Experience_Years = model.YearsOfExperience,
                    SportType = model.SportName,
                    Specialist = model.Specialist,
                    CurrentClubName = model.CurrentClubName,
                    CoachCertifications = model.CertificationsIds?.Select(id => new CoachCertification
                    {
                        CertificationId = id
                    }).ToList() ?? new List<CoachCertification>(),
                    Club = model.Club,
                    Age = model.Age
                };
                // --- بداية إضافة Gorse Labels للمدرب ---
                var coachLabels = new List<string>
                {
                    "Profile",
                    "Role_Coach",
                    $"Sport_{model.SportName.ToString()}",
                    $"Club_{model.Club.ToString()}",
                    $"Gender_{user.Gender.ToString()}",
                    !string.IsNullOrEmpty(model.Location) ? $"Location_{model.Location.Replace(" ", "")}" : null,
                    // 1. التخصص (Specialization) مطابق بالمللي للكشاف
                    !string.IsNullOrWhiteSpace(model.Specialist) ? $"Specialization_{model.Specialist.Trim().Replace(" ", "")}" : null
                }.Where(l => !string.IsNullOrEmpty(l)).ToList();

                if (model.CertificationsIds != null && model.CertificationsIds.Any())
                {
                    // هنجيب أسامي الشهادات من الداتا بيز (تأكدي من اسم جدول الـ Certifications عندك)
                    var certNames = await _context.Certifications
                                                  .Where(c => model.CertificationsIds.Contains(c.Id))
                                                  .Select(c => c.Name) // تأكدي إن اسم الكولوم Name أو Title حسب اللي عندك
                                                  .ToListAsync();

                    foreach (var certName in certNames)
                    {
                        if (!string.IsNullOrWhiteSpace(certName))
                        {
                            coachLabels.Add($"Cert_{certName.Trim().Replace(" ", "")}");
                        }
                    }
                }
                // --- Age Labels ---
                coachLabels.Add("Age_Any");
                int age = model.Age;
                if (age <= 16) coachLabels.Add("Age_U16");
                else if (age <= 18) coachLabels.Add("Age_U18");
                else if (age <= 21) coachLabels.Add("Age_U21");
                else if (age <= 24) coachLabels.Add("Age_22_24");
                else if (age <= 28) coachLabels.Add("Age_25_28");
                else if (age <= 32) coachLabels.Add("Age_29_32");
                else coachLabels.Add("Age_Veteran");


                // --- Experience Labels (تطابق اللوجيك بتاعك بالظبط) ---
                coachLabels.Add("Experience_Any"); // الجوكر عشان لو الكشاف محددش خبرة
                int exp = model.YearsOfExperience;

                if (exp < 3)
                    coachLabels.Add("Experience_Beginner"); // أقل من 3 سنين
                else if (exp <= 7)
                    coachLabels.Add("Experience_Intermediate"); // من 3 لـ 7 سنين
                else
                    coachLabels.Add("Experience_Expert"); // أكتر من 7 سنين

                // فلترة الليبلز الفاضية (null) ودمجها
                var finalLabels = coachLabels.Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
                coachProfile.GorseLabels = string.Join(",", finalLabels);
                // --- نهاية إضافة Gorse Labels ---

                _context.Coaches.Add(coachProfile);

                await _userManager.AddToRoleAsync(user, SeedData.Roles.Coach);

                await _context.SaveChangesAsync();
                _ = _recommendationService.SyncUserAsync(user.Id, coachProfile.GorseLabels);
                _ = _recommendationService.SyncItemAsync(user.Id, new List<string> { "profile", "Coach" }, coachLabels);
                await transaction.CommitAsync();

                return AuthResponseDto.Success("Coach registered successfully! Please login.");
            }
            catch (Exception ex)
            {
                return AuthResponseDto.Failure($"Registration failed: {ex.Message}");
            }
        }


        // =================================================================================
        // 3. SCOUT REGISTRATION
        // =================================================================================
        public async Task<AuthResponseDto> RegisterScoutAsync(ScoutRegisterDto model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null) return AuthResponseDto.Failure("User with this email already exists.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var user = new AppUser
                {
                    Name = new Name { FirstName = model.FirstName, SecondName = model.LastName },
                    Email = model.Email,
                    UserName = model.Email,
                    Location = model.Location,
                    Gender = model.Gender,
                    IsAgree = model.IsAgree,
                    ProfilePicture = model.ProfilePictureUrl
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded) return AuthResponseDto.FromIdentityResult(result, null!);

                var scoutProfile = new Scout
                {
                    AppUserId = user.Id,
                    Experience_Years = model.YearsOfExperience,
                    SportType = model.SportName,
                    Age = model.Age,
                    // NumberOfPlayer = model.NumberOfPlayer
                };
                // --- بداية إضافة Gorse Labels للكشاف ---
                var scoutLabels = new List<string>
                {
                    "Profile",
                    "Role_Scout",
                    $"Sport_{model.SportName.ToString()}",
                    $"Gender_{user.Gender.ToString()}",
                    !string.IsNullOrEmpty(model.Location) ? $"Location_{model.Location.Replace(" ", "")}" : null
                }.Where(l => !string.IsNullOrEmpty(l)).ToList();

                // --- Age Labels (نفس تقسيمة اللاعب والمدرب بالظبط) ---
                scoutLabels.Add("Age_Any");
                int age = model.Age;
                if (age <= 16) scoutLabels.Add("Age_U16");
                else if (age <= 18) scoutLabels.Add("Age_U18");
                else if (age <= 21) scoutLabels.Add("Age_U21");
                else if (age <= 24) scoutLabels.Add("Age_22_24");
                else if (age <= 28) scoutLabels.Add("Age_25_28");
                else if (age <= 32) scoutLabels.Add("Age_29_32");
                else scoutLabels.Add("Age_Veteran");

                // --- Experience Labels (تطابق اللوجيك بتاع الفرص) ---
                scoutLabels.Add("Experience_Any");
                int exp = model.YearsOfExperience;

                if (exp < 3)
                    scoutLabels.Add("Experience_Beginner"); // أقل من 3 سنين
                else if (exp <= 7)
                    scoutLabels.Add("Experience_Intermediate"); // من 3 لـ 7 سنين
                else
                    scoutLabels.Add("Experience_Expert"); // أكتر من 7 سنين

                // فلترة الليبلز الفاضية (null) ودمجها
                var finalLabels = scoutLabels.Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
                scoutProfile.GorseLabels = string.Join(",", finalLabels);
                // --- نهاية إضافة Gorse Labels ---

                _context.Scouts.Add(scoutProfile);
                await _userManager.AddToRoleAsync(user, SeedData.Roles.Scout);

                await _context.SaveChangesAsync();
                _ = _recommendationService.SyncUserAsync(user.Id, scoutProfile.GorseLabels);
                _ = _recommendationService.SyncItemAsync(user.Id, new List<string> { "profile", "Scout" }, scoutLabels);
                await transaction.CommitAsync();

                return AuthResponseDto.Success("Scout registered successfully! Please login.");
            }
            catch (Exception ex)
            {
                return AuthResponseDto.Failure($"Registration failed: {ex.Message}");
            }
        }


        // =================================================================================
        // 4. CLUB REGISTRATION
        // =================================================================================
        public async Task<AuthResponseDto> RegisterClubAsync(ClubRegisterDto model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null) return AuthResponseDto.Failure("User with this email already exists.");

            if (model.SportTypeIds == null || !model.SportTypeIds.Any())
                return AuthResponseDto.Failure("At least one sport type must be selected.");

            var invalidSports = model.SportTypeIds.Where(id => !Enum.IsDefined(typeof(SportType), id)).ToList();
            if (invalidSports.Any())
                return AuthResponseDto.Failure($"Invalid Sport Type IDs provided. Allowed sports are 1 to 5.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var user = new AppUser
                {
                    Name = new Name { FirstName = model.ClubName, SecondName = "" },
                    Email = model.Email,
                    UserName = model.Email,
                    Location = model.Location,
                    IsAgree = model.IsAgree,
                    ProfilePicture = model.ProfilePictureUrl
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded) return AuthResponseDto.FromIdentityResult(result, null!);

                var clubProfile = new Club
                {
                    AppUserId = user.Id,
                    Foundation_Date = DateOnly.FromDateTime(model.FoundationDate)
                };

                foreach (var sportTypeId in model.SportTypeIds.Distinct())
                {
                    clubProfile.ClubSportTypes.Add(new ClubSportType
                    {
                        SportTypeId = sportTypeId
                    });
                }

                // --- بداية إضافة Gorse Labels للنادي ---
                var clubLabels = new List<string>
            {
                "Profile",
                "Role_Club",
                !string.IsNullOrEmpty(user.Name.FirstName) ? $"Club_{user.Name.FirstName.Replace(" ", "")}" : null,
                !string.IsNullOrEmpty(model.Location) ? $"Location_{model.Location.Replace(" ", "")}" : null
            }.Where(l => !string.IsNullOrEmpty(l)).ToList();

                clubProfile.GorseLabels = string.Join(",", clubLabels);
                // --- نهاية إضافة Gorse Labels ---

                _context.Clubs.Add(clubProfile);
                await _userManager.AddToRoleAsync(user, SeedData.Roles.Club);

                await _context.SaveChangesAsync();
                _ = _recommendationService.SyncUserAsync(user.Id, clubProfile.GorseLabels);
                _ = _recommendationService.SyncItemAsync(user.Id, new List<string> { "profile" }, clubLabels);
                await transaction.CommitAsync();

                return AuthResponseDto.Success("Club registered successfully! Please login.");
            }
            catch (Exception ex)
            {
                return AuthResponseDto.Failure($"Registration failed: {ex.Message}");
            }
        }

        // =================================================================================
        // 5. INSTITUTE REGISTRATION
        // =================================================================================
        public async Task<AuthResponseDto> RegisterInstituteAsync(InstituteRegisterDto model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null) return AuthResponseDto.Failure("User with this email already exists.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var user = new AppUser
                {
                    Name = new Name { FirstName = model.InstituteName, SecondName = "" },
                    Email = model.Email,
                    UserName = model.Email,
                    Location = model.Location,
                    IsAgree = model.IsAgree,
                    ProfilePicture = model.ProfilePictureUrl
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded) return AuthResponseDto.FromIdentityResult(result, null!);

                var instituteProfile = new Institute
                {
                    AppUserId = user.Id,
                    Industry = model.Industry
                };
                // --- بداية إضافة Gorse Labels للمؤسسة ---
                var instituteLabels = new List<string>
            {
                "Profile",
                "Role_Institute",
                !string.IsNullOrEmpty(model.Industry) ? $"Industry_{model.Industry.Replace(" ", "")}" : null,
                !string.IsNullOrEmpty(model.Location) ? $"Location_{model.Location.Replace(" ", "")}" : null
            }.Where(l => !string.IsNullOrEmpty(l)).ToList();

                instituteProfile.GorseLabels = string.Join(",", instituteLabels);
                // --- نهاية إضافة Gorse Labels ---


                _context.Institutes.Add(instituteProfile);
                await _userManager.AddToRoleAsync(user, SeedData.Roles.Institute);

                await _context.SaveChangesAsync();
                _ = _recommendationService.SyncUserAsync(user.Id, instituteProfile.GorseLabels);
                _ = _recommendationService.SyncItemAsync(user.Id, new List<string> { "profile" }, instituteLabels);

                await transaction.CommitAsync();

                return AuthResponseDto.Success("Institute registered successfully! Please login.");
            }
            catch (Exception ex)
            {
                return AuthResponseDto.Failure($"Registration failed: {ex.Message}");
            }
        }

        // =================================================================================
        // 6. OTHER USER (GUEST/FAN) REGISTRATION
        // =================================================================================
        public async Task<AuthResponseDto> RegisterOtherAsync(OtherRegisterDto model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null) return AuthResponseDto.Failure("User with this email already exists.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var user = new AppUser
                {
                    Name = new Name { FirstName = model.FirstName, SecondName = model.LastName },
                    Email = model.Email,
                    UserName = model.Email,
                    Location = model.Location,
                    Gender = model.Gender,
                    IsAgree = model.IsAgree,
                    ProfilePicture = model.ProfilePictureUrl
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded) return AuthResponseDto.FromIdentityResult(result, null!);

                await _userManager.AddToRoleAsync(user, SeedData.Roles.Other);
                _ = _recommendationService.SyncUserAsync(user.Id, "");

                // مش محتاجين SaveChanges هنا لأن CreateAsync و AddToRoleAsync بيعملوا Save


                await transaction.CommitAsync();

                return AuthResponseDto.Success("User registered successfully! Please login.");
            }
            catch (Exception ex)
            {
                return AuthResponseDto.Failure($"Registration failed: {ex.Message}");
            }
        }

        // --- 7. فانكشن اللوجين (نسخة معدلة) ---
        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
            {
                // بدل ما نرمي Exception، بنرجع "ظرف فشل"
                return AuthResponseDto.Failure("Invalid email or password");
            }

            var isValidPassword = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!isValidPassword)
            {
                // نفس الكلام هنا
                return AuthResponseDto.Failure("Invalid email or password");
            }

            // هنجيب نوع اليوزر (الرول)
            var userType = await GetUserTypeAsync(user);

            // هنجيب مدة صلاحية التوكن من الـ Configuration
            var expiryInMinutes = GetExpiryInMinutes();

            // هنصنع التوكن (الفانكشن بقت Sync)
            var tokenString = GenerateJwtToken(user.Id, user.Email!, userType, expiryInMinutes);

            // هنرجع "ظرف نجاح" مليان بالبيانات
            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "Login successful!",
                Token = tokenString,
                UserId = user.Id,
                UserType = userType,
                Email = user.Email!,
                Name = user.Name,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expiryInMinutes),
                //Image = user.ProfilePicture
            };
        }

        // --- 8. فانكشن إنشاء التوكن (نسخة معدلة Sync) ---
        // (مبقاش ليها لازمة تكون async)
        public string GenerateJwtToken(string userId, string email, string userType, int expiryInMinutes)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, userId),
        new Claim(ClaimTypes.Email, email),
        new Claim(ClaimTypes.Role, userType),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(JwtRegisteredClaimNames.Iat, new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
      };

            var token = new JwtSecurityToken(
              issuer: issuer,
              audience: audience,
              claims: claims,
              expires: DateTime.UtcNow.AddMinutes(expiryInMinutes),
              signingCredentials: credentials
            );

            // مبقاش في await هنا
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // --- 9. فانكشن جلب نوع اليوزر (دي اللي كانت ناقصة) ---
        private async Task<string> GetUserTypeAsync(AppUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            // بنفترض إن كل يوزر له رول واحدة بس زي ما إنت عامل في الـ Register
            // لو ملقاش رول لأي سبب، هيرجع "Other" كقيمة افتراضية
            return roles.FirstOrDefault() ?? SeedData.Roles.Other;
        }

        // --- 10. فانكشن مساعدة لقراءة مدة التوكن (زي ما هي) ---
        private int GetExpiryInMinutes()
        {
            var expiryString = _configuration.GetSection("JwtSettings")["ExpiryInMinutes"];
            if (int.TryParse(expiryString, out int expiryInMinutes))
            {
                return expiryInMinutes;
            }
            return 10080;
        }

        // ...........

        // --- 11. فانكشن طلب إعادة التعيين (نسخة الموبايل) ---
        public async Task<AuthResponseDto> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                // هنرجع فشل صريح زي ما اتفقنا
                return AuthResponseDto.Failure("Email not found.");
            }

            // 1. إنشاء كود قصير (6 أرقام)
            var code = new Random().Next(100000, 999999).ToString("D6"); // "D6" عشان يضمن 6 أرقام

            // 2. تخزين الكود وتاريخ انتهاء صلاحيته (10 دقايق مثلاً)
            user.PasswordResetCode = code;
            user.ResetCodeExpiry = DateTime.UtcNow.AddMinutes(10);
            await _userManager.UpdateAsync(user); // حفظ التعديلات في الداتا بيز

            // 3. تجهيز رسالة الإيميل
            var subject = "Your SportsIn Password Reset Code";
            var message = $"<h1>Password Reset Request</h1>" +
                   $"<p>Your password reset code is:</p>" +
                   $"<h2 style='color:blue;'>{code}</h2>" + // <-- ★★★ بعتنا الكود
                                $"<p>This code will expire in 10 minutes.</p>" +
                   $"<p>If you did not request this, please ignore this email.</p>";

            // 4. إرسال الإيميل
            await _emailSender.SendEmailAsync(email, subject, message);

            return AuthResponseDto.Success("A 6-digit code has been sent to your email.");
        }

        // --- 12. فانكشن تنفيذ إعادة التعيين (نسخة الموبايل) ---
        public async Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return AuthResponseDto.Failure("Invalid request or email not found.");
            }

            // 1. التأكد من الكود القصير ومن صلاحيته
            if (user.PasswordResetCode != model.Code || user.ResetCodeExpiry <= DateTime.UtcNow)
            {
                return AuthResponseDto.Failure("Invalid or expired reset code.");
            }

            // 2. الكود صح؟ تمام، نعمل "توكن" Identity داخلي عشان نستخدمه مرة واحدة
            // (ده توكن حقيقي Identity بيستخدمه)
            var identityToken = await _userManager.GeneratePasswordResetTokenAsync(user);

            // 3. استخدام التوكن الداخلي ده لتغيير الباسورد
            var result = await _userManager.ResetPasswordAsync(user, identityToken, model.NewPassword);

            if (result.Succeeded)
            {
                // 4. ننضف الكود القديم عشان محدش يستخدمه تاني
                user.PasswordResetCode = null;
                user.ResetCodeExpiry = null;
                await _userManager.UpdateAsync(user);

                return AuthResponseDto.Success("Password has been reset successfully. Please login.");
            }

            // لو فشل (مثلاً الباسورد الجديد ضعيف)
            return AuthResponseDto.FromIdentityResult(result, null);
        }




        // --- 13. فانكشن اللوجين بجوجل (نسخة الموبايل) ---
        /*
        public async Task<AuthResponseDto> GoogleLoginAsync(string idToken)
        {
            // ★★★ 1. هنجيب الـ ID-ين الاتنين ★★★
            var webClientId = _configuration["GoogleSettings:WebClientId"];
            var androidClientId = _configuration["GoogleSettings:AndroidClientId"];

            if (string.IsNullOrEmpty(webClientId) || string.IsNullOrEmpty(androidClientId))
            {
                return AuthResponseDto.Failure("Google ClientIds are not configured on the server.");
            }

            // ★★★ 2. هنحط الاتنين في لستة الـ Audience ★★★
            var settings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new[] { webClientId, androidClientId }, // <-- ★★★ التعديل هنا
                IssuedAtClockTolerance = TimeSpan.FromHours(3)
            };


            //test
            GoogleJsonWebSignature.Payload payload;
            try
            {
                // 2. التأكد من التوكن (الخطوة دي بتتصل بجوجل)
                payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
            }
            catch (InvalidJwtException ex)
            {
                return AuthResponseDto.Failure("Invalid Google token.", ex.Message);
            }


            // ★★★ اللوجيك الذكي لاستخراج الاسم بأي طريقة ممكنة ★★★
            string fName = payload.GivenName;
            string lName = payload.FamilyName;

            // إذا لم يرسل جوجل الاسم الأول مفصولاً، نحاول استخراجه من الاسم الكامل
            if (string.IsNullOrWhiteSpace(fName) && !string.IsNullOrWhiteSpace(payload.Name))
            {
                var nameParts = payload.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                fName = nameParts.Length > 0 ? nameParts[0] : "";
                lName = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : "";
            }

            fName ??= "";
            lName ??= "";


            // 3. التوكن سليم، نشوف اليوزر ده عندنا ولا لأ
            var user = await _userManager.FindByEmailAsync(payload.Email);

            if (user == null)
            {
                // --- سيناريو 1: يوزر جديد ---
                user = new AppUser
                {
                    Email = payload.Email,
                    UserName = payload.Email,
                    Name = new Name { FirstName = fName, SecondName = lName }, //{ FirstName = payload.GivenName ?? "", SecondName = payload.FamilyName ?? "" }
                    EmailConfirmed = true, // جاي من جوجل فاكيد confirmed
                    IsAgree = true,
                    Location = "Not Specified"
                };

                var result = await _userManager.CreateAsync(user);
                if (!result.Succeeded)
                {
                    return AuthResponseDto.FromIdentityResult(result, null);
                }

                // ★★★ بنضيفه كـ يوزر "Other"
                await _userManager.AddToRoleAsync(user, SeedData.Roles.Other);
                _ = _recommendationService.SyncUserAsync(user.Id, "");
            }
            else
            {
                // --- سيناريو 2: يوزر موجود (تحديث بياناته لو كانت ناقصة) ---
                bool needsUpdate = false;
                var currentFirstName = user.Name?.FirstName ?? "";
                var currentSecondName = user.Name?.SecondName ?? "";

                if (string.IsNullOrWhiteSpace(currentFirstName) && !string.IsNullOrWhiteSpace(fName))
                {
                    currentFirstName = fName;
                    needsUpdate = true;
                }

                if (string.IsNullOrWhiteSpace(currentSecondName) && !string.IsNullOrWhiteSpace(lName))
                {
                    currentSecondName = lName;
                    needsUpdate = true;
                }

                if (needsUpdate)
                {
                    // إعادة تعيين كائن الـ Name بالكامل لضمان تتبع EF Core للتعديل
                    user.Name = new Name { FirstName = currentFirstName, SecondName = currentSecondName };
                    await _userManager.UpdateAsync(user);
                }
            }



            // --- سيناريو 2: يوزر موجود أو يوزر جديد (الاتنين واحد) ---

            // 4. نرجعله التوكن بتاعنا إحنا (JWT)
            var userType = await GetUserTypeAsync(user);
            var expiryInMinutes = GetExpiryInMinutes();
            var appToken = GenerateJwtToken(user.Id, user.Email!, userType, expiryInMinutes);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = (userType == SeedData.Roles.Other)
                ? "Google login successful. Profile completion required." // رسالة للفرونت إند
                          : "Google login successful.",
                Token = appToken,
                UserId = user.Id,
                UserType = userType,
                Email = user.Email!,
                Name = user.Name,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expiryInMinutes)
            };
        }
        */




        public async Task<AuthResponseDto> GoogleLoginAsync(string idToken)
        {
            FirebaseToken decodedToken;
            try
            {
                // 1. التحقق من توكن الفايربيز بدلاً من توكن جوجل الصافي
                decodedToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(idToken);
            }
            catch (Exception ex)
            {
                return AuthResponseDto.Failure("Invalid Firebase token.", ex.Message);
            }

            // 2. استخراج البيانات من التوكن (Claims)
            string email = decodedToken.Claims.ContainsKey("email") ? decodedToken.Claims["email"].ToString() : "";
            string fullName = decodedToken.Claims.ContainsKey("name") ? decodedToken.Claims["name"].ToString() : "";

            // استخراج الاسم الأول والثاني برمجياً كما فعلنا سابقاً
            var nameParts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string fName = nameParts.Length > 0 ? nameParts[0] : "";
            string lName = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : "";

            // 3. البحث عن المستخدم أو إنشاؤه (نفس المنطق السابق تماماً)
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new AppUser
                {
                    Email = email,
                    UserName = email,
                    Name = new Name { FirstName = fName, SecondName = lName },
                    EmailConfirmed = true,
                    IsAgree = true,
                    Location = "Not Specified"
                };

                var result = await _userManager.CreateAsync(user);
                if (!result.Succeeded) return AuthResponseDto.FromIdentityResult(result, null);

                await _userManager.AddToRoleAsync(user, SeedData.Roles.Other);
                _ = _recommendationService.SyncUserAsync(user.Id, "");
            }
            else
            {
                // تحديث الاسم إذا كان فارغاً (اللوجيك الذكي الذي أضفناه)
                if (string.IsNullOrWhiteSpace(user.Name?.FirstName))
                {
                    user.Name = new Name { FirstName = fName, SecondName = lName };
                    await _userManager.UpdateAsync(user);
                }
            }

            // 4. توليد JWT الخاص بـ SportsIn
            var userType = await GetUserTypeAsync(user);
            var expiryInMinutes = GetExpiryInMinutes();
            var appToken = GenerateJwtToken(user.Id, user.Email!, userType, expiryInMinutes);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Token = appToken,
                UserId = user.Id,
                UserType = userType,
                Email = user.Email!,
                Name = user.Name,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expiryInMinutes)
            };
        }




        // --- 14. فانكشن التحقق من كود "نسيت الباسورد" (للفلاتر) ---
        public async Task<AuthResponseDto> VerifyPasswordResetCodeAsync(VerifyCodeDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return AuthResponseDto.Failure("Invalid request or Email not found."); // رسالة غامضة للأمان
            }

            // 1. التأكد من الكود القصير ومن صلاحيته
            if (user.PasswordResetCode != model.Code || user.ResetCodeExpiry <= DateTime.UtcNow)
            {
                return AuthResponseDto.Failure("Invalid or expired reset code.");
            }

            // 2. الكود سليم وصالح للاستخدام
            return AuthResponseDto.Success("Code is valid.");
        }



        // 1. Send Verification Code to Gmail
        public async Task<AuthResponseDto> SendVerificationCodeToGmailAsync(string email)
        {
            // Check if the user already exists in Identity system
            var userExists = await _userManager.FindByEmailAsync(email);
            if (userExists != null)
            {
                return AuthResponseDto.Failure("Email already exists in our system.");
            }

            // Generate a secure 6-digit code
            var code = new Random().Next(100000, 999999).ToString("D6");

            // Store code in MemoryCache for 10 minutes
            // The key is the email, the value is the code
            _memoryCache.Set(email, code, TimeSpan.FromMinutes(10));

            // Prepare and send the email
            var subject = "SportsIn - Verify Your Gmail";
            var body = $"<h1>Email Verification</h1><p>Your code is: <b>{code}</b></p>";
            await _emailSender.SendEmailAsync(email, subject, body);

            // Log this activity for security tracking
            //await _unitOfWork.ActivityLogs.AddAsync(new ActivityLog
            //{
            //    AppUserId = null, // Set to null since user isn't created yet
            //    ActionType = ActivityAction.Search, // Or add 'VerifyEmail' to your Enum
            //    EntityType = ActivityEntity.User,
            //    AdditionalInfo = $"Verification code sent to: {email}"
            //});
            //await _unitOfWork.CompleteAsync();

            return AuthResponseDto.Success("A verification code has been sent to your Gmail.");
        }

        // 2. Confirm the code sent to the user
        public async Task<AuthResponseDto> ConfirmGmailCodeAsync(string email, string code)
        {
            // Retrieve the code from memory using the email as key
            if (_memoryCache.TryGetValue(email, out string? cachedCode))
            {
                if (cachedCode == code)
                {
                    // Optional: Log successful verification
                    //await _unitOfWork.ActivityLogs.AddAsync(new ActivityLog
                    //{
                    //    ActionType = ActivityAction.View,
                    //    AdditionalInfo = $"Successful Gmail verification for: {email}"
                    //});
                    //await _unitOfWork.CompleteAsync();

                    // Remove the code so it can't be used again
                    _memoryCache.Remove(email);

                    // Note: You can store a 'Verified' flag in cache to allow registration
                    _memoryCache.Set($"{email}_is_verified", true, TimeSpan.FromMinutes(15));

                    return AuthResponseDto.Success("Email verified successfully.");
                }
            }

            return AuthResponseDto.Failure("Invalid or expired verification code.");
        }

    }
}