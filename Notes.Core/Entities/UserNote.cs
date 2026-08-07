namespace Notes.Core.Entities
{
    public class UserNote
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        // Foreign Key
        public int UserId { get; set; }
        // Navigation
        public User User { get; set; } = null!;
    }
}
