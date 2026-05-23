using Microsoft.AspNetCore.Mvc;
using Webbanhang.Models;
using System.Diagnostics;

namespace Webbanhang.Controllers
{
    public class HomeController : Controller
    {
        private static List<Product> GetMockProducts()
        {
            return new List<Product>
            {
                // 3 sản phẩm cũ
                new Product { Id = 1, Name = "Nhẫn Vàng Cưới Piggy", Price = 5500000, ImageUrl = "nhan-vang.jpg", Description = "Nhẫn vàng 18K cao cấp", CategoryId = 1 },
                new Product { Id = 2, Name = "Dây Chuyền Bạc Trái Tim", Price = 450000, ImageUrl = "day-chuyen.jpg", Description = "Dây chuyền bạc 925 đính đá", CategoryId = 2 },
                new Product { Id = 3, Name = "Vòng Tay Tỳ Hưu May Mắn", Price = 1200000, ImageUrl = "vong-tay.jpg", Description = "Vòng tay phong thủy mạ vàng", CategoryId = 3 },
                
                // THÊM 3 SẢN PHẨM MỚI (Tên file ảnh khớp chính xác với hình bạn gửi)
                new Product { Id = 4, Name = "Bông Tai Đính Đá Sapphire", Price = 850000, ImageUrl = "bong-tai.jpg", Description = "Bông tai bạc đính đá Sapphire xanh thanh lịch", CategoryId = 2 },
                new Product { Id = 5, Name = "Vòng Cổ Ngọc Trai Quý Phái", Price = 3200000, ImageUrl = "vong-co.jpg", Description = "Vòng cổ chế tác kết hợp ngọc trai tinh tế", CategoryId = 2 },
                new Product { Id = 6, Name = "Mặt Dây Chuyền Trái Tim Hồng", Price = 650000, ImageUrl = "mat-day-chuyen.jpg", Description = "Mặt dây chuyền vàng hồng đính đá thạch anh", CategoryId = 2 }
            };
        }

        public IActionResult Index()
        {
            var products = GetMockProducts();
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}