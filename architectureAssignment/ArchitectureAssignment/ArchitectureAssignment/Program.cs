using ArchitectureAssignment.BLL.DTO;
using ArchitectureAssignment.BLL.Interfaces;
using ArchitectureAssignment.BLL.Services;
using ArchitectureAssignment.DAL.Interfaces;
using ArchitectureAssignment.DAL.Repositories;

namespace ArchitectureAssignment;

class Program
{
    static void Main(string[] args)
    {
        IBookStorage storage = new InMemoryStorage();
        IBookService bookService = new BookService(storage);

        var book1 = new BookDTO
        {
            Id = 1,
            Title = "1984",
            AuthorName = "George Orwell",
            PublicationDate = new DateTime(1949, 6, 8)
        };

        bookService.AddBookDTO(book1);

        var retrieved = bookService.GetBookDTO(1);
        Console.WriteLine($"{retrieved.Title} by {retrieved.AuthorName}");

        book1.Title = "Nineteen Eighty-Four";
        bookService.UpdateBookDTO(book1);

        var updated = bookService.GetBookDTO(1);
        Console.WriteLine($"{updated.Title} updated");

        bookService.DeleteBookDTO(1);

        var allBooks = bookService.GetAllBookDTOs();
        Console.WriteLine($"Total books: {allBooks.Count()}");
    }
}