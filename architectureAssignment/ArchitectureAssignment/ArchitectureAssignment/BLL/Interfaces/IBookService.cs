using ArchitectureAssignment.BLL.DTO;

namespace ArchitectureAssignment.BLL.Interfaces;

public interface IBookService
{
    void AddBookDTO(BookDTO BookDTO);
    BookDTO GetBookDTO(int id);
    void UpdateBookDTO(BookDTO BookDTO);
    void DeleteBookDTO(int id);
    
    IEnumerable<BookDTO> GetAllBookDTOs();
}