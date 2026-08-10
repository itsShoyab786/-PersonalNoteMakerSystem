namespace Note.Web.Models
{
    public class PaginationViewModel
    {
        public List<NoteViewModel> Items { get; set; }
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }
    }
}
