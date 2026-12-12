using Books.Api.Models;
using Books.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Books.Api.Controllers;

[Route("api/books")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly IBookService bookService;

    public BooksController()
    {
        bookService = new BookService();
    }

    [HttpGet("GetAll")]
    public List<Book> GetAll()
    {
        return bookService.GetAll();
    }

    [HttpGet("GetById")]
    public Book? GetById(Guid id)
    {
        return bookService.GetById(id);
    }

    [HttpPost("Create")]
    public Guid Create(Book book)
    {
        return bookService.Add(book);
    }

    [HttpPut("Update")]
    public void Update(Guid id, Book book)
    {
        bookService.Update(id, book);
    }

    [HttpDelete("Delete")]
    public void Delete(Guid id)
    {
        bookService.Delete(id);
    }
}
