namespace Webbanhang.Models
{
    public class User
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        // Hãy chắc chắn rằng dòng này đã có trong file của bạn
        public string PhoneNumber { get; set; }
    }
}