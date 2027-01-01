using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker
{
    /// <summary>
    /// Represents a single task. Named TaskItem to avoid clashing with System.Threading.Tasks.Task.
    /// Implements IComparable so a List of tasks can be sorted by due date.
    /// </summary>
    public class TaskItem : IComparable<TaskItem>
    {
        // Backing fields (encapsulation: validation happens in the setters)
        private string _title;
        private string _assignee;

        public int Id { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public Priority Priority { get; set; }
        public TaskState Status { get; set; }

        public string Title
        {
            get => _title;
            set => _title = ValidateText(value, nameof(Title));
        }

        public string Assignee
        {
            get => _assignee;
            set => _assignee = ValidateText(value, nameof(Assignee));
        }

        // Calculated properties: [JsonIgnore] stops them being saved in the file
        [JsonIgnore]
        public bool IsOverdue => Status != TaskState.Done && DueDate.Date < DateTime.Today;

        [JsonIgnore]
        public int DaysUntilDue => (DueDate.Date - DateTime.Today).Days;

        // Parameterless constructor: needed so the JSON library can rebuild saved tasks
        public TaskItem()
        {
            _title = "Untitled";
            _assignee = "Unassigned";
            CreatedDate = DateTime.Now;
            Status = TaskState.ToDo;
        }

        // Main constructor: used when a user creates a new task
        public TaskItem(int id, string title, string assignee, DateTime dueDate, Priority priority)
            : this()
        {
            Id = id;
            Title = title;
            Assignee = assignee;
            DueDate = dueDate;
            Priority = priority;
        }

        // Shared validation so Title and Assignee don't repeat the same code
        private static string ValidateText(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(fieldName + " cannot be empty.", fieldName);
            }

            return value.Trim();
        }

        // Friendly status text for the screen (InProgress becomes "In Progress")
        public string StatusText()
        {
            if (Status == TaskState.InProgress)
            {
                return "In Progress";
            }

            if (Status == TaskState.ToDo)
            {
                return "To-Do";
            }

            return "Done";
        }

        // Default sort order: earliest due date first, then highest priority
        public int CompareTo(TaskItem other)
        {
            if (other == null)
            {
                return 1;
            }

            int result = DueDate.CompareTo(other.DueDate);

            if (result == 0)
            {
                result = other.Priority.CompareTo(Priority);
            }

            return result;
        }

        public override string ToString()
        {
            return $"{Id,-4}{Title,-25}{Assignee,-15}{DueDate:dd/MM/yyyy}  {Priority,-10}{StatusText()}";
        }
    }
}