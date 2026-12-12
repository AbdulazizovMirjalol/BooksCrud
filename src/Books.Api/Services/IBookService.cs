using Books.Api.Models;

namespace Books.Api.Services;

public interface IBookService
{
    Guid Add(Book book);
    void Update(Guid id, Book book);
    void Delete(Guid id);
    List<Book> GetAll();
    Book? GetById(Guid id);
}
