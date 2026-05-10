using ConnectApp.Data;
using ConnectApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace ConnectApp.Controllers
{
    public class FriendsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public FriendsController(ApplicationDbContext db)
        {
            _db = db;
        }
        private int GetCurrentUserId()
        {
            // جلب المعرف من السيزون كما تفعل في باقي الدوال
            return HttpContext.Session.GetInt32("UserId") ?? 0;
        }
        //حسام 
        // 1. صفحة البحث لإرسال طلب صداقة (Send Request View)
        public async Task<IActionResult> FindUsers()
        {
            int myId = GetCurrentUserId();
            // جلب كل المستخدمين ما عدا أنا
            var users = await _db.Users.Where(u => u.UserId != myId).ToListAsync();
            return View(users);
        }
        //حسام 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendRequestTask(int receiverId)
        {
            int senderId = GetCurrentUserId();

            // 1. نبحث عن أي سجل "صداقة" موجود فعلياً بين الطرفين في قاعدة البيانات
            var existingFriendship = await _db.Friendships.FirstOrDefaultAsync(f =>
                (f.SenderId == senderId && f.ReceiverId == receiverId) ||
                (f.SenderId == receiverId && f.ReceiverId == senderId));

            // 2. إذا لم يوجد سجل أبداً، ننشئ واحداً جديداً
            if (existingFriendship == null)
            {
                var friendship = new Friendship
                {
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    Status = FriendshipStatus.Pending,
                    ActionDate = DateTime.UtcNow
                };
                _db.Friendships.Add(friendship);
            }
            else
            {
                existingFriendship.SenderId = senderId; // أنت الآن المرسل الجديد
                existingFriendship.ReceiverId = receiverId;
                existingFriendship.Status = FriendshipStatus.Pending;
                existingFriendship.ActionDate = DateTime.UtcNow;

                _db.Friendships.Update(existingFriendship);
            }

            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = "تم إرسال طلب الصداقة!";

            return RedirectToAction(nameof(FindUsers));
        }
        //ذياد
        // 2. صفحة استقبال الطلبات وقبولها (Pending Requests View)
        public async Task<IActionResult> ManageRequests()
        {
            int myId = GetCurrentUserId();
            // جلب الطلبات المرسلة إليّ فقط والحالة "معلق"
            var requests = await _db.Friendships
                .Include(f => f.Sender)
                .Where(f => f.ReceiverId == myId && f.Status == FriendshipStatus.Pending)
                .ToListAsync();
            return View(requests);
        }
        //ذياد
        [HttpPost] // مهمة القبول
        public async Task<IActionResult> AcceptRequestTask(int friendshipId)
        {
            var friendship = await _db.Friendships.FindAsync(friendshipId);
            if (friendship != null)
            {
                friendship.Status = FriendshipStatus.Accepted;
                friendship.ActionDate = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageRequests));
        }
        //معاذ
        // 3. صفحة قائمة الأصدقاء للحذف (Remove Friend View)
        public async Task<IActionResult> MyFriends()
        {
            int myId = GetCurrentUserId(); // تجلب القيمة من السيزون

            var friends = await _db.Friendships
                .Include(f => f.Sender)
                .Include(f => f.Receiver)
                .Where(f => (f.SenderId == myId || f.ReceiverId == myId) && f.Status == FriendshipStatus.Accepted)
                .ToListAsync();

            ViewBag.CurrentUserId = myId; // نرسل الـ ID هنا
            return View(friends);
        }
        //معاذ
        [HttpPost] // مهمة الحذف
        public async Task<IActionResult> RemoveFriendTask(int friendshipId)
        {
            var friendship = await _db.Friendships.FindAsync(friendshipId);
            if (friendship != null)
            {
                _db.Friendships.Remove(friendship);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(MyFriends));
        }
        //حسام 
        [HttpGet]
        // الصفحة الرئيسية للأصدقاء والمحادثات
        public async Task<IActionResult> Chats()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // جلب الأصدقاء المقبولين فقط (سواء كنت أنت الراسل أو المستقبل)
            var friends = await _db.Friendships
                .Where(f => (f.SenderId == userId || f.ReceiverId == userId) && f.Status == FriendshipStatus.Accepted)
                .Select(f => f.SenderId == userId ? f.Receiver : f.Sender)
                .ToListAsync();

            return View(friends);
        }
        //حسام
        //to sve chats in db
        [HttpGet]
        public async Task<IActionResult> GetChatHistory(int receiverId)
        {
            var senderId = HttpContext.Session.GetInt32("UserId");
            if (senderId == null) return BadRequest();

            // 1. البحث عن محادثة ثنائية تجمع المستخدمين الاثنين فقط
            var chat = await _db.Chats
                .Include(c => c.Messages)
                .Where(c => c.Type == ChatType.Direct)
                .FirstOrDefaultAsync(c => c.Participants.Any(p => p.UserId == senderId) &&
                                          c.Participants.Any(p => p.UserId == receiverId));

            // 2. إذا لم توجد محادثة سابقة، ننشئ واحدة جديدة
            if (chat == null)
            {
                chat = new Chat
                {
                    Type = ChatType.Direct,
                    CreatedAt = DateTime.Now,
                    Participants = new List<ChatParticipant>
            {
                new ChatParticipant { UserId = (int)senderId },
                new ChatParticipant { UserId = receiverId }
            }
                };
                _db.Chats.Add(chat);
                await _db.SaveChangesAsync();
            }

            // 3. إرجاع الرسائل مرتبة زمنياً
            var history = chat.Messages
                .OrderBy(m => m.SentAt)
                .Select(m => new {
                    senderId = m.SenderId,
                    content = m.Content,
                    chatId = m.ChatId
                }).ToList();

            return Json(new { chatId = chat.ChatId, messages = history });
        }
    }

}
