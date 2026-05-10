using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConnectApp.Models
{
    //hossam

    public class Chat
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ChatId { get; set; }

        [Required]
        public ChatType Type { get; set; } = ChatType.Direct;

        [StringLength(150)]
        [Display(Name = "اسم المجموعة")]
        public string? GroupName { get; set; }


        [StringLength(500)]
        public string? GroupAvatarPath { get; set; }

        public int? CreatedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(CreatedByUserId))]
        public User? CreatedByUser { get; set; }

        public ICollection<ChatParticipant> Participants { get; set; } = new List<ChatParticipant>();
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }

    public enum ChatType
    {
        Direct = 0,
        Group = 1
    }
}
