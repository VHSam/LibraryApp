using LibraryApp.Models;
using LibraryApp.Storage;

namespace LibraryApp.Services;

public class LibraryService
{
    private readonly JsonStorage _storage;
    private List<Book> _books;

    public LibraryService(JsonStorage storage)
    {
        _storage = storage;
        _books = _storage.Load();
    }

    public List<Book> GetAll() => _books;

    public void Add(string title, string author, int year, string genre)
    {
        int nextId = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;
        _books.Add(new Book
        {
            Id = nextId,
            Title = title,
            Author = author,
            Year = year,
            Genre = genre
        });
        _storage.Save(_books);
    }

    public bool Delete(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null) return false;
        _books.Remove(book);
        _storage.Save(_books);
        return true;
    }

    public bool Update(int id, string? newTitle, string? newAuthor, int newYear, string? newGenre)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null) return false;

        if (!string.IsNullOrWhiteSpace(newTitle)) book.Title = newTitle;
        if (!string.IsNullOrWhiteSpace(newAuthor)) book.Author = newAuthor;
        if (newYear > 0) book.Year = newYear;
        if (!string.IsNullOrWhiteSpace(newGenre)) book.Genre = newGenre;

        _storage.Save(_books);
        return true;
    }

    public List<Book> SearchByTitle(string query)
    {
        return _books
            .Where(b => b.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Book> SearchByAuthor(string query)
    {
        return _books
            .Where(b => b.Author.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}