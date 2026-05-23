using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // Thêm dòng này để dùng được Session

namespace Webbanhang.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // XỬ LÝ ĐĂNG NHẬP
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Tạm thời giả lập: Bất kỳ tài khoản nào bấm đăng nhập cũng sẽ thành Admin
            HttpContext.Session.SetString("UserRole", "Admin");
            HttpContext.Session.SetString("Username", "Admin");

            // Đăng nhập xong quay về trang chủ
            return RedirectToAction("Index", "Home");
        }

        // XỬ LÝ ĐĂNG XUẤT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Xóa sạch Session khi đăng xuất
            return RedirectToAction("Index", "Home");
        }
    }
}