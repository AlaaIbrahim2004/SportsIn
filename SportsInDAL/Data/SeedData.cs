using Microsoft.AspNetCore.Identity; // <-- عشان RoleManager و IdentityRole
using Microsoft.Extensions.DependencyInjection; // <-- عشان IServiceProvider
using System;
using System.Threading.Tasks;

namespace SportsInDAL.Data // <-- Namespace بتاعك
{
    public static class SeedData // <-- خلينا الكلاس static عشان نناديه علطول
    {
        // 1. تعريف أسماء الـ Roles
        // عملنا nested class عشان ننظم الأسماء بس
        public static class Roles
        {
            public const string Player = "Player"; // const = قيمة ثابتة
            public const string Coach = "Coach";
            public const string Scout = "Scout";
            public const string Club = "Club";
            public const string Institute = "Institute";
            public const string Other = "Other";
            public const string Admin = "Admin";
        }

        // 2. الفانكشن الأساسية اللي بتعمل الشغل
        // بتاخد IServiceProvider عشان تعرف تجيب الـ Services اللي محتاجاها
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            // 3. بنطلب الـ RoleManager
            // الـ RoleManager ده هو الأداة اللي Identity بتديهالنا عشان نتعامل مع جدول AspNetRoles
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // 4. بنحضر لستة بكل أسماء الـ Roles اللي عايزين نعملها
            string[] roleNames = { Roles.Player, Roles.Coach, Roles.Scout, Roles.Club, Roles.Institute, Roles.Other, Roles.Admin };

            // 5. بنلف على اسم كل Role في اللستة دي
            foreach (var roleName in roleNames)
            {
                // 6. بنتأكد الأول: هل الـ Role ده موجود في الداتابيز أصلاً؟
                // RoleExistsAsync بترجع true لو موجود، و false لو مش موجود
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist) // لو مش موجود (! يعني NOT)
                {
                    // 7. لو مش موجود، بنعمله
                    // CreateAsync بتاخد object من IdentityRole (اللي هو الصف اللي هيتحط في AspNetRoles)
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                    // هنا ممكن نضيف Log بيقول "تم إنشاء Role كذا بنجاح"
                }
            }
            // (الجزء بتاع عمل يوزر أدمن ده اختياري ومش لازم دلوقتي)
        }
    }
}