using System.Text.Json;
using Books.Api.Models;

namespace Books.Api.Services;

public class BookService : IBookService
{
    private readonly string filePath;
    private readonly List<Book> books;

    public BookService()
    {
        filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Books.json");
        CheckFile();
        books = GetFromFile();
    }

    public Guid Add(Book book)
    {
        book.BookId = Guid.NewGuid();
        book.CreatedAt = DateTime.Now;
        book.UpdatedAt = DateTime.Now;

        books.Add(book);
        Save();

        return book.BookId;
    }

    public List<Book> GetAll()
    {
        return GetFromFile();
    }

    public Book? GetById(Guid id)
    {
        return books.FirstOrDefault(b => b.BookId == id);
    }

    public void Update(Guid id, Book book)
    {
        var oldBook = books.FirstOrDefault(b => b.BookId == id);
        if (oldBook == null)
        {
            return;
        }

        oldBook.Title = book.Title;
        oldBook.Author = book.Author;
        oldBook.Year = book.Year;
        oldBook.Price = book.Price;
        oldBook.UpdatedAt = DateTime.Now;

        Save();
    }

    public void Delete(Guid id)
    {
        var book = books.FirstOrDefault(b => b.BookId == id);
        if (book == null)
        {
            return;
        }

        books.Remove(book);
        Save();
    }

    private void CheckFile()
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(filePath))
        {
            using var fileStream = File.Create(filePath);
        }
    }

    private List<Book> GetFromFile()
    {
        var data = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(data))
        {
            return new List<Book>();
        }

        return JsonSerializer.Deserialize<List<Book>>(data) ?? new List<Book>();
    }

    private void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(books, options);
        File.WriteAllText(filePath, json);
    }
}
