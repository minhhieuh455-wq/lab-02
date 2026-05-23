using Microsoft.AspNetCore.Mvc;
using Webbanhang.Models;
using System.IO; // Bắt buộc thêm để xử lý đọc/ghi file trên ổ đĩa

namespace Webbanhang.Controllers
{
    public class ProductController : Controller
    {
        // Danh sách static lưu trong bộ nhớ máy để có thể thêm, xóa, sửa trực tiếp
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Nhẫn Vàng Cưới Piggy", Price = 5500000, ImageUrl = "nhan-vang.jpg", Description = "Nhẫn vàng 18K tinh xảo, biểu tượng của tình yêu vĩnh cửu.", CategoryId = 1 },
            new Product { Id = 2, Name = "Dây Chuyền Bạc Trái Tim", Price = 450000, ImageUrl = "day-chuyen.jpg", Description = "Dây chuyền bạc Ý 925 chế tác thủ công tỉ mỉ.", CategoryId = 2 },
            new Product { Id = 3, Name = "Vòng Tay Tỳ Hưu May Mắn", Price = 1200000, ImageUrl = "vong-tay.jpg", Description = "Vòng tay đá tự nhiên kết hợp charm Tỳ Hưu hút tài lộc.", CategoryId = 3 },
            new Product { Id = 4, Name = "Bông Tai Đính Đá Sapphire", Price = 850000, ImageUrl = "bong-tai.jpg", Description = "Bông tai bạc đính đá Sapphire xanh thanh lịch, quý phái.", CategoryId = 2 },
            new Product { Id = 5, Name = "Vòng Cổ Ngọc Trai Quý Phái", Price = 3200000, ImageUrl = "vong-co.jpg", Description = "Vòng cổ chế tác kết hợp ngọc trai cao cấp và họa tiết lá xanh cuốn hút.", CategoryId = 2 },
            new Product { Id = 6, Name = "Mặt Dây Chuyền Trái Tim Hồng", Price = 650000, ImageUrl = "mat-day-chuyen.jpg", Description = "Mặt dây chuyền vàng hồng đính đá thạch anh hình trái tim lãng mạn.", CategoryId = 2 }
        };

        // Khai báo dịch vụ để định vị đường dẫn thư mục wwwroot của dự án
        private readonly IWebHostEnvironment _webHostEnvironment;

        // Hàm khởi tạo để hệ thống tự động truyền (Inject) cấu hình môi trường vào
        public ProductController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. TRANG DANH SÁCH SẢN PHẨM (Có thêm nút Quản Lý)
        public IActionResult Index(int? categoryId)
        {
            var result = _products;
            if (categoryId.HasValue)
            {
                result = _products.Where(p => p.CategoryId == categoryId.Value).ToList();
            }
            return View(result);
        }

        // 2. TRANG XEM CHI TIẾT
        public IActionResult Detail(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        // 3. CHỨC NĂNG THÊM MỚI (GET: Hiển thị form)
        public IActionResult Create()
        {
            return View();
        }

        // CHỨC NĂNG THÊM MỚI (POST: Nhận dữ liệu và file ảnh từ form gửi lên)
        [HttpPost]
        public async Task<IActionResult> Create(Product product, IFormFile ImageUpload)
        {
            if (string.IsNullOrEmpty(product.Name))
            {
                ModelState.AddModelError("", "Tên sản phẩm không được để trống!");
                return View(product);
            }

            // XỬ LÝ TẢI FILE ẢNH LÊN MÁY TÍNH
            if (ImageUpload != null && ImageUpload.Length > 0)
            {
                // Tìm đường dẫn vật lý tới thư mục wwwroot/images
                string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "images");

                // Tạo tên file ngẫu nhiên độc nhất (bằng cách ghép mã Guid_tênfile) để tránh trùng lặp ảnh trùng tên
                string uniqueImageName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(ImageUpload.FileName);

                // Đường dẫn đầy đủ để lưu file ảnh
                string filePath = Path.Combine(uploadDir, uniqueImageName);

                // Lưu file vật lý vào thư mục images
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageUpload.CopyToAsync(fileStream);
                }

                // Gán tên file đã tạo ngẫu nhiên vào dữ liệu ImageUrl của sản phẩm
                product.ImageUrl = uniqueImageName;
            }
            else
            {
                // Nếu người dùng không chọn file ảnh nào, lấy ảnh mặc định
                product.ImageUrl = "nhan-vang.jpg";
            }

            // Tự động tăng Id
            product.Id = _products.Max(p => p.Id) + 1;

            _products.Add(product);
            return RedirectToAction("Index");
        }

        // 4. CHỨC NĂNG SỬA SẢN PHẨM (GET: Lấy thông tin cũ hiển thị lên form)
        public IActionResult Edit(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        // CHỨC NĂNG SỬA SẢN PHẨM (POST: Cập nhật dữ liệu mới)
        [HttpPost]
        public async Task<IActionResult> Edit(Product updatedProduct, IFormFile ImageUpload)
        {
            var product = _products.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (product == null) return NotFound();

            // XỬ LÝ TẢI FILE ẢNH MỚI (Nếu có chọn ảnh thay thế ảnh cũ)
            if (ImageUpload != null && ImageUpload.Length > 0)
            {
                string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                string uniqueImageName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(ImageUpload.FileName);
                string filePath = Path.Combine(uploadDir, uniqueImageName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageUpload.CopyToAsync(fileStream);
                }

                // Cập nhật đường dẫn ảnh mới
                product.ImageUrl = uniqueImageName;
            }
            else
            {
                // Nếu không chọn ảnh mới, giữ nguyên ảnh cũ không đổi
                // Nếu form Edit của bạn có ô nhập text ẩn lưu ImageUrl thì dùng: product.ImageUrl = updatedProduct.ImageUrl;
            }

            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Description = updatedProduct.Description;
            product.CategoryId = updatedProduct.CategoryId;

            return RedirectToAction("Index");
        }

        // 5. CHỨC NĂNG XÓA SẢN PHẨM
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
            return RedirectToAction("Index");
        }
    }
}