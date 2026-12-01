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

        public IActionResult Details(int id)
        {
            Book? book = _library.FindBook(id);
            if (book == null) return NotFound();

            var model = new BookDetailsViewModel
            {
                Book = book,
                History = _library.GetHistory(id),
                Today = _library.Today
            };
            return View(model);
        }


        [HttpGet]
        public IActionResult Create() => View(new BookFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]


        public IActionResult Create(BookFormViewModel form)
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            try
            {
                _library.RemoveBook(id);
                TempData["Success"] = "Book deleted.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Book? book = _library.FindBook(id);
            if (book == null) return NotFound();

            return View(new BookFormViewModel { Title = book.Title, Author = book.Author });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, BookFormViewModel form)
        {
            if (!ModelState.IsValid) return View(form);

            try
            {
                _library.UpdateBook(id, form.Title, form.Author);
                TempData["Success"] = "Book updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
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
