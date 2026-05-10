using Microsoft.EntityFrameworkCore;
using ConnectApp.Models;
//youseef abdalkaream
namespace ConnectApp.Data
{
    // ApplicationDbContext — يرث من DbContext (Lab 5)
    // جميع العلاقات مُعرَّفة بـ Fluent API لضمان دقة الـ Mapping
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // ── DbSets ─────────────────────────────────────────────────────
        public DbSet<User>            Users            { get; set; }
        public DbSet<Friendship>      Friendships      { get; set; }
        public DbSet<Chat>            Chats            { get; set; }
        public DbSet<ChatParticipant> ChatParticipants { get; set; }
        public DbSet<Message>         Messages         { get; set; }

        // ── Fluent API Configuration ────────────────────────────────────
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── User ───────────────────────────────────────────────────
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);
                entity.HasIndex(u => u.Email).IsUnique();   // بريد فريد
                entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
                entity.Property(u => u.Password).IsRequired().HasMaxLength(255);
                entity.Property(u => u.ProfilePic).HasMaxLength(500);
            });

            // ── Friendship (Self-Join on User) ─────────────────────────
            // DeleteBehavior.Restrict على كلا العلاقتين لتجنّب
            // خطأ "multiple cascade paths" في SQL Server
            modelBuilder.Entity<Friendship>(entity =>
            {
                entity.HasKey(f => f.FriendshipId);

                entity.HasOne(f => f.Sender)
                      .WithMany(u => u.SentFriendRequests)
                      .HasForeignKey(f => f.SenderId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(f => f.Receiver)
                      .WithMany(u => u.ReceivedFriendRequests)
                      .HasForeignKey(f => f.ReceiverId)
                      .OnDelete(DeleteBehavior.Restrict);

                // مستخدمان لا يمكنهما إرسال أكثر من طلب صداقة واحد
                entity.HasIndex(f => new { f.SenderId, f.ReceiverId }).IsUnique();

                entity.Property(f => f.Status)
                      .HasConversion<string>()
                      .HasMaxLength(20);
            });

            // ── Chat ───────────────────────────────────────────────────
            modelBuilder.Entity<Chat>(entity =>
            {
                entity.HasKey(c => c.ChatId);
                entity.Property(c => c.Type)
                      .HasConversion<string>()
                      .HasMaxLength(10);
                entity.Property(c => c.GroupName).HasMaxLength(150);

                entity.HasOne(c => c.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(c => c.CreatedByUserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ── ChatParticipant (Many-to-Many: User ↔ Chat) ────────────
            modelBuilder.Entity<ChatParticipant>(entity =>
            {
                entity.HasKey(cp => cp.ChatParticipantId);

                // مستخدم واحد لا يظهر مرتين في نفس المحادثة
                entity.HasIndex(cp => new { cp.ChatId, cp.UserId }).IsUnique();

                entity.HasOne(cp => cp.Chat)
                      .WithMany(c => c.Participants)
                      .HasForeignKey(cp => cp.ChatId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(cp => cp.User)
                      .WithMany(u => u.ChatParticipants)
                      .HasForeignKey(cp => cp.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Message ────────────────────────────────────────────────
            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(m => m.MessageId);
                entity.Property(m => m.Content).IsRequired().HasMaxLength(4000);
                entity.Property(m => m.MsgType)
                      .HasConversion<string>()
                      .HasMaxLength(10);

                // Message ↔ Chat
                entity.HasOne(m => m.Chat)
                      .WithMany(c => c.Messages)
                      .HasForeignKey(m => m.ChatId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Message ↔ Sender
                entity.HasOne(m => m.Sender)
                      .WithMany(u => u.SentMessages)
                      .HasForeignKey(m => m.SenderId)
                      .OnDelete(DeleteBehavior.Restrict);

                // ── Self-Join: علاقة الرد على الرسائل ──────────────────
                // ParentMessageId → nullable (null = رسالة رئيسية)
                entity.HasOne(m => m.ParentMessage)
                      .WithMany(m => m.Replies)
                      .HasForeignKey(m => m.ParentMessageId)
                      .OnDelete(DeleteBehavior.NoAction)   // تجنّب الدورات
                      .IsRequired(false);

                // فهرس لتسريع استعلامات "جلب رسائل محادثة مرتبة زمنياً"
                entity.HasIndex(m => new { m.ChatId, m.SentAt });
            });
        }
    }
}
