using Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Data.Context
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<AIModel> AIModels { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Response> Responses { get; set; }
        public DbSet<IdentityUserReward> IdentityUserRewards { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Comparison> Comparisons { get; set; }
        public DbSet<ComparisonResponse> ComparisonResponses { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<UserSubscription> UserSubscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 配置Identity表名前缀（可选）
            modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers");
            
            modelBuilder.Entity<AIModel>().ToTable("ai_model");
            modelBuilder.Entity<Category>().ToTable("category");
            modelBuilder.Entity<Question>().ToTable("question");
            modelBuilder.Entity<Response>().ToTable("response");
            modelBuilder.Entity<Rating>().ToTable("rating");
            modelBuilder.Entity<Comparison>().ToTable("comparison");
            modelBuilder.Entity<ComparisonResponse>().ToTable("comparison_response");
            modelBuilder.Entity<IdentityUserReward>().ToTable("identity_user_reward");

            // 添加Question和ApplicationUser的关系
            modelBuilder.Entity<Question>()
                .HasOne(q => q.ApplicationUser)
                .WithMany(u => u.Questions)
                .HasForeignKey(q => q.ApplicationUserId);

            modelBuilder.Entity<Question>()
                .HasOne(q => q.Category)
                .WithMany(c => c.Questions)
                .HasForeignKey(q => q.CategoryId);

            modelBuilder.Entity<Response>()
                .HasOne(r => r.Question)
                .WithMany(q => q.Responses)
                .HasForeignKey(r => r.QuestionId);

            modelBuilder.Entity<Response>()
                .HasOne(r => r.Model)
                .WithMany(m => m.Responses)
                .HasForeignKey(r => r.ModelId);

            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Response)
                .WithMany(resp => resp.Ratings)
                .HasForeignKey(r => r.ResponseId);

            // 添加Rating和ApplicationUser的关系
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.ApplicationUser)
                .WithMany(u => u.Ratings)
                .HasForeignKey(r => r.ApplicationUserId);

            modelBuilder.Entity<Comparison>()
                .HasOne(c => c.Question)
                .WithMany(q => q.Comparisons)
                .HasForeignKey(c => c.QuestionId);

            // 添加Comparison和ApplicationUser的关系
            modelBuilder.Entity<Comparison>()
                .HasOne(c => c.ApplicationUser)
                .WithMany(u => u.Comparisons)
                .HasForeignKey(c => c.ApplicationUserId);

            modelBuilder.Entity<ComparisonResponse>()
                .HasKey(cr => new { cr.ComparisonId, cr.ResponseId });

            modelBuilder.Entity<ComparisonResponse>()
                .HasOne(cr => cr.Comparison)
                .WithMany(c => c.ComparisonResponses)
                .HasForeignKey(cr => cr.ComparisonId);

            modelBuilder.Entity<ComparisonResponse>()
                .HasOne(cr => cr.Response)
                .WithMany(r => r.ComparisonResponses)
                .HasForeignKey(cr => cr.ResponseId);

            modelBuilder.Entity<Subscription>()
                .ToTable("subscription");

            // UserSubscription 配置
            modelBuilder.Entity<UserSubscription>()
                .ToTable("user_subscription");

            // 添加UserSubscription和ApplicationUser的关系
            modelBuilder.Entity<UserSubscription>()
                .HasOne(us => us.ApplicationUser)
                .WithMany(u => u.UserSubscriptions)
                .HasForeignKey(us => us.ApplicationUserId);
                
            modelBuilder.Entity<UserSubscription>()
                .HasOne(us => us.Subscription)
                .WithMany(s => s.UserSubscriptions)
                .HasForeignKey(us => us.SubscriptionId);
        }
    }
} 