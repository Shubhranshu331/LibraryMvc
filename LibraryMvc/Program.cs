using LibraryMvc.Models;

namespace LibraryMvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}




Private static field _nextId, starting at 1001.
Private readonly List<Book> _borrowed.
Public constant int MaxBooks = 3.
Read-only properties: int Id, string Name.
Property IReadOnlyList<Book> Borrowed that exposes _borrowed.
Computed property bool CanBorrow that is true when _borrowed.Count < MaxBooks.
Constructor Member(string name) that throws ArgumentException for an empty name, assigns Id, and stores the trimmed name.
internal methods void AddBook(Book book) and void RemoveBook(Book book).







namespace LibraryMvc.Models
{
    // A Member has a name and the list of books they currently hold.
    public class Member
    {
        // Shared counter so every member gets a unique ID (starts at 1001).
        private static int _nextId = 1001;

        // Private list: outsiders can't add or remove books directly.
        private readonly List<Book> _borrowed = new List<Book>();

        // "const": the 3-book limit is one fixed rule in one place.
        public const int MaxBooks = 3;

        public int Id { get; }
        public string Name { get; }

        // Read-only view of the list so others can look but not change it.
        public IReadOnlyList<Book> Borrowed => _borrowed;

        // True while the member holds fewer than 3 books.
        public bool CanBorrow => _borrowed.Count < MaxBooks;

        // Constructor: refuses an empty name.
        public Member(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Member name is required.");

            Id = _nextId++;
            Name = name.Trim();
        }

        // Only the Library calls these, so the member's list and the book stay in sync.
        internal void AddBook(Book book) => _borrowed.Add(book);

        internal void RemoveBook(Book book) => _borrowed.Remove(book);
    }
}