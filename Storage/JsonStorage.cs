using System.Text.Json;
using LibraryApp.Models;

namespace LibraryApp.Storage;

public class JsonStorage
{
    private readonly string _filePath;

    public JsonStorage(string filePath)
    {
        _filePath = filePath;
    }

    public List<Book> Load()
    {
        if (!File.Exists(_filePath))
            return new List<Book>();

        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
    }

    public void Save(List<Book> books)
    {
        string json = JsonSerializer.Serialize(books, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_filePath, json);
    }
}