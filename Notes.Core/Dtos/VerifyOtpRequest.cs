namespace Notes.Core.Dtos
{
    public class VerifyOtpRequest
    {
        public int UserId { get; set; }
        public string OTP { get; set; } = string.Empty;
    }
}
