using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Identity; // <-- لازم دي عشان IdentityResult

namespace SportsInBLL.DTOs // <-- اتأكد إن الـ Namespace صح
{
    // --- لازم الكلاس ده يبقى public ---
    public class AuthResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty; // <-- قيمة افتراضية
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