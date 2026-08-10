namespace Notes.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        // Failed login attempts counter
        public int FailedLoginAttempts { get; set; }
        // Account blocked until this time
        public DateTime? LockoutEndTime { get; set; }
        public DateTime CreatedDate { get; set; }
        // Navigation Property
        public ICollection<UserNote> Notes { get; set; } = new List<UserNote>();
        public ICollection<UserOtp> UserOtps { get; set; } = new List<UserOtp>();

        // OTP
        public string? LoginOtp { get; set; }
        public DateTime? OtpExpiry { get; set; }
    }
}
