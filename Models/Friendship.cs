using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
//zead
namespace ConnectApp.Models
{

    public class Friendship
    {
        [Key]
        public int FriendshipId { get; set; }

        // FK → User (Sender)
        [Required]
        public int SenderId { get; set; }

        // FK → User (Receiver)
        [Required]
        public int ReceiverId { get; set; }

        [Required]
        public FriendshipStatus Status { get; set; } = FriendshipStatus.Pending;

        public DateTime ActionDate { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(SenderId))]
        public User Sender { get; set; } = null!;

        [ForeignKey(nameof(ReceiverId))]
        public User Receiver { get; set; } = null!;
    }

    public enum FriendshipStatus
    {
        Pending  = 0,
        Accepted = 1,
        Blocked  = 2
    }
}
