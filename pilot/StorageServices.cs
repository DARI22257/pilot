using pilot.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.IO;


namespace pilot
{
    public class StorageServices
    {
        private readonly string _path;

        public StorageServices(string path)
        {
            _path = path;
        }

        public List<Project> Load()
        {
            if (!File.Exists(_path))
                return new List<Project>();

            var json = File.ReadAllText(_path);

            return JsonSerializer.Deserialize<List<Project>>(json)
                   ?? new List<Project>();
        }

        public void Save(List<Project> projects)
        {
            var json = JsonSerializer.Serialize(projects,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(_path, json);
        }
    }
}
