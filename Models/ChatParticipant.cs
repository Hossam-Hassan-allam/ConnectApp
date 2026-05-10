using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
//"Chats" and "Users." hossam
namespace ConnectApp.Models
{

    public class ChatParticipant
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ChatParticipantId { get; set; }

        [Required]
        public int ChatId { get; set; }

        [Required]
        public int UserId { get; set; }


        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public bool IsAdmin { get; set; } = false;

        [ForeignKey(nameof(ChatId))]
        public Chat Chat { get; set; } = null!;

        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;
    }
}