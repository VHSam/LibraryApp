using LibraryApp.Services;
using LibraryApp.Storage;

namespace LibraryApp;

class Program
{
    static void Main()
    {
        var storage = new JsonStorage("books.json");
        var library = new LibraryService(storage);

        while (true)
        {
            Console.WriteLine("\n=== БИБЛИОТЕКА ===");
            Console.WriteLine("1. Показать все книги");
            Console.WriteLine("2. Добавить книгу");
            Console.WriteLine("3. Удалить книгу");
            Console.WriteLine("4. Редактировать книгу");
            Console.WriteLine("5. Поиск по названию");
            Console.WriteLine("6. Поиск по автору");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowBooks(library.GetAll()); break;
                case "2": AddBook(library); break;
                case "3": DeleteBook(library); break;
                case "4": UpdateBook(library); break;
                case "5": SearchByTitle(library); break;
                case "6": SearchByAuthor(library); break;
                case "0": return;
                default: Console.WriteLine("Неверный выбор."); break;
            }
        }
    }

    static void ShowBooks(List<LibraryApp.Models.Book> books)
    {
        if (books.Count == 0)
        {
            Console.WriteLine("Книг нет.");
            return;
        }
        foreach (var b in books)
            Console.WriteLine(b);
    }

    static void AddBook(LibraryService library)
    {
        Console.Write("Название: ");
        string? title = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Название не может быть пустым.");
            return;
        }

        Console.Write("Автор: ");
        string? author = Console.ReadLine();

        Console.Write("Год: ");
        if (!int.TryParse(Console.ReadLine(), out int year) || year <= 0)
        {
            Console.WriteLine("Некорректный год.");
            return;
        }

        Console.Write("Жанр: ");
        string? genre = Console.ReadLine();

        library.Add(title, author ?? "", year, genre ?? "");
        Console.WriteLine("Книга добавлена.");
    }

    static void DeleteBook(LibraryService library)
    {
        Console.Write("Введите ID книги для удаления: ");
        if (int.TryParse(Console.ReadLine(), out int id) && library.Delete(id))
            Console.WriteLine("Книга удалена.");
        else
            Console.WriteLine("Книга не найдена.");
    }

    static void UpdateBook(LibraryService library)
    {
        Console.Write("Введите ID книги для редактирования: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Некорректный ID.");
            return;
        }

        Console.Write("Новое название (Enter — оставить): ");
        string? title = Console.ReadLine();

        Console.Write("Новый автор (Enter — оставить): ");
        string? author = Console.ReadLine();

        Console.Write("Новый год (0 — оставить): ");
        int.TryParse(Console.ReadLine(), out int year);

        Console.Write("Новый жанр (Enter — оставить): ");
        string? genre = Console.ReadLine();

        if (library.Update(id, title, author, year, genre))
            Console.WriteLine("Книга обновлена.");
        else
            Console.WriteLine("Книга не найдена.");
    }

    static void SearchByTitle(LibraryService library)
    {
        Console.Write("Введите часть названия: ");
        string? q = Console.ReadLine() ?? "";
        ShowBooks(library.SearchByTitle(q));
    }

    static void SearchByAuthor(LibraryService library)
    {
        Console.Write("Введите часть имени автора: ");
        string? q = Console.ReadLine() ?? "";
        ShowBooks(library.SearchByAuthor(q));
    }
}