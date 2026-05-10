using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
//hossam
namespace ConnectApp.Models
{

    public class Message
    {
        [Key]
        public int MessageId { get; set; }

        // FK → Chat
        [Required]
        public int ChatId { get; set; }

        // FK → User (Sender)
        [Required]
        public int SenderId { get; set; }

        [Required(ErrorMessage = "محتوى الرسالة مطلوب")]
        [StringLength(4000, ErrorMessage = "الرسالة طويلة جداً")]
        [Display(Name = "الرسالة")]
        public string Content { get; set; } = string.Empty;

        [Required]
        public MessageType MsgType { get; set; } = MessageType.Text;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;

        // FK → Message (Self-Join) — null إذا كانت رسالة رئيسية
        public int? ParentMessageId { get; set; }

        // ── Navigation Properties ──────────────────────────────────────
        [ForeignKey(nameof(ChatId))]
        public Chat Chat { get; set; } = null!;

        [ForeignKey(nameof(SenderId))]
        public User Sender { get; set; } = null!;

        // Self-referencing: الرسالة الأصلية المُردّ عليها
        [ForeignKey(nameof(ParentMessageId))]
        public Message? ParentMessage { get; set; }

        // الردود على هذه الرسالة (عكس Self-Join)
        public ICollection<Message> Replies { get; set; } = new List<Message>();
    }

    public enum MessageType
    {
        Text  = 0,
        Image = 1,
        Audio = 2
    }
}
