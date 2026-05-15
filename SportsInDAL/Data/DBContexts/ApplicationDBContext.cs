using System.Reflection;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SportsInDAL.Data.Entities;
using SportsInDAL.Data.Entities.Achievements;
using SportsInDAL.Data.Entities.Advertisements;
using SportsInDAL.Data.Entities.Chat;
using SportsInDAL.Data.Entities.chatbot;
using SportsInDAL.Data.Entities.Courses;
using SportsInDAL.Data.Entities.Notifications;
using SportsInDAL.Data.Entities.Opportunities;
using SportsInDAL.Data.Entities.Payments;
using SportsInDAL.Data.Entities.Posts;
using SportsInDAL.Data.Entities.Profile;
using SportsInDAL.Data.Entities.VideoAnalysis;

namespace SportsInDAL.Data.DBContexts
{
    public class ApplicationDBContext : IdentityDbContext<AppUser>
    {
        public ApplicationDBContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Club> Clubs { get; set; }
        public DbSet<Coach> Coaches { get; set; }
        public DbSet<Institute> Institutes { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Scout> Scouts { get; set; }
        public DbSet<SportTypeEntity> SportTypes { get; set; }
        public DbSet<ClubSportType> ClubSportTypes { get; set; }
        public DbSet<CoachCertification> CoachCertification { get; set; }
        public DbSet<Certification> Certifications { get; set; }
        public DbSet<Opportunity> Opportunities { get; set; }
        public DbSet<OpportunityApplication> OpportunityApplications { get; set; }
        public DbSet<UserFollower> UserFollowers { get; set; }
        public DbSet<UserConnection> UserConnections { get; set; }

        // Post
        public DbSet<Post> Posts { get; set; }
        public DbSet<PostLike> PostLikes { get; set; }
        public DbSet<PostComment> PostComments { get; set; }
        public DbSet<UserPostProgress> UserPostProgresses { get; set; }


        // Activity Log
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        // Achievement
        public DbSet<Achievement> Achievements { get; set; }


        // Courses
        public DbSet<Course> Courses { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<UserLessonProgress> UserLessonProgresses { get; set; }


        // Chat
        public DbSet<Message> Messages { get; set; }
        public DbSet<ChatGroup> ChatGroups { get; set; }
        public DbSet<ChatGroupMember> ChatGroupMembers { get; set; }


        //Payments
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<UserSubscription> UserSubscriptions { get; set; }
        public DbSet<Transaction> Transactions { get; set; }


        // Advertisements
        public DbSet<Advertisement> Advertisements { get; set; }
        public DbSet<AdTargetAudience> AdTargetAudiences { get; set; }
        public DbSet<AdLike> AdLikes { get; set; }
        public DbSet<AdComment> AdComments { get; set; }
        public DbSet<UserAdProgress> UserAdProgresses { get; set; }

        //Notifiction
        public DbSet<Notification> Notifications { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            //builder.Entity<AppUser>().OwnsOne(u => u.Name);

           // DataSeeder.Seed(builder);

        }

        #region Chatbot
        public DbSet<ChatSession> ChatSessions { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        #endregion

        #region Video Analsis

        public DbSet<DrillAnalysis> DrillAnalysis { get; set; }
        public DbSet<PlayerDrillAnalysis> PlayerDrillAnalyses { get; set; }
        public DbSet<DribblingDrillAnalysis> DribblingDrillAnalysis { get; set; }
        public DbSet<MatchAnalysis> MatchAnalyses { get; set; }
        #endregion
        /*
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        entry.Entity.IsDeleted = false;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        break;

                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.DeletedAt = DateTime.UtcNow;

                        if (entry.Entity is Post post)
                        {
                            if (post.Comments != null)
                            {
                                foreach (var comment in post.Comments)
                                    comment.IsDeleted = true;
                            }

                            if (post.Likes != null)
                            {
                                foreach (var like in post.Likes)
                                    like.IsDeleted = true;
                            }
                        }
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

       */
    }
}
