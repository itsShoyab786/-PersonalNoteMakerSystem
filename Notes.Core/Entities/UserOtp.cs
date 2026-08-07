namespace Notes.Core.Entities
{
    public class UserOtp
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string OTP { get; set; } = string.Empty;
        public DateTime ExpiryTime { get; set; }
        public bool IsUsed { get; set; }
        public User User { get; set; } = null!;
    }
}
