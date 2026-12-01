using System.ComponentModel.DataAnnotations;
using LibraryMvc.Models;

namespace LibraryMvc.ViewModels
{
    public class BookListViewModel
    {
        public string? Query { get; set; }
        public List<Book> Books { get; set; } = new List<Book>();
        public DateTime Today { get; set; }
    }

    public class BookFormViewModel
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100)]
        public string Title { get; set; } = "";
        [Required(ErrorMessage = "Author is required.")]
        [StringLength(60)]
        public string Author { get; set; } = "";
    }

    public class BookDetailsViewModel
    {
        public Book Book { get; set; } = null!;
        public List<LoanRecord> History { get; set; } = new List<LoanRecord>();
        public DateTime Today { get; set; }
    }
}