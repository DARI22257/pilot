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
        private readonly string _filePath;

        public StorageServices(string filePath)
        {
            _filePath = filePath;
        }

        public List<Project> Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return new List<Project>();

                var json = File.ReadAllText(_filePath);

                if (string.IsNullOrWhiteSpace(json))
                    return new List<Project>();

                return JsonSerializer.Deserialize<List<Project>>(json) ?? new List<Project>();
            }
            catch
            {
                return new List<Project>();
            }
        }

        public void Save(List<Project> projects)
        {
            var json = JsonSerializer.Serialize(projects, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }
    
}
}
