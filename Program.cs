using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public sealed class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool Done { get; set; }
    public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
}

public static class Program
{
    private const string DefaultFile = "tasks.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static int Main(string[] args)
    {
        string file = Environment.GetEnvironmentVariable("TASK_MANAGER_FILE") ?? DefaultFile;
        var tasks = Load(file);

        if (args.Length == 0 || args[0] == "help")
        {
            Console.WriteLine("Usage: dotnet run -- add \"Title\" | list | complete <id> | summary");
            return 0;
        }

        switch (args[0].ToLowerInvariant())
        {
            case "add":
                if (args.Length < 2) return Fail("Missing task title.");
                var task = new TaskItem
                {
                    Id = tasks.Count == 0 ? 1 : tasks.Max(t => t.Id) + 1,
                    Title = string.Join(" ", args.Skip(1))
                };
                tasks.Add(task);
                Save(file, tasks);
                Console.WriteLine($"Added #{task.Id}: {task.Title}");
                return 0;
            case "list":
                if (tasks.Count == 0) Console.WriteLine("No tasks yet.");
                foreach (var item in tasks.OrderBy(t => t.Id))
                    Console.WriteLine($"[{(item.Done ? "x" : " ")}] #{item.Id} {item.Title}");
                return 0;
            case "complete":
                if (args.Length < 2 || !int.TryParse(args[1], out int id)) return Fail("Provide a numeric task id.");
                var found = tasks.FirstOrDefault(t => t.Id == id);
                if (found is null) return Fail($"Task #{id} was not found.");
                found.Done = true;
                Save(file, tasks);
                Console.WriteLine($"Completed #{found.Id}: {found.Title}");
                return 0;
            case "summary":
                Console.WriteLine($"Total: {tasks.Count}");
                Console.WriteLine($"Done: {tasks.Count(t => t.Done)}");
                Console.WriteLine($"Open: {tasks.Count(t => !t.Done)}");
                return 0;
            default:
                return Fail($"Unknown command: {args[0]}");
        }
    }

    private static List<TaskItem> Load(string file)
    {
        if (!File.Exists(file)) return new List<TaskItem>();
        string json = File.ReadAllText(file);
        return string.IsNullOrWhiteSpace(json)
            ? new List<TaskItem>()
            : JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
    }

    private static void Save(string file, List<TaskItem> tasks) =>
        File.WriteAllText(file, JsonSerializer.Serialize(tasks, JsonOptions));

    private static int Fail(string message)
    {
        Console.Error.WriteLine(message);
        return 1;
    }
}
