using ConnectApp.Models;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using ConnectApp.Data; // تأكد من إضافة الـ namespace الخاص بـ ApplicationDbContext
using Microsoft.EntityFrameworkCore;
//hossam
namespace ConnectApp.Hubs
{
    public class ChatHub : Hub
    {
        // 1. تعريف المتغير الخاص بقاعدة البيانات
        private readonly ApplicationDbContext _db;

        // قاموس لتخزين الـ ConnectionId الخاص بكل مستخدم
        private static readonly ConcurrentDictionary<string, string> UserConnections = new ConcurrentDictionary<string, string>();

        // 2. حقن قاعدة البيانات عبر الـ Constructor (Dependency Injection)
        public ChatHub(ApplicationDbContext db)
        {
            _db = db;
        }

        // 1. عند اتصال المستخدم بالـ Hub
        public override async Task OnConnectedAsync()
        {
            var userId = Context.GetHttpContext()?.Session.GetInt32("UserId")?.ToString();

            if (userId != null)
            {
                // نربط الـ UserId بالـ ConnectionId الحالي
                UserConnections[userId] = Context.ConnectionId;
            }

            await base.OnConnectedAsync();
        }

        // 2. ميثود إرسال الرسالة (توجيه لشخص محدد وحفظها في قاعدة البيانات)
        public async Task SendMessage(int chatId, string receiverId, string message)
        {
            var senderIdStr = Context.GetHttpContext()?.Session.GetInt32("UserId").ToString();
            if (string.IsNullOrEmpty(senderIdStr)) return;

            // إنشاء كائن الرسالة الجديد
            var newMessage = new Message
            {
                ChatId = chatId,
                SenderId = int.Parse(senderIdStr),
                Content = message,
                SentAt = DateTime.Now // أو Timestamp حسب المسمى في موديل Message الخاص بك
            };

            // 3. حفظ الرسالة فعلياً في قاعدة البيانات باستخدام _db
            _db.Messages.Add(newMessage);
            await _db.SaveChangesAsync();

            // نرسل الـ ChatId أيضاً في الـ SignalR لنتأكد أن الرسالة تظهر في المكان الصحيح
            if (UserConnections.TryGetValue(receiverId, out var connectionId))
            {
                await Clients.Client(connectionId).SendAsync("ReceiveMessage", senderIdStr, message, chatId);
            }
            await Clients.Caller.SendAsync("ReceiveMessage", senderIdStr, message, chatId);
        }

        // 3. عند قطع الاتصال
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.GetHttpContext()?.Session.GetInt32("UserId")?.ToString();

            if (userId != null)
            {
                // إزالة المستخدم من القائمة
                UserConnections.TryRemove(userId, out _);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
