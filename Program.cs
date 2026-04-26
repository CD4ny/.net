using System.Text.Json;

class Program
{
    public class TaskItem
    {
        public string Description { get; set; } = "";
        public int Status { get; set; }
    }

    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Commands: add, list, update, delete");
            return;
        }

        try
        {
            string baseDir = AppContext.BaseDirectory;
            string folder = Path.Combine(baseDir, "data");
            string filePath = Path.Combine(folder, "tasks.json");

            Directory.CreateDirectory(folder);

            Dictionary<int, string> statuses = new()
            {
                {0, "To Do"},
                {1, "In Progress"},
                {2, "Done"}
            };

            Dictionary<string, TaskItem> dict = File.Exists(filePath)
                ? JsonSerializer.Deserialize<Dictionary<string, TaskItem>>(File.ReadAllText(filePath))
                  ?? new()
                : new();

            string cmd = args[0];

            if (cmd == "add")
            {
                if (args.Length < 2)
                {
                    Console.WriteLine("Usage: add <description> [status]");
                    return;
                }

                int status = 0;
                if (args.Length > 2)
                    int.TryParse(args[2], out status);

                Guid id = Guid.NewGuid();

                dict[id.ToString()] = new TaskItem
                {
                    Description = args[1],
                    Status = status
                };
            }

            else if (cmd == "list")
            {
                foreach (var kvp in dict)
                {
                    Console.WriteLine($"ID: {kvp.Key}, Desc: {kvp.Value.Description}, Status: {statuses[kvp.Value.Status]}");
                }
            }

            else if (cmd == "update")
            {
                if (args.Length < 3)
                {
                    Console.WriteLine("Usage: update <id> <status>");
                    return;
                }

                if (dict.TryGetValue(args[1], out var task))
                {
                    int.TryParse(args[2], out int status);

                    dict[args[1]] = new TaskItem
                    {
                        Description = task.Description,
                        Status = status
                    };
                }
                else
                {
                    Console.WriteLine("Task not found.");
                }
            }

            else if (cmd == "delete")
            {
                if (args.Length < 2)
                {
                    Console.WriteLine("Usage: delete <id>");
                    return;
                }

                dict.Remove(args[1]);
            }

            string json = JsonSerializer.Serialize(dict, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}