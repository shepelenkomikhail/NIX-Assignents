namespace ConsoleApp1;

public class EmailValidator
{
    public bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        return email.Contains("@") && email.Contains(".");
    }
}

public class TodoList
{
    private readonly List<string> _tasks = new();

    public void AddTask(string task)
    {
        if (string.IsNullOrWhiteSpace(task))
            throw new ArgumentException("Task cannot be empty.");

        _tasks.Add(task);
    }

    public int Count => _tasks.Count;

    public string GetTask(int index)
    {
        if (index < 0 || index >= _tasks.Count)
            throw new IndexOutOfRangeException();

        return _tasks[index];
    }
}

public class WordCounter
{
    public int CountWords(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return 0;

        return input
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Length;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}