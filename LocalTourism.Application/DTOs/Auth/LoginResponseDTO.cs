namespace LocalTourism.Application.DTOs.Auth
{
    public class LoginResponseDTO
    {
        public string Token { get; set; } = string.Empty;
        public int Id { get; set; }     
        public int CustomerId { get; set; } 
        public int BusinessId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public byte Role { get; set; }
    }
}