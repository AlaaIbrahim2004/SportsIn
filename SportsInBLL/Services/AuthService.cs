using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore; // <--- مهم عشان الـ Include والـ ToListAsync
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SportsInBLL.DTOs;
using SportsInBLL.Interfaces;
using SportsInDAL.Data;
using SportsInDAL.Data.DBContexts;
using SportsInDAL.Data.Entities;

namespace SportsInBLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager; // (هنحتاجه للـ Roles)
        private readonly ApplicationDBContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager, // (ضيف ده لو مش موجود)
            ApplicationDBContext context,
    IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager; // (ضيف ده لو مش موجود)
            _context = context;
            _configuration = configuration;
        }

        // --- 1. فانكشن اللاعب ---
        public async Task<AuthResponseDto> RegisterPlayerAsync(PlayerRegisterDto model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
                return AuthResponseDto.Failure("User with this email already exists.");

            var user = new AppUser
            {
                Name = new Name { FirstName = model.FirstName, SecondName = model.LastName },
                Email = model.Email,
                UserName = model.Email, // مهم للوجين
                Location = model.Location,
                Gender = model.Gender
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return AuthResponseDto.FromIdentityResult(result, null);

            var playerProfile = new Player
            {
                AppUserId = user.Id, // الربط باليوزر
                Height = model.Height,
                Weight = model.Weight,
                SportType = model.SportName, // لاحظ تطابق الأسماء
                Age = model.Age,
                Position = model.Position,
                Club = model.Club
            };
            _context.Players.Add(playerProfile);

            await _userManager.AddToRoleAsync(user, SeedData.Roles.Player);

            await _context.SaveChangesAsync(); // الحفظ النهائي
            return AuthResponseDto.FromIdentityResult(result, "Player registered successfully! Please login.");
        }

        // --- 2. فانكشن المدرب ---
        public async Task<AuthResponseDto> RegisterCoachAsync(CoachRegisterDto model)
        {

            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
                return AuthResponseDto.Failure("User with this email already exists.");

            var user = new AppUser
            {
                Name = new Name { FirstName = model.FirstName, SecondName = model.LastName },
                Email = model.Email,
                UserName = model.Email,
                Location = model.Location,
                Gender = model.Gender
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return AuthResponseDto.FromIdentityResult(result, null);

            var coachProfile = new Coach
            {
                AppUserId = user.Id,
                Experience_Years = model.YearsOfExperience,
                SportType = model.SportName,
                Club = model.Club
            };

            _context.Coaches.Add(coachProfile);
            await _userManager.AddToRoleAsync(user, SeedData.Roles.Coach);

            await _context.SaveChangesAsync();
            return AuthResponseDto.FromIdentityResult(result, "Coach registered successfully! Please login.");
        }

        // --- 3. فانكشن السكوت ---
        public async Task<AuthResponseDto> RegisterScoutAsync(ScoutRegisterDto model)
        {

            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
                return AuthResponseDto.Failure("User with this email already exists.");

            var user = new AppUser
            {
                Name = new Name { FirstName = model.FirstName, SecondName = model.LastName },
                Email = model.Email,
                UserName = model.Email,
                Location = model.Location,
                Gender = model.Gender
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return AuthResponseDto.FromIdentityResult(result, null);

            var scoutProfile = new Scout
            {
                AppUserId = user.Id,
                Experience_Years = model.YearsOfExperience, // تأكد إن الاسم ده في Entity مظبوط
                SportType = model.SportName
            };
            _context.Scouts.Add(scoutProfile);
            await _userManager.AddToRoleAsync(user, SeedData.Roles.Scout);

            await _context.SaveChangesAsync();
            return AuthResponseDto.FromIdentityResult(result, "Scout registered successfully! Please login.");
        }

        // --- 4. فانكشن النادي ---
        public async Task<AuthResponseDto> RegisterClubAsync(ClubRegisterDto model)
        {

            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
                return AuthResponseDto.Failure("User with this email already exists.");

            // نتأكد إن IDs الرياضات موجودة
            var existingSportTypeIds = await _context.SportTypes
                                          .Where(s => model.SportTypeIds.Contains(s.Id))
                                          .Select(s => s.Id)
                                          .ToListAsync();
            if (existingSportTypeIds.Count != model.SportTypeIds.Distinct().Count())
            {
                var missingIds = model.SportTypeIds.Distinct().Except(existingSportTypeIds);
                return AuthResponseDto.Failure($"Invalid SportType IDs provided: {string.Join(", ", missingIds)}");
            }

            var user = new AppUser
            {
                Name = new Name { FirstName = model.ClubName, SecondName = "" }, // اسم النادي في FirstName
                Email = model.Email,
                UserName = model.Email,
                Location = model.Location,
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return AuthResponseDto.FromIdentityResult(result, null);

            var clubProfile = new Club
            {
                AppUserId = user.Id,
                Foundation_Date = DateOnly.FromDateTime(model.FoundationDate)
                // مش هنضيف الرياضات هنا
            };

            // نضيف الرياضات في الجدول الوسيط
            foreach (var sportTypeId in model.SportTypeIds.Distinct())
            {
                clubProfile.ClubSportTypes.Add(new ClubSportType
                {
                    SportTypeId = sportTypeId
                    // ClubId هيتملى لوحده
                });
            }

            _context.Clubs.Add(clubProfile);
            await _userManager.AddToRoleAsync(user, SeedData.Roles.Club);

            await _context.SaveChangesAsync();
            return AuthResponseDto.FromIdentityResult(result, "Club registered successfully! Please login.");
        }

        // --- 5. فانكشن المؤسسة ---
        public async Task<AuthResponseDto> RegisterInstituteAsync(InstituteRegisterDto model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
                return AuthResponseDto.Failure("User with this email already exists.");

            var user = new AppUser
            {
                Name = new Name { FirstName = model.InstituteName, SecondName = "" },
                Email = model.Email,
                UserName = model.Email,
                Location = model.Location
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return AuthResponseDto.FromIdentityResult(result, null);

            var instituteProfile = new Institute
            {
                AppUserId = user.Id,
                Industry = model.Industry
                // SportType مش موجودة في DTO المؤسسة
            };
            _context.Institutes.Add(instituteProfile);
            await _userManager.AddToRoleAsync(user, SeedData.Roles.Institute);

            await _context.SaveChangesAsync();
            return AuthResponseDto.FromIdentityResult(result, "Institute registered successfully! Please login.");
        }

        // --- 6. فانكشن الآخرين (اليوزر العادي) ---
        public async Task<AuthResponseDto> RegisterOtherAsync(OtherRegisterDto model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
                return AuthResponseDto.Failure("User with this email already exists.");

            var user = new AppUser
            {
                Name = new Name { FirstName = model.FirstName, SecondName = model.LastName },
                Email = model.Email,
                UserName = model.Email,
                Location = model.Location,
                Gender = model.Gender
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return AuthResponseDto.FromIdentityResult(result, null);

            // مفيش بروفايل هنا

            await _userManager.AddToRoleAsync(user, SeedData.Roles.Other);

            // مش محتاجين SaveChanges هنا لأن CreateAsync و AddToRoleAsync بيعملوا Save

            return AuthResponseDto.FromIdentityResult(result, "User registered successfully! Please login.");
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
            var expiryInMinutes = 10080;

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
                ExpiresAt = DateTime.UtcNow.AddMinutes(expiryInMinutes)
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
    }
}
