using Library.MVC.Models.Entities;
using Library.MVC.Services;
using Microsoft.EntityFrameworkCore;

namespace Library.MVC.Data.Seeding;

public static class DbSeeder
{
    public static async Task SeedAsync(LibraryDbContext db, ILogger? logger = null)
    {
        if (await db.Books.AnyAsync())
        {
            logger?.LogInformation("Database already contains data — seeding skipped.");
            return;
        }

        var categories = new List<Category>
        {
            new() { Name = "Programming" },
            new() { Name = "Fiction" },
            new() { Name = "History" },
            new() { Name = "Science" },
            new() { Name = "Business" },
            new() { Name = "Art & Design" }
        };

        var publishers = new List<Publisher>
        {
            new() { Name = "Prentice Hall" },
            new() { Name = "Addison-Wesley" },
            new() { Name = "O'Reilly Media" },
            new() { Name = "Penguin Books" },
            new() { Name = "MIT Press" }
        };

        var shelves = new List<Shelf>
        {
            new() { Code = "A-01", FloorNumber = 1, Description = "Computer science" },
            new() { Code = "A-02", FloorNumber = 1, Description = "Programming languages" },
            new() { Code = "B-01", FloorNumber = 2, Description = "Fiction" },
            new() { Code = "C-01", FloorNumber = 3, Description = "History & biography" },
            new() { Code = "D-01", FloorNumber = 4, Description = "Science & technology" }
        };

        var authors = new List<Author>
        {
            new() { Name = "Robert C. Martin", BirthYear = 1952, Bio = "Software engineer and author of Clean Code." },
            new() { Name = "Martin Fowler", BirthYear = 1963, Bio = "Author and speaker on software design." },
            new() { Name = "Yuval Noah Harari", BirthYear = 1976, Bio = "Historian and professor at the Hebrew University of Jerusalem." },
            new() { Name = "Isaac Asimov", BirthYear = 1920, Bio = "Science fiction writer and biochemist." },
            new() { Name = "Erich Gamma", BirthYear = 1961, Bio = "One of the Gang of Four." },
            new() { Name = "J.K. Rowling", BirthYear = 1965, Bio = "British author of the Harry Potter series." },
            new() { Name = "Andrew Hunt", BirthYear = 1964, Bio = "Co-author of The Pragmatic Programmer." },
            new() { Name = "Thomas H. Cormen", BirthYear = 1956, Bio = "Professor and algorithms researcher." },
            new() { Name = "Don Norman", BirthYear = 1935, Bio = "Cognitive scientist and design theorist." }
        };

        await db.Categories.AddRangeAsync(categories);
        await db.Publishers.AddRangeAsync(publishers);
        await db.Shelves.AddRangeAsync(shelves);
        await db.Authors.AddRangeAsync(authors);
        await db.SaveChangesAsync();

        Category Cat(string name) => categories.Single(c => c.Name == name);
        Publisher Pub(string name) => publishers.Single(p => p.Name == name);
        Author Author(string name) => authors.Single(a => a.Name == name);

        var books = new List<Book>
        {
            new()
            {
                Title = "Clean Code", Isbn = "9780132350884", PublishedYear = 2008, Pages = 464,
                Category = Cat("Programming"), Publisher = Pub("Prentice Hall"), Shelf = shelves[1],
                Description = "A handbook of agile software craftsmanship: naming, functions, tests and clean design.",
                BookAuthors = { new() { Author = Author("Robert C. Martin") } }
            },
            new()
            {
                Title = "Refactoring", Isbn = "9780134757599", PublishedYear = 2018, Pages = 448,
                Category = Cat("Programming"), Publisher = Pub("Addison-Wesley"), Shelf = shelves[1],
                Description = "Improving the design of existing code with small, safe, behaviour-preserving steps.",
                BookAuthors = { new() { Author = Author("Martin Fowler") } }
            },
            new()
            {
                Title = "Design Patterns", Isbn = "9780201633610", PublishedYear = 1994, Pages = 395,
                Category = Cat("Programming"), Publisher = Pub("Addison-Wesley"), Shelf = shelves[0],
                Description = "Elements of reusable object-oriented software — the classic Gang of Four catalogue.",
                BookAuthors = { new() { Author = Author("Erich Gamma") } }
            },
            new()
            {
                Title = "The Pragmatic Programmer", Isbn = "9780201616224", PublishedYear = 1999, Pages = 352,
                Category = Cat("Programming"), Publisher = Pub("Addison-Wesley"), Shelf = shelves[1],
                Description = "Your journey to mastery — practical advice for working software developers.",
                BookAuthors = { new() { Author = Author("Andrew Hunt") } }
            },
            new()
            {
                Title = "Introduction to Algorithms", Isbn = "9780262046305", PublishedYear = 2022, Pages = 1312,
                Category = Cat("Programming"), Publisher = Pub("MIT Press"), Shelf = shelves[0],
                Description = "A comprehensive reference on algorithms, data structures and complexity analysis.",
                BookAuthors = { new() { Author = Author("Thomas H. Cormen") } }
            },
            new()
            {
                Title = "Sapiens", Isbn = "9780062316097", PublishedYear = 2011, Pages = 498,
                Category = Cat("History"), Publisher = Pub("Penguin Books"), Shelf = shelves[3],
                Description = "A brief history of humankind, from the Stone Age to the twenty-first century.",
                BookAuthors = { new() { Author = Author("Yuval Noah Harari") } }
            },
            new()
            {
                Title = "Foundation", Isbn = "9780553293357", PublishedYear = 1951, Pages = 255,
                Category = Cat("Science"), Publisher = Pub("Penguin Books"), Shelf = shelves[4],
                Description = "A mathematician predicts the fall of the Galactic Empire and builds a foundation to shorten the dark age.",
                BookAuthors = { new() { Author = Author("Isaac Asimov") } }
            },
            new()
            {
                Title = "Harry Potter and the Philosopher's Stone", Isbn = "9780747532699", PublishedYear = 1997, Pages = 223,
                Category = Cat("Fiction"), Publisher = Pub("Penguin Books"), Shelf = shelves[2],
                Description = "An eleven-year-old boy discovers he is a wizard and begins his first year at Hogwarts.",
                BookAuthors = { new() { Author = Author("J.K. Rowling") } }
            },
            new()
            {
                Title = "A Brief History of Time", Isbn = "9780553380163", PublishedYear = 1988, Pages = 212,
                Category = Cat("Science"), Publisher = Pub("Penguin Books"), Shelf = shelves[4],
                Description = "Black holes, the Big Bang and the search for a theory of everything, explained for everyone.",
                BookAuthors = { new() { Author = Author("Isaac Asimov") } }
            },
            new()
            {
                Title = "The Great Gatsby", Isbn = "9780743273565", PublishedYear = 1925, Pages = 180,
                Category = Cat("Fiction"), Publisher = Pub("Penguin Books"), Shelf = shelves[2],
                Description = "Jay Gatsby's pursuit of the American dream on Long Island in the 1920s.",
                BookAuthors = { new() { Author = Author("J.K. Rowling") } }
            },
            new()
            {
                Title = "Atomic Habits", Isbn = "9780735211292", PublishedYear = 2018, Pages = 320,
                Category = Cat("Business"), Publisher = Pub("Penguin Books"), Shelf = shelves[2],
                Description = "An easy and proven way to build good habits and break bad ones.",
                BookAuthors = { new() { Author = Author("Andrew Hunt") } }
            },
            new()
            {
                Title = "1984", Isbn = "9780451524935", PublishedYear = 1949, Pages = 328,
                Category = Cat("Fiction"), Publisher = Pub("Penguin Books"), Shelf = shelves[2],
                Description = "A dystopian novel about surveillance, propaganda and the limits of freedom.",
                BookAuthors = { new() { Author = Author("Yuval Noah Harari") } }
            },
            new()
            {
                Title = "The Design of Everyday Things", Isbn = "9780465050659", PublishedYear = 2013, Pages = 368,
                Category = Cat("Art & Design"), Publisher = Pub("MIT Press"), Shelf = shelves[0],
                Description = "Why some products delight and others frustrate — the classic book on human-centred design.",
                BookAuthors = { new() { Author = Author("Don Norman") } }
            }
        };

        // One title is checked out so the borrow screens have real data.
        books.Single(b => b.Title == "Foundation").IsAvailable = false;

        foreach (var book in books)
            book.ShelfCode = book.Shelf!.Code;

        await db.Books.AddRangeAsync(books);
        await db.SaveChangesAsync();

        var admin = new User
        {
            FullName = "Library Admin",
            Email = "admin@library.local",
            PasswordHash = PasswordHasher.Hash("Admin@123"),
            Role = Roles.Admin,
            MembershipDate = DateTime.UtcNow.AddYears(-3)
        };

        var member = new User
        {
            FullName = "Doha Mohamed",
            Email = "doha@library.local",
            PasswordHash = PasswordHasher.Hash("Member@123"),
            Role = Roles.Member,
            MembershipDate = DateTime.UtcNow.AddYears(-1)
        };

        await db.Users.AddRangeAsync(admin, member);
        await db.SaveChangesAsync();

        var foundation = books.Single(b => b.Title == "Foundation");
        var cleanCode = books.Single(b => b.Title == "Clean Code");

        await db.Borrows.AddRangeAsync(
            new Borrow
            {
                BookId = foundation.Id,
                UserId = member.Id,
                BorrowedAt = DateTime.UtcNow.AddDays(-5),
                DueDate = DateTime.UtcNow.AddDays(9)
            },
            new Borrow
            {
                BookId = cleanCode.Id,
                UserId = member.Id,
                BorrowedAt = DateTime.UtcNow.AddDays(-40),
                DueDate = DateTime.UtcNow.AddDays(-26),
                ReturnedAt = DateTime.UtcNow.AddDays(-28),
                Fee = 0m
            });

        await db.SaveChangesAsync();

        logger?.LogInformation("Seeded {Books} books, {Authors} authors and {Users} users.",
            books.Count, authors.Count, 2);
    }
}
