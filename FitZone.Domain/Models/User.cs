namespace FitZone.Domain.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public string VerificationCode { get; set; }
        public bool IsVerified { get; set; }
        public UserRole Role { get; set; } = UserRole.User;

        public override string? ToString()
        {
            return $"{Username} | {Id} | {Email} | {Password} | {IsActive} | {IsVerified} | {VerificationCode} | {Role}"
            ;
        }
    }

    public enum UserRole
    {
        Admin,
        User
    }
}
