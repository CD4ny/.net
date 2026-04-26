class Program
{
    static void Main(string[] args)
    {
        string filePath = "data/tasks.json";

        Schedchule schedchule = new Schedchule(filePath);

        if(args[0] == "add")
        {
            string desc = args[1];
            int newId = schedchule.tareas.Length > 0 ? schedchule.tareas.Max(t => t.id) + 1 : 1;
            Tarea newTarea = new Tarea(newId, desc, 0);
            var tareasList = schedchule.tareas.ToList();
            tareasList.Add(newTarea);
            schedchule.tareas = tareasList.ToArray();
        }

        if(args[0] == "list")
        {
            foreach(var tarea in schedchule.tareas)
            {
                Console.WriteLine($"ID: {tarea.id}, Description: {tarea.desc}, Status: {tarea.status}");
            }
        }

        if(args[0] == "update")
        {
            int idToUpdate = int.Parse(args[1]);
            int newStatus = int.Parse(args[2]);
            var tareaToUpdate = schedchule.tareas.FirstOrDefault(t => t.id == idToUpdate);
            if (tareaToUpdate != null)
            {
                tareaToUpdate.status = newStatus;
            }
        }

    }

    class Schedchule
    {
        public Tarea[] tareas;

        public Schedchule(string filePath)
        {
            if (!File.Exists(filePath))
            {
                string? dir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);
                File.WriteAllText(filePath, "[]");
                tareas = Array.Empty<Tarea>();
            }
            else
            {
                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json))
                    json = "[]";

                tareas = System.Text.Json.JsonSerializer.Deserialize<Tarea[]>(json) ?? Array.Empty<Tarea>();
            }

        }
    

    }



    class Tarea {
        public int id { get; init; }
        public string desc { get; set; }
        public int status { get; set; }

        public Tarea(int id, string desc, int status)
        {
            this.id = id;
            this.desc = desc;
            this.status = status;
        }
    }

}