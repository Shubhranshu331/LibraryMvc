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

        public IActionResult Details(int id)
        {
            Member? member = _library.FindMember(id);
            if (member == null) return NotFound();

            var model = new MemberDetailsViewModel
            {
                Member = member,
                History = _library.GetMemberHistory(id),
                Today = _library.Today
            };
            return View(model);
        }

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
