using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore; // <--- مهم عشان الـ Include والـ ToListAsync
using SportsInBLL.DTOs;
using SportsInBLL.Interfaces;
using SportsInDAL.Data;
using SportsInDAL.Data.Entities;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using SportsInDAL.Data.DBContexts;
using SportsInDAL.Data.Entities.Enums; // <--- مهم عشان الليستة

namespace SportsInBLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager; // (هنحتاجه للـ Roles)
        private readonly ApplicationDBContext _context;

        public AuthService(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager, // (ضيف ده لو مش موجود)
            ApplicationDBContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager; // (ضيف ده لو مش موجود)
            _context = context;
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
                Gender = model.Gender,
                IsAgree=model.IsAgree 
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
                Gender = model.Gender,
                IsAgree = model.IsAgree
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
                Gender = model.Gender,
                IsAgree = model.IsAgree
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
                IsAgree = model.IsAgree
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
                Location = model.Location,
                IsAgree = model.IsAgree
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
                Name = new Name { FirstName = model.FirstName,SecondName = model.LastName },
                Email = model.Email,
                UserName = model.Email,
                Location = model.Location,
                Gender = model.Gender,
                IsAgree = model.IsAgree
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return AuthResponseDto.FromIdentityResult(result, null);

            // مفيش بروفايل هنا

            await _userManager.AddToRoleAsync(user, SeedData.Roles.Other);

            // مش محتاجين SaveChanges هنا لأن CreateAsync و AddToRoleAsync بيعملوا Save

            return AuthResponseDto.FromIdentityResult(result, "User registered successfully! Please login.");
        }
    }
}