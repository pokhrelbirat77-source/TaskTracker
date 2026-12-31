using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTracker
{
    /// <summary>
    /// Repository pattern: TaskManager only knows these actions.
    /// It does not care if the tasks are saved as JSON, XML or in a database.
    /// </summary>
    public interface ITaskRepository
    {
        // Holds a message if the last Load or Save had a problem (empty if fine)
        string LastError { get; }

        // Reads all tasks from storage
        List<TaskItem> Load();

        // Writes all tasks to storage. Returns false if it failed.
        bool Save(List<TaskItem> tasks);
    }
}
