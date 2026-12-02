using System.ComponentModel.DataAnnotations;
using LibraryMvc.Models;

namespace LibraryMvc.ViewModels
{
    public class MemberFormViewModels
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50)]
        public string Name { get; set; } = "";
    }

    public class MemberDetailsViewModel
    {
        public Member Member { get; set; } = null!;
        public List<LoanRecord> History { get; set; } = new List<LoanRecord>();
        public DateTime Today { get; set; }

        public decimal TotalFees => History.Sum(r => r.LateFee);
    }
}
