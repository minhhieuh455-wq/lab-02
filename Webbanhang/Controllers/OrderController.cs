using Microsoft.AspNetCore.Mvc;

public class OrderController : Controller
{
    [HttpPost]
    public IActionResult ProcessCheckout(string FullName, string Address, string PaymentMethod)
    {
        // Giả lập lưu đơn hàng vào DB ở đây
        // Sau đó xóa giỏ hàng
        HttpContext.Session.Remove("PiggyCart");

        // Chuyển hướng đến trang thành công
        return RedirectToAction("Success");
    }

    // Action này trả về view hiển thị thông báo thành công
    public IActionResult Success()
    {
        return View();
    }
}