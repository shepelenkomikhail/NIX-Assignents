using ArchitectureAssignment.DAL.Interfaces;
using ArchitectureAssignment.Entities.Domain;

namespace ArchitectureAssignment.DAL.Repositories;

public class InMemoryStorage : IBookStorage
{
    private readonly List<Book> _books = new();
    
    public void AddBook(Book book) => _books.Add(book);

    public Book GetBook(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            throw new ArgumentException($"Book with id {id} not found");

        return book;
    }

    public void UpdateBook(Book book)
    {
        var index = _books.FindIndex(b => b.Id == book.Id);
        if (index == -1)
            throw new ArgumentException($"Book with id {book.Id} not found");

        _books[index] = book;
    }
    
    public void DeleteBook(int id)
    {
        var bookToDelete = _books.FirstOrDefault(b => b.Id == id);
        if (bookToDelete == null)
        {
            throw new ArgumentException($"Book with id {id} not found");
        }

        _books.Remove(bookToDelete);
    }
    
    public IEnumerable<Book> GetAllBooks() => _books;
}