using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Models;

namespace TaskTracker
{
    /// <summary>
    /// Stores all the tasks, creates new ones with unique IDs, finds, updates,
    /// searches and sorts them. Saves through a repository after every change.
    /// </summary>
    public class TaskManager
    {
        private List<TaskItem> _tasks;
        private int _nextId;
        private readonly ITaskRepository _repository;

        public int Count => _tasks.Count;

        // Holds a message if loading or saving had a problem (empty if fine)
        public string Warning { get; private set; }

        // The repository is given to us (we don't care if it is JSON or something else)
        public TaskManager(ITaskRepository repository)
        {
            _repository = repository;

            // Load the saved tasks when the program starts
            _tasks = _repository.Load();
            Warning = _repository.LastError;

            _nextId = GetNextId();
        }

        // Next ID = highest saved ID + 1, so IDs stay unique after loading
        private int GetNextId()
        {
            int highest = 0;

            foreach (TaskItem task in _tasks)
            {
                if (task.Id > highest)
                {
                    highest = task.Id;
                }
            }

            return highest + 1;
        }

        // Saves all tasks and remembers a warning if it failed
        private void SaveChanges()
        {
            bool saved = _repository.Save(_tasks);

            if (saved)
            {
                Warning = "";
            }
            else
            {
                Warning = _repository.LastError;
            }
        }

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

            SaveChanges();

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
            SaveChanges();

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