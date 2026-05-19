using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Transaction> Transactions { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Rename Identity tables (optional, but cleaner)
        builder.Entity<User>().ToTable("Users");
        builder.Entity<IdentityRole<Guid>>().ToTable("Roles");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");

        // Category configurations
        builder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Color).HasMaxLength(20);
            entity.Property(c => c.Icon).HasMaxLength(50);
            entity.Property(c => c.UserId).IsRequired(false);
            
            // User -> Categories relationship
            entity.HasOne(c => c.User)
                  .WithMany(u => u.Categories)
                  .HasForeignKey(c => c.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            entity.HasIndex(c => new { c.UserId, c.Name });

            // Seeding default system categories (UserId = null)
            entity.HasData(
                new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), UserId = null, Name = "Food & Dining", Color = "#FF9500", Icon = "food", Type = TransactionType.Expense },
                new Category { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), UserId = null, Name = "Utilities", Color = "#5AC8FA", Icon = "flash", Type = TransactionType.Expense },
                new Category { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), UserId = null, Name = "Transportation", Color = "#5856D6", Icon = "car", Type = TransactionType.Expense },
                new Category { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), UserId = null, Name = "Housing", Color = "#FF2D55", Icon = "home", Type = TransactionType.Expense },
                new Category { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), UserId = null, Name = "Entertainment", Color = "#AF52DE", Icon = "play", Type = TransactionType.Expense },
                new Category { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), UserId = null, Name = "Salary", Color = "#34C759", Icon = "cash", Type = TransactionType.Income },
                new Category { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), UserId = null, Name = "Freelance", Color = "#FFCC00", Icon = "briefcase", Type = TransactionType.Income },
                new Category { Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), UserId = null, Name = "Investments", Color = "#007AFF", Icon = "trending-up", Type = TransactionType.Income }
            );
        });

        // Transaction configurations
        builder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Amount).HasColumnType("decimal(18,2)");
            entity.Property(t => t.Note).HasMaxLength(500);

            // User -> Transactions relationship
            entity.HasOne(t => t.User)
                  .WithMany(u => u.Transactions)
                  .HasForeignKey(t => t.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Category -> Transactions relationship
            entity.HasOne(t => t.Category)
                  .WithMany(c => c.Transactions)
                  .HasForeignKey(t => t.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict); // Prevent deleting category if it has transactions

            // Soft delete filter
            entity.HasQueryFilter(t => !t.IsDeleted);

            // Indexes for faster queries
            entity.HasIndex(t => new { t.UserId, t.Date });
            entity.HasIndex(t => new { t.UserId, t.CategoryId });
        });
    }
}
