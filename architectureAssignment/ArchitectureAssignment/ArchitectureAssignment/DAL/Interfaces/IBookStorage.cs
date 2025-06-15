using ArchitectureAssignment.Entities.Domain;

namespace ArchitectureAssignment.DAL.Interfaces;

public interface IBookStorage
{
    void AddBook(Book book);
    Book GetBook(int id);
    void UpdateBook(Book book);
    void DeleteBook(int id);
    
    IEnumerable<Book> GetAllBooks();
}