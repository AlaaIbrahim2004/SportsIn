using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using MimeKit.Encodings;
using SportsInDAL.Data.Entities; // <-- لازم دي عشان IdentityResult

namespace SportsInBLL.DTOs // <-- اتأكد إن الـ Namespace صح
{
    // --- لازم الكلاس ده يبقى public ---
    public class AuthResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty; // <-- قيمة افتراضية

        //public IEnumerable<string>? Errors { get; set; }


        // --- 1. البيانات اللي هتتملي في حالة اللوجين الناجح ---
        // بنستخدم JsonIgnore عشان لو القيمة null متظهرش في الـ Response
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Token { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? UserId { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? UserType { get; set; } // (ده الـ Role)

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Email { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Name? Name { get; set; } // <-- لازم using SportsInDAL.Data.Entities

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateTime? ExpiresAt { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Image { get; set; }
        

        // --- 2. البيانات اللي هتتملي في حالة الفشل ---
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IEnumerable<string>? Errors { get; set; }



        // --- أهي دي الفانكشنز المساعدة ---

        // 1. فانكشن بتصنع "ظرف نجاح" بسيط
        public static AuthResponseDto Success(string successMessage)
        {
            return new AuthResponseDto { IsSuccess = true, Message = successMessage };
        }

        // 2. الفانكشن اللي إنت بتسأل عليها: بتحول IdentityResult لـ "ظرف"
        public static AuthResponseDto FromIdentityResult(IdentityResult result, string? successMessage) // خليت successMessage nullable
        {
            if (result.Succeeded)
            {
                // لو الـ IdentityResult ناجح، رجع "ظرف نجاح"
                return new AuthResponseDto { IsSuccess = true, Message = successMessage ?? "Operation successful." }; // لو مبعتش رسالة نجاح، حط رسالة افتراضية
            }
            else
            {
                // لو الـ IdentityResult فاشل، رجع "ظرف فشل" فيه الأخطاء
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "One or more validation errors occurred.", // رسالة فشل عامة
                    Errors = result.Errors.Select(e => e.Description) // لستة الأخطاء من IdentityResult
                };
            }
        }

        // 3. فانكشن بتصنع "ظرف فشل" من رسالة خطأ واحدة أو أكتر (زي بتاعة Email exists)
        public static AuthResponseDto Failure(params string[] errors)
        {
            return new AuthResponseDto
            {
                IsSuccess = false,
                Message = "One or more validation errors occurred.", // رسالة فشل عامة
                Errors = errors // لستة الأخطاء اللي إنت بعتها
            };
        }
    }
}