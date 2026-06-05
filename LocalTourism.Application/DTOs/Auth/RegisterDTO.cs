namespace LocalTourism.Application.DTOs.Auth
{
    public class RegisterDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int Role { get; set; } // 1: Admin, 2: Business, 3: Customer
    }
}