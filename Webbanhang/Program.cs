using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

// 1. ĐĂNG KÝ CÁC DỊCH VỤ VÀO HỆ THỐNG (DI CONTAINER)
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();

// Đăng ký HttpContextAccessor để đọc Session trực tiếp từ file đính kèm _Layout.cshtml
builder.Services.AddHttpContextAccessor();

// Sửa lỗi thiếu dịch vụ Authorization lúc app chạy
builder.Services.AddAuthorization();

// Cấu hình Session lưu trữ giỏ hàng và trạng thái đăng nhập Piggy Jewelry
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tự động đăng xuất / hủy giỏ hàng sau 30 phút không thao tác
    options.Cookie.HttpOnly = true;                 // Bảo mật cookie khỏi các tập lệnh bên ngoài
    options.Cookie.IsEssential = true;              // Đảm bảo session hoạt động chuẩn trên mọi trình duyệt
});

var app = builder.Build();

// 2. CẤU HÌNH PIPELINE XỬ LÝ YÊU CẦU (MIDDLEWARES)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// KÍCH HOẠT SESSION (Bắt buộc phải nằm SAU UseRouting và TRƯỚC UseAuthorization)
app.UseSession();

// Cấu hình quyền và xác thực
app.UseAuthorization();

// Cấu hình đường dẫn mặc định cho Website (Mở đầu sẽ chạy vào HomeController -> Index)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();