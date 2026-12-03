using Microsoft.EntityFrameworkCore;
using RepCount.Domain.Users;

namespace RepCount.Infrastructure.Persistence
{
    public sealed class RepCountDbContext(DbContextOptions<RepCountDbContext> options) : DbContext(options)
    {
        internal const string ProfileIdentityIndex = "UX_UserProfiles_IdentityUserId";
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var profile = modelBuilder.Entity<UserProfile>();
            profile.ToTable("UserProfiles");
            profile.HasKey(user => user.Id);

            profile.Property(user => user.IdentityUserId)
            .IsRequired()
            .HasMaxLength(450)
            .UseCollation("Latin1_General_100_BIN2");

            profile.Property(user => user.DisplayName)
            .IsRequired();

            profile.HasIndex(user => user.IdentityUserId)
            .IsUnique()
            .HasDatabaseName(ProfileIdentityIndex);

        }

    }
}
