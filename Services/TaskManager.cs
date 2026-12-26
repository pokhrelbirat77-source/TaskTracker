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
    /// finds tasks, updates their status, searches and sorts.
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

        // LINEAR SEARCH by ID: checks each task one by one.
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

        // LINEAR SEARCH by keyword: finds tasks where the title or the assignee
        // contains the text (capital letters are ignored).
        public List<TaskItem> SearchByKeyword(string keyword)
        {
            List<TaskItem> results = new List<TaskItem>();

            foreach (TaskItem task in _tasks)
            {
                bool inTitle = task.Title.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
                bool inAssignee = task.Assignee.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;

                if (inTitle || inAssignee)
                {
                    results.Add(task);
                }
            }

            return results;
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

        // Sorts using any strategy (manual sorts we wrote ourselves)
        public List<TaskItem> SortTasks(ISortStrategy strategy)
        {
            return strategy.Sort(_tasks);
        }

        // Built-in sort for comparison: List.Sort() uses CompareTo() from TaskItem
        public List<TaskItem> SortWithBuiltIn()
        {
            List<TaskItem> sorted = new List<TaskItem>(_tasks);
            sorted.Sort();
            return sorted;
        }
    }
}