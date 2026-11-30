using Microsoft.AspNetCore.Mvc;
using LibraryMvc.ViewModels;
using LibraryMvc.Models;

namespace LibraryMvc.Controllers
{
    public class MembersController : Controller
    {
        private readonly Library _library;

        public MembersController(Library library) => _library = library;

        public IActionResult Index() => View(_library.Members.ToList());

        [HttpGet]
        public IActionResult Create() => View(new MemberFormViewModels());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MemberFormViewModels form)
        {
            if (!ModelState.IsValid) return View(form);
            Member member = _library.AddMember(form.Name);
            TempData["Success"] = $"Welcome, {member.Name} (ID {member.Id})";

            return RedirectToAction(nameof(Index));


        }
    }
}
