using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTracker
{
    /// <summary>
    /// Saves and loads the tasks as a JSON file (data/tasks.json).
    /// Handles a missing file, a damaged file and file access problems.
    /// </summary>
    public class JsonTaskRepository : ITaskRepository
    {
        private readonly string _folderPath;
        private readonly string _filePath;

        public string LastError { get; private set; }

        public JsonTaskRepository()
        {
            // The data folder is created next to the .exe (inside bin\Debug)
            _folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            _filePath = Path.Combine(_folderPath, "tasks.json");
            LastError = "";
        }

        // Settings: neat indented JSON, and enums saved as words (High) not numbers (3)
        private JsonSerializerSettings GetSettings()
        {
            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.Formatting = Formatting.Indented;
            settings.Converters.Add(new StringEnumConverter());
            return settings;
        }

        public List<TaskItem> Load()
        {
            LastError = "";

            // First run: no file yet, so just start with an empty list
            if (!File.Exists(_filePath))
            {
                return new List<TaskItem>();
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                List<TaskItem> tasks = JsonConvert.DeserializeObject<List<TaskItem>>(json, GetSettings());

                // An empty file gives null, so return an empty list instead
                if (tasks == null)
                {
                    return new List<TaskItem>();
                }

                return tasks;
            }
            catch (JsonException)
            {
                // The file is damaged (malformed or invalid data). Keep a copy and start fresh.
                BackupBrokenFile();
                LastError = "tasks.json was damaged and could not be read. "
                          + "A copy was saved as tasks_broken.json. Starting with an empty list.";
                return new List<TaskItem>();
            }
            catch (IOException ex)
            {
                LastError = "Could not read the tasks file: " + ex.Message;
                return new List<TaskItem>();
            }
            catch (UnauthorizedAccessException ex)
            {
                LastError = "No permission to read the tasks file: " + ex.Message;
                return new List<TaskItem>();
            }
        }

        public bool Save(List<TaskItem> tasks)
        {
            LastError = "";

            try
            {
                // Make sure the data folder exists
                Directory.CreateDirectory(_folderPath);

                string json = JsonConvert.SerializeObject(tasks, GetSettings());
                File.WriteAllText(_filePath, json);
                return true;
            }
            catch (IOException ex)
            {
                LastError = "Could not save tasks: " + ex.Message;
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                LastError = "No permission to save tasks: " + ex.Message;
                return false;
            }
        }

        // Copies the damaged file so the user does not lose it when we save again
        private void BackupBrokenFile()
        {
            try
            {
                string backupPath = Path.Combine(_folderPath, "tasks_broken.json");
                File.Copy(_filePath, backupPath, true);
            }
            catch (IOException)
            {
                // If the backup fails there is nothing more we can do
            }
        }
    }
}
