using System.ComponentModel.DataAnnotations;

namespace LibraryMvc.ViewModels
{
    public class MemberFormViewModels
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50)]
        public string Name { get; set; } = "";
    }
}
