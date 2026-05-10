using Microsoft.EntityFrameworkCore;
using ConnectApp.Data; // تأكد أن هذا هو اسم الـ namespace الخاص بالـ Context لديك

var builder = WebApplication.CreateBuilder(args);

// 1. إضافة خدمة قاعدة البيانات
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddSignalR();
// 2. إضافة خدمات الـ Session (مهمة جداً للـ Login)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// أضف هذا السطر لتفعيل الوصول إلى HttpContext من داخل الـ Views
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else { 
app.UseDeveloperExceptionPage(); // هذا سيظهر لك سطر الخطأ بدلاً من صفحة 500 الصماء
                                         
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 3. تفعيل الـ Session والـ Authorization
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

// 4. جعل اللوجن هو الصفحة الافتتاحية
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();
// --- في قسم الخدمات (قبل var app = builder.Build();) ---


// --- في قسم الـ Middleware (تحت app.MapControllerRoute) ---
app.MapHub<ConnectApp.Hubs.ChatHub>("/chatHub");

app.Run();