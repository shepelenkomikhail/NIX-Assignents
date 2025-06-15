using ArchitectureAssignment.BLL.DTO;
using ArchitectureAssignment.BLL.Interfaces;
using ArchitectureAssignment.DAL.Interfaces;
using ArchitectureAssignment.Entities.Domain;

namespace ArchitectureAssignment.BLL.Services;

public class BookService : IBookService
{
    private readonly IBookStorage _bookService;

    public BookService(IBookStorage bookStorage)
    {
        _bookService = bookStorage;
    }

    public void AddBookDTO(BookDTO bookDTO)
    {
        var book = new Book
        {
            Title = bookDTO.Title,
            Id = bookDTO.Id,
            AuthorName = bookDTO.AuthorName,
            PublicationDate = bookDTO.PublicationDate,
        };
        _bookService.AddBook(book);
    }

    public BookDTO GetBookDTO(int id)
    {
        var book = _bookService.GetBook(id);
        return new BookDTO
        {
            Id = book.Id,
            Title = book.Title,
            AuthorName = book.AuthorName,
            PublicationDate = book.PublicationDate
        };
    }

    public void UpdateBookDTO(BookDTO bookDTO)
    {
        var book = new Book
        {
            Id = bookDTO.Id,
            Title = bookDTO.Title,
            AuthorName = bookDTO.AuthorName,
            PublicationDate = bookDTO.PublicationDate
        };
        _bookService.UpdateBook(book);
    }

    public void DeleteBookDTO(int id)
    {
        _bookService.DeleteBook(id);
    }

    public IEnumerable<BookDTO> GetAllBookDTOs()
    {
        var books = _bookService.GetAllBooks();
        var bookDTOs = new List<BookDTO>();

        foreach (var book in books)
        {
         bookDTOs.Add(new BookDTO
             {
                 Title = book.Title, 
                 Id = book.Id, 
                 AuthorName = book.AuthorName, 
                 PublicationDate = book.PublicationDate
             });   
        };
        
        return bookDTOs;
    }
}