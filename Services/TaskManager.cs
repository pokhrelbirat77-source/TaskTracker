using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Models;

namespace TaskTracker
{
    /// <summary>
    /// Stores all the tasks in a List, creates new ones with unique IDs,
    /// finds tasks and updates their status.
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

        // LINEAR SEARCH: checks each task one by one until the ID matches.
        // Returns null if no task has that ID.
        public TaskItem FindById(int id)
        {
            foreach (TaskItem task in _tasks)
            {
                if (task.Id == id)
                {
                    return task;
                }
            }

            return null;
        }

        // Changes the status of a task. Returns false if the ID does not exist.
        public bool UpdateStatus(int id, TaskState newStatus)
        {
            TaskItem task = FindById(id);

            if (task == null)
            {
                return false;
            }

            task.Status = newStatus;
            return true;
        }
    }
}