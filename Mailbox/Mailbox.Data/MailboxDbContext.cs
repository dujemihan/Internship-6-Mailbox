using Mailbox.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mailbox.Data
{
    internal class MailboxDbContext : DbContext
    {
        public MailboxDbContext(DbContextOptions<MailboxDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Folder> Folders => Set<Folder>();
        public DbSet<Message> Messages => Set<Message>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.CreatedAt);
                entity.Property(u => u.IsAdmin);
                entity.Property(u => u.Name).IsRequired();
                entity.Property(u => u.Surname).IsRequired();
                entity.Property(u => u.Email).IsRequired();
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Password).IsRequired();

                entity.HasOne(u => u.Inbox)
                    .WithOne()
                    .HasForeignKey<User>("InboxId")
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(u => u.Sent)
                    .WithOne()
                    .HasForeignKey<User>("SentId")
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(u => u.Flagged)
                    .WithOne()
                    .HasForeignKey<User>("FlaggedId")
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(u => u.Trash)
                    .WithOne()
                    .HasForeignKey<User>("TrashId")
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.UserFolders)
                    .WithOne()
                    .HasForeignKey("UserId")
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Folder>(entity =>
            {
                entity.HasKey(f => f.Id);
                entity.Property(f => f.CreatedAt);
                entity.Property(f => f.Name).IsRequired();

                entity.HasMany(f => f.Messages)
                    .WithMany()
                    .UsingEntity("FolderMessages");
            });

            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.CreatedAt);

                entity.HasOne(m => m.From)
                    .WithMany()
                    .HasForeignKey("FromId")
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(m => m.To)
                    .WithMany()
                    .UsingEntity("MessageRecipients");
            });
        }
    }
}

