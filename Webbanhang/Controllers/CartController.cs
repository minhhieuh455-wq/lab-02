using Microsoft.AspNetCore.Mvc;
using Webbanhang.Models;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;

namespace Webbanhang.Controllers
{
    public class CartController : Controller
    {
        private const string CART_KEY = "PiggyCart";

        // TẠO DANH SÁCH SẢN PHẨM GIẢ LẬP (Thay thế cho Database)
        private static List<Product> ProductList = new List<Product>
        {
            new Product { Id = 1, Name = "Nhẫn Kim Cương", Price = 5000000, ImageUrl = "nhan.jpg" },
            new Product { Id = 2, Name = "Dây Chuyền Vàng", Price = 3000000, ImageUrl = "daychuyen.jpg" }
        };

        private List<CartItem> GetCartItems()
        {
            var sessionData = HttpContext.Session.GetString(CART_KEY);
            return sessionData == null ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(sessionData);
        }

        private void SaveCartItems(List<CartItem> cart)
        {
            var sessionData = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CART_KEY, sessionData);
        }

        public IActionResult Index()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        public IActionResult AddToCart(int id)
        {
            // Thay vì dùng _context, ta dùng ProductList đã tạo ở trên
            var product = ProductList.FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.ProductId == id);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            SaveCartItems(cart);
            return RedirectToAction("Index");
        }

        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                cart.Remove(item);
                SaveCartItems(cart);
            }
            return RedirectToAction("Index");
        }

        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null && quantity > 0)
            {
                item.Quantity = quantity;
                SaveCartItems(cart);
            }
            return RedirectToAction("Index");
        }
    }
}