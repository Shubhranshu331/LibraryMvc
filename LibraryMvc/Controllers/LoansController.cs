using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using LibraryMvc.Models;
using LibraryMvc.ViewModels;

namespace LibraryMvc.Controllers
{
    public class LoansController : Controller
    {
        private readonly Library _library;

        public LoansController(Library library) => _library = library;

        [HttpGet]
        public IActionResult Borrow(int? bookId)
        {
            var model = new BorrowViewModel { BookId = bookId };
            FillLists(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Borrow(BorrowViewModel form)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _library.Borrow(form.MemberId!.Value, form.BookId!.Value);
                    TempData["Success"] = $"Borrowed. Due in {Library.LoanDays} days.";

                    return RedirectToAction("Index", "Books");
                }
                catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
            }

            FillLists(form);
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Return(int id)
        {
            try
            {
                decimal fee = _library.Return(id);
                TempData["Success"] = fee > 0
                ? $"Returned. Late fee: Rs {fee:F2}"
                    : "Returned on time.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index", "Books");
        }

        public IActionResult Overdue()
        {
            var model = new OverdueViewModel
            {
                Today = _library.Today,

                Rows = _library.GetOverdueBooks()
                .Select(b => new OverdueRow { Book = b, Fee = _library.CalculateLateFee(b) })
                .ToList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SkipDays(int days)
        {
            _library.Today = _library.Today.AddDays(days);
            TempData["Success"] = $"Today is now {_library.Today:dd-MMM-yyyy}.";
            return RedirectToAction(nameof(Overdue));
        }

        private void FillLists(BorrowViewModel model)
        {
            model.Members = _library.Members
                .Select(m => new SelectListItem($"{m.Name} ({m.Borrowed.Count}/{Member.MaxBooks})", m.Id.ToString()))
                .ToList();

            model.Books = _library.Books
                .Where(b => b.IsAvailable)
                .Select(b => new SelectListItem($"{b.Title} - {b.Author}", b.Id.ToString()))
                .ToList();
        }
    }
}
