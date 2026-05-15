//using Bogus;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using SportsInDAL.Data.Entities;
//using SportsInDAL.Data.Entities.Achievements;
//using SportsInDAL.Data.Entities.Advertisements;
//using SportsInDAL.Data.Entities.Courses;
//using SportsInDAL.Data.Entities.Enums;
//using SportsInDAL.Data.Entities.Opportunities;
//using SportsInDAL.Data.Entities.Payments;
//using SportsInDAL.Data.Entities.Posts;
//using SportsInDAL.Data.Entities.VideoAnalysis;

//namespace SportsInDAL.Data
//{
//    public static class DataSeeder
//    {
//        public static void Seed(ModelBuilder modelBuilder)
//        {
//            // ★★★ الحل الجذري للخطأ: تثبيت العشوائية (Deterministic Data) ★★★
//            Randomizer.Seed = new Random(999999);
//            var faker = new Faker();

//            // تاريخ ثابت بدل DateTime.UtcNow
//            var fixedDate = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

//            // (مصفوفات الصور للشباب والبنات والرياضات كما هي بدون تغيير...)
//            string[] maleProfileImages = {
//            "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473758/men1_vrlsmk.jpg",
//            "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473758/men3_zg37v6.jpg",
//            "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473757/men2_uylq5g.jpg",
//            "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473757/men4_xicbx7.jpg"
//              };

//            string[] femaleProfileImages = {
//            "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473757/women2_ocacvc.jpg",
//            "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473757/women3_m5jffg.jpg",
//            "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473757/women4_efhnca.png",
//            "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473758/women1_iisker.jpg"
//              };
//            var sportImages = new Dictionary<int, string[]> {
//                { 1, new[] { "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473759/football_match_yimt0r.jpg" } },
//                { 2, new[] { "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473758/handball_ca6wwj.jpg" } },
//                { 3, new[] { "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473760/basketball_vmntsd.jpg" } },
//                { 4, new[] { "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473758/volleyball_t3r9rh.jpg" } },
//                { 5, new[] { "https://res.cloudinary.com/dk9y4kl49/image/upload/v1778473758/Taekwondo_vchumh.jpg" } }
//            };

//            var rolePlayerId = "93666d79-287f-41d5-aea4-ffd51e608226";
//            var roleCoachId = "87e49ee6-f5b6-43ab-87e6-68e1c6e9c0ec";
//            var roleClubId = "6bb109e1-29bc-40e5-86a4-2d0245edd09a";
//            var roleInstituteId = "836dc539-533f-44f0-aa45-f5f7c4974455";

//            var rolesList = new List<IdentityRole>
//            {
//            new IdentityRole { Id = rolePlayerId, Name = "Player", NormalizedName = "PLAYER", ConcurrencyStamp = "11111111-1111-1111-1111-111111111111" },
//            new IdentityRole { Id = roleCoachId, Name = "Coach", NormalizedName = "COACH", ConcurrencyStamp = "22222222-2222-2222-2222-222222222222" },
//            new IdentityRole { Id = roleClubId, Name = "Club", NormalizedName = "CLUB", ConcurrencyStamp = "33333333-3333-3333-3333-333333333333" },
//            new IdentityRole { Id = roleInstituteId, Name = "Institute", NormalizedName = "INSTITUTE", ConcurrencyStamp = "44444444-4444-4444-4444-444444444444" }
//            };
//            modelBuilder.Entity<IdentityRole>().HasData(rolesList);

//            var planIds = new[] {
//                Guid.Parse("a1b2c3d4-e5f6-4789-a1b2-c3d4e5f67890"),
//                Guid.Parse("b2c3d4e5-f6a7-4890-b2c3-d4e5f6a78901"),
//                Guid.Parse("c3d4e5f6-a7b8-4901-c3d4-e5f6a7b89012")
//            };

//            var allUsers = new List<AppUser>();
//            var userRoles = new List<IdentityUserRole<string>>();
//            var playerProfiles = new List<Player>();
//            var coachProfiles = new List<Coach>();
//            var clubProfiles = new List<Club>();
//            var instituteProfiles = new List<Institute>();
//            var allPosts = new List<Post>();
//            var allSubscriptions = new List<UserSubscription>();

//            for (int i = 1; i <= 400; i++)
//            {
//                // ★★★ استخدمنا faker.Random.Guid() بدل Guid.NewGuid() ★★★
//                var uId = faker.Random.Guid().ToString();
//                int sportId = (i % 5) + 1;
//                var selectedImages = sportImages[sportId];

//                Gender userGender = (i % 2 == 0) ? Gender.Male : Gender.Female;
//                var bogusGender = userGender == Gender.Male ? Bogus.DataSets.Name.Gender.Male : Bogus.DataSets.Name.Gender.Female;
//                string selectedProfilePic = userGender == Gender.Male ? faker.PickRandom(maleProfileImages) : faker.PickRandom(femaleProfileImages);

//                string currentRoleId;
//                if (i <= 100) currentRoleId = rolePlayerId;
//                else if (i <= 200) currentRoleId = roleCoachId;
//                else if (i <= 300) currentRoleId = roleClubId;
//                else currentRoleId = roleInstituteId;

//                var user = new AppUser
//                {
//                    Id = uId,
//                    Email = $"user{i}@sportsin.com",
//                    UserName = $"user{i}@sportsin.com",
//                    NormalizedEmail = $"USER{i}@SPORTSIN.COM",
//                    NormalizedUserName = $"USER{i}@SPORTSIN.COM",
//                    Location = faker.Address.City(),
//                    ProfilePicture = selectedProfilePic,
//                    Gender = userGender,
//                    IsAgree = true,
//                    CreatedAt = fixedDate, // ★★★ تاريخ ثابت ★★★
//                    EmailConfirmed = true,
//                    SecurityStamp = faker.Random.Guid().ToString(), // ★★★ GUID ثابت ★★★
//                    ConcurrencyStamp = faker.Random.Guid().ToString(),
//                    IsOnline = false,
//                    LastSeen = fixedDate,
//                    IsBanned = false,
//                    IsVerified = false,
//                    AccessFailedCount = 0,
//                    TwoFactorEnabled = false,
//                    PhoneNumberConfirmed = false,
//                    LockoutEnabled = true
//                };

//                allUsers.Add(user);

//                modelBuilder.Entity<AppUser>().OwnsOne(u => u.Name).HasData(new
//                {
//                    AppUserId = uId,
//                    FirstName = faker.Name.FirstName(bogusGender),
//                    SecondName = faker.Name.LastName(bogusGender)
//                });

//                userRoles.Add(new IdentityUserRole<string> { UserId = uId, RoleId = currentRoleId });

//                allSubscriptions.Add(new UserSubscription
//                {
//                    Id = faker.Random.Guid(),
//                    AppUserId = uId,
//                    SubscriptionPlanId = faker.PickRandom(planIds),
//                    StartDate = fixedDate,
//                    EndDate = fixedDate.AddDays(30),
//                    IsActive = true,
//                    CreatedAt = fixedDate // ★ إجباري ومهم ★
//                });

//                if (currentRoleId == rolePlayerId)
//                {
//                    playerProfiles.Add(new Player { PlayerId = i + 1000, AppUserId = uId, SportType = (SportType)sportId, Height = 185, Weight = 75, Age = 20 });
//                    modelBuilder.Entity<Achievement>().HasData(new Achievement { Id = faker.Random.Guid(), Title = "MVP 2026", Description = "Season Best", AppUserId = uId, CreatedAt = fixedDate, AchievementDate = fixedDate });

//                    if (sportId == 1) modelBuilder.Entity<DrillAnalysis>().HasData(new DrillAnalysis
//                    {
//                        Id = faker.Random.Guid(),
//                        UserId = uId,
//                        IsPaid = true,
//                        KeeperHeightMeters = 1.85,
//                        OriginalVideoUrl = "https://res.cloudinary.com/dk9y4kl49/video/upload/v1774278071/havlytlh1ym4pnsorhqz.mp4",
//                        CreatedAt = fixedDate
//                    });
//                }
//                else if (currentRoleId == roleCoachId)
//                {
//                    coachProfiles.Add(new Coach { CoachId = (i - 100) + 1000, AppUserId = uId, SportType = (SportType)sportId, Experience_Years = 7, Age = 35, Club = true });
//                    modelBuilder.Entity<Course>().HasData(new Course
//                    {
//                        Id = faker.Random.Guid(),
//                        Title = "Professional Tactics",
//                        Description = "Master the tactics",
//                        Price = 400,
//                        AppUserId = uId,
//                        SportTypeId = sportId,
//                        ThumbnailUrl = faker.PickRandom(selectedImages),
//                        GorseLabels = $"course,Sport_{(SportType)sportId},Price_Low,Creator_{uId},Video",
//                        CreatedAt = fixedDate,
//                        IsDeleted = false
//                    });
//                }
//                else if (currentRoleId == roleClubId)
//                {
//                    var imgUrl = faker.PickRandom(selectedImages);
//                    clubProfiles.Add(new Club { ClubId = (i - 200) + 1000, AppUserId = uId, Foundation_Date = DateOnly.FromDateTime(fixedDate) });

//                    // استخدام الكائن المجهول للهروب من الـ MatchCriteria
//                    modelBuilder.Entity<Opportunity>().HasData(new
//                    {
//                        Id = faker.Random.Guid(),
//                        Title = "New Talent Scout",
//                        Description = "Join us",
//                        PublisherId = uId,
//                        SportTypeId = sportId,
//                        EndDate = fixedDate.AddDays(100),
//                        IsActive = true,
//                        MediaUrl = imgUrl,
//                        CreatedAt = fixedDate,
//                        IsDeleted = false
//                    });

//                    modelBuilder.Entity<Advertisement>().HasData(new Advertisement
//                    {
//                        Id = faker.Random.Guid(),
//                        Title = "Club Membership",
//                        Description = "Sign up now",
//                        AppUserId = uId,
//                        Price = 100,
//                        StartDate = fixedDate,
//                        EndDate = fixedDate.AddDays(100),
//                        SportTypeId = sportId,
//                        IsActive = true,
//                        MediaUrl = imgUrl,
//                        ActionUrl = imgUrl,
//                        CreatedAt = fixedDate
//                    });
//                }
//                else if (currentRoleId == roleInstituteId)
//                {
//                    instituteProfiles.Add(new Institute { InstituteId = (i - 300) + 1000, AppUserId = uId, SportType = (SportType)sportId });
//                }

//                allPosts.Add(new Post
//                {
//                    Id = faker.Random.Guid(),
//                    Title = "Daily Update",
//                    Description = "Focused on training!",
//                    AppUserId = uId,
//                    SportTypeId = sportId,
//                    MediaUrl = faker.PickRandom(selectedImages),
//                    VideoDuration = 0,
//                    GorseLabels = $"post,Sport_{(SportType)sportId},Image",
//                    CreatedAt = fixedDate,
//                    IsDeleted = false,
//                    IsActive = true
//                });
//            }

//            modelBuilder.Entity<AppUser>().HasData(allUsers);
//            modelBuilder.Entity<IdentityUserRole<string>>().HasData(userRoles);
//            modelBuilder.Entity<UserSubscription>().HasData(allSubscriptions);
//            modelBuilder.Entity<Player>().HasData(playerProfiles);
//            modelBuilder.Entity<Coach>().HasData(coachProfiles);
//            modelBuilder.Entity<Club>().HasData(clubProfiles);
//            modelBuilder.Entity<Institute>().HasData(instituteProfiles);
//            modelBuilder.Entity<Post>().HasData(allPosts);

//            var interactionLogs = new List<ActivityLog>();
//            foreach (var user in allUsers.Take(200))
//            {
//                var userSportId = (allUsers.IndexOf(user) % 5) + 1;
//                var targetPost = allPosts.FirstOrDefault(p => p.SportTypeId == userSportId);
//                if (targetPost != null)
//                {
//                    interactionLogs.Add(new ActivityLog
//                    {
//                        Id = faker.Random.Guid(),
//                        AppUserId = user.Id,
//                        ActionType = ActivityAction.Like,
//                        EntityType = ActivityEntity.Post,
//                        EntityId = targetPost.Id.ToString(),
//                        Timestamp = fixedDate
//                    });
//                }
//            }
//            modelBuilder.Entity<ActivityLog>().HasData(interactionLogs);
//        }
//    }
//}