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
        }

        public DbSet<PnLRecord> PnLRecords { get; set; }
        public DbSet<ProcessedMessage> ProcessedMessages { get; set; }


    }
}
