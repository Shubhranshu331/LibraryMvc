using LibraryMvc.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<Library>(_ =>
{
    var library = new Library();

    library.AddBook("Clean Code", "Robert C. Martin");
    library.AddBook("The Pragmatic Programmer", "Andrew Hunt");
    library.AddBook("C# in Depth", "Jon Skeet");
    library.AddBook("Refactoring", "Martin Fowler");
    library.AddBook("Domain-Driven Design", "Eric Evans");
    library.AddMember("Asha");
    library.AddMember("Ravi");
    return library;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

app.Run();

