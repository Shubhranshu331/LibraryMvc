using Microsoft.AspNetCore.Mvc;
using LibraryMvc.Models;
using LibraryMvc.ViewModels;


namespace LibraryMvc.Controllers
{
    public class BooksController : Controller
    {
        private readonly Library _library;
        public BooksController(Library library)
        {
            _library = library;
        }

        public IActionResult Index(string? q)
        {
            List<Book> books = string.IsNullOrWhiteSpace(q)
                ? _library.Books.ToList()
                : _library.Search(q);

            var model = new BookListViewModel
            {
                Query = q,
                Books = books,
                Today = _library.Today
            };

            return View(model);
        }


        [HttpGet]
        public IActionResult Create() => View(new BookFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]


        public IActionResult Create (BookFormViewModel form)
        {
            if (!ModelState.IsValid) return View(form);

            try
            {
                Book book = _library.AddBook(form.Title, form.Author);

                TempData["Success"] = $"Added '{book.Title}'.";

                return RedirectToAction(nameof(Index));
            }

            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(form);
            }
        }
    }
}
