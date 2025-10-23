using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace ProjectR1a
{
    public class TaskStorage
    {
        private readonly string filePath;

        public TaskStorage(string FilePath)
        {
            filePath = FilePath;
        }

        public List<TaskItem> Load()
        {
            if (!File.Exists(filePath))
            {
                return new List<TaskItem>();
            }

            try
            {
                var json = File.ReadAllText(filePath);
                return string.IsNullOrWhiteSpace(json)
                    ? new List<TaskItem>()
                    : JsonConvert.DeserializeObject<List<TaskItem>>(json) ?? new List<TaskItem>();
            }
            catch (JsonException)
            {
                return new List<TaskItem>();
            }
            catch (IOException)
            {
                return new List<TaskItem>();
            }
        }

        public void Save(List<TaskItem> tasks)
        {
            if (tasks == null) return;

            var json = JsonConvert.SerializeObject(tasks, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
    }
}