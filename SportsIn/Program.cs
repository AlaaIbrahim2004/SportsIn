using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SportsInBLL.Hubs;
using SportsInBLL.Interfaces;
using SportsInBLL.Interfaces.AdminDashBoard;
using SportsInBLL.Mappings;
using SportsInBLL.Services;
using SportsInBLL.Services.AdminDashBoard;
using SportsInBLL.Settings;
using SportsInDAL.Data;
using SportsInDAL.Data.DBContexts;
using SportsInDAL.Data.Entities;
using SportsInDAL.Repositories;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
                .AddNewtonsoftJson();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SportsIn API", Version = "v1" });

    // Add JWT authentication to Swagger
    // Define the security scheme as HTTP Bearer

    //c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    //{
    //    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
    //    Name = "Authorization",
    //    In = ParameterLocation.Header,
    //    Type = SecuritySchemeType.ApiKey,
    //    Scheme = "Bearer"
    //});

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http, // This is the key change
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Just paste your JWT token below. No need to type 'Bearer'!"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Add Entity Framework
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Identity
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;

    options.SignIn.RequireConfirmedEmail = false; // (خليها false طالما مش عاملين تفعيل)

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDBContext>()
.AddDefaultTokenProviders();

// Add JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!))
    };
});
// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        //policy.AllowAnyOrigin()
        //      .AllowAnyMethod()
        //      .AllowAnyHeader();

        policy.SetIsOriginAllowed(_ => true) // دي البديل الشرعي لـ AllowAnyOrigin
             .AllowAnyMethod()
             .AllowAnyHeader()
             .AllowCredentials();
    });

        // السطر ده إجباري عشان SignalR يشتغل
});

//
builder.Services.AddMemoryCache();

// Register repositories and services
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


builder.Services.AddScoped<IAuthService, AuthService>();

// 1.لربط إعدادات الإيميل بالكلاس
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
// 2. لتسجيل خدمة الإيميل
builder.Services.AddTransient<IEmailSender, EmailSender>();



// Cloudinary Config
builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("CloudinarySettings"));

//Payment
builder.Services.Configure<PaymobSettings>
    (builder.Configuration.GetSection("PaymobSettings"));
builder.Services.AddHttpClient<PaymobIntegrationService>();

// Services
//builder.Services.AddAutoMapper(typeof(MappingProfile));
//builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(MappingProfile).Assembly);
});

builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IOpportunityService, OpportunityService>();
builder.Services.AddScoped<ISocialService, SocialService>();
builder.Services.AddScoped<IProfileService, ProfileService>();

builder.Services.AddScoped<IAchievementService, AchievementService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IAdvertisementService, AdvertisementService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<ILookupService, LookupService>();


#region Chatbot

builder.Services.AddHttpClient<IChatbotService, ChatbotService>();
#endregion
#region Recommendation
builder.Services.AddHttpClient<IRecommendationService, RecommendationService>();
#endregion
builder.Services.AddSignalR();

#region Video Analysis
builder.Services.AddHttpClient();
builder.Services.AddScoped<IVideoAnalysisService, VideoAnalysisService>();
#endregion

// --- Firebase Initialization ---
var firebaseKeyPath = Path.Combine(Directory.GetCurrentDirectory(), "sportsin-f4786-firebase-adminsdk-fbsvc-b70da369d2.json");

if (File.Exists(firebaseKeyPath))
{
    // 1. بنعرف نظام التشغيل (سواء الويندوز بتاعك أو سيرفر Monster) إن ده مسار مفتاح جوجل
    Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", firebaseKeyPath);

    // 2. بنشغل فايربيز "سادة" من غير أي إعدادات جوه القوسين! هو هيدور على المتغير اللي فوق ويقراه لوحده
    if (FirebaseApp.DefaultInstance == null)
    {
        FirebaseApp.Create();
        Console.WriteLine("[FIREBASE] Initialized successfully using Environment Variable.");
    }
}
else
{
    Console.WriteLine("[FIREBASE WARNING] Service account key file is missing!");
}
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

}

app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "SportsIn API V1");
});

// السطر ده بيخلي السيرفر يفتح index.html أوتوماتيك لو اليوزر مكتبش اسم الفايل
app.UseDefaultFiles();

// السطر ده هو اللي بيسمح للسيرفر إنه يعرض ملفات الـ HTML والصور
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHub<ChatHub>("/chatHub");
app.MapHub<NotificationHub>("/notificationHub");

// Create database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var loggerFactory = services.GetRequiredService<ILoggerFactory>();
    try
    {
        var logger = loggerFactory.CreateLogger<Program>();
        logger.LogInformation("Attempting to seed roles...");

        await SeedData.Initialize(services);

        logger.LogInformation("Roles seeded successfully.");
    }
    catch (Exception ex)
    {
        var logger = loggerFactory.CreateLogger<Program>();
        logger.LogError(ex, "An error occurred while seeding the roles.");
        // throw;
    }
}
// ------------------------------------

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SportsIn API V1");
    });
}
app.Run();