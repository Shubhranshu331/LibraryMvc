using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using LibraryMvc.Models;

namespace LibraryMvc.ViewModels
{
    public class BorrowViewModel
    {
        [Required(ErrorMessage = "Pick a member.")]
        public int? MemberId { get; set; }

        [Required(ErrorMessage ="Pick a book.")]
        public int? BookId { get; set; }

        public List<SelectListItem> Members { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Books { get; set; } = new List<SelectListItem>();
    }

    public class OverdueRow
    {
        public Book Book { get; set; } = null!;
        public decimal Fee { get; set; }
    }

    public class OverdueViewModel
    {
        public DateTime Today { get; set; }
        public List<OverdueRow> Rows { get; set; } = new List<OverdueRow>();
    }
}
