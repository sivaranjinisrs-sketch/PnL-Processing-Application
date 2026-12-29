using Microsoft.EntityFrameworkCore;
using PnL.Domain.Entities;

namespace PnL.Infrastructure.Database
{
    public class PnLDbContext : DbContext
    {
        public PnLDbContext(DbContextOptions<PnLDbContext> options)
                : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<PnLRecord>().HasKey(x => x.RecordId);
            modelBuilder.Entity<PnLRecord>().ToTable("PnLRecords");

            modelBuilder.Entity<ProcessedMessage>().HasKey(x => x.MessageId);
            modelBuilder.Entity<ProcessedMessage>().ToTable("ProcessedMessages");

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(x => x.UserId);
                entity.Property(x => x.Username).IsRequired().HasMaxLength(100);
                entity.Property(x => x.PasswordHash).IsRequired();
                entity.HasIndex(x => x.Username).IsUnique();
            });
        }

        public DbSet<PnLRecord> PnLRecords { get; set; }
        public DbSet<ProcessedMessage> ProcessedMessages { get; set; }
        public DbSet<User> Users { get; set; }


    }
}
