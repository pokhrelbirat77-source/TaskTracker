using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Models;

namespace TaskTracker
{
    /// <summary>
    /// Stores all the tasks in a List and creates new ones with unique IDs.
    /// </summary>
    public class TaskManager
    {
        private List<TaskItem> _tasks = new List<TaskItem>();
        private int _nextId = 1;

        public int Count => _tasks.Count;

        // Creates a new task, gives it the next unique ID and adds it to the list
        public TaskItem CreateTask(string title, string assignee, DateTime dueDate, Priority priority)
        {
            if (dueDate.Date < DateTime.Today)
            {
                throw new ArgumentException("Due date cannot be in the past.");
            }

            TaskItem task = new TaskItem(_nextId, title, assignee, dueDate, priority);
            _tasks.Add(task);
            _nextId++;

            return task;
        }

        // Returns a copy of the list so other classes cannot change the original
        public List<TaskItem> GetAllTasks()
        {
            return new List<TaskItem>(_tasks);
        }
    }
}
