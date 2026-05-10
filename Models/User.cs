using System.ComponentModel.DataAnnotations;
//zead
namespace ConnectApp.Models
{

    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "الاسم الكامل مطلوب")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "يجب أن يكون الاسم بين 3 و100 حرف")]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        [StringLength(150)]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty;  // يخزّن الـ Hash المشفّر

        [StringLength(500)]
        [Display(Name = "الصورة الشخصية")]
        public string? ProfilePic { get; set; }

        [Display(Name = "متصل الآن")]
        public bool IsOnline { get; set; } = false;

        public ICollection<Friendship>      SentFriendRequests     { get; set; } = new List<Friendship>();
        public ICollection<Friendship>      ReceivedFriendRequests { get; set; } = new List<Friendship>();
        public ICollection<ChatParticipant> ChatParticipants        { get; set; } = new List<ChatParticipant>();
        public ICollection<Message>         SentMessages            { get; set; } = new List<Message>();
    }
}
