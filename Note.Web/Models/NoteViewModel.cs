using System.ComponentModel.DataAnnotations;

namespace Note.Web.Models
{
    public class NoteViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter titile.")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Please give description.")]
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
