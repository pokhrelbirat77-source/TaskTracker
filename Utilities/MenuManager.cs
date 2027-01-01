using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Models;

namespace TaskTracker
{
    /// <summary>
    /// Shows the menu and decides what happens for each option.
    /// Typing is handled by InputHelper, and the data work by TaskManager.
    /// </summary>
    public class MenuManager
    {
        // The manager uses a JSON repository, so tasks are saved between sessions
        private TaskManager _taskManager = new TaskManager(new JsonTaskRepository());

        // Keeps the menu running until the user chooses to exit
        public void Run()
        {
            // If loading the file had a problem, tell the user before the menu appears
            if (_taskManager.Warning != "")
            {
                PrintWarning();
                InputHelper.Pause();
            }

            bool running = true;

            while (running)
            {
                ShowMainMenu();
                int choice = ReadChoice();

                Console.Clear(); // clears the menu once an option is chosen

                switch (choice)
                {
                    case 1:
                        AddTask();
                        break;
                    case 2:
                        ViewAllTasks();
                        break;
                    case 3:
                        UpdateTaskStatus();
                        break;
                    case 4:
                        EditTask();
                        break;
                    case 5:
                        SearchTasks();
                        break;
                    case 6:
                        SortTasks();
                        break;
                    case 7:
                        ExportReport();
                        break;
                    case 8:
                        ViewLog();
                        break;
                    case 0:
                        running = false;
                        Console.WriteLine();
                        Console.WriteLine("Goodbye! Your tasks are saved.");
                        break;
                    default:
                        Console.WriteLine();
                        Console.WriteLine("Invalid option. Please choose a number from the menu.");
                        InputHelper.Pause();
                        break;
                }
            }
        }

        // Prints the main menu
        private void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine("   TASK & PROJECT TRACKING SYSTEM");
            Console.WriteLine("=====================================");
            Console.WriteLine("1. Add a new task");
            Console.WriteLine("2. View all tasks");
            Console.WriteLine("3. Update task status");
            Console.WriteLine("4. Edit task details");
            Console.WriteLine("5. Search tasks");
            Console.WriteLine("6. Sort tasks");
            Console.WriteLine("7. Export report (overdue / upcoming)");
            Console.WriteLine("8. View activity log");
            Console.WriteLine("0. Exit");
            Console.WriteLine("-------------------------------------");
        }

        // Reads the menu choice safely (no crash if the user types letters)
        private int ReadChoice()
        {
            Console.Write("Enter your choice: ");
            string input = Console.ReadLine();

            int choice;
            if (int.TryParse(input, out choice))
            {
                return choice;
            }

            // -1 goes to the "default" case in the switch
            return -1;
        }

        // Shows a load/save problem if there is one
        private void PrintWarning()
        {
            if (_taskManager.Warning != "")
            {
                Console.WriteLine();
                Console.WriteLine("WARNING: " + _taskManager.Warning);
            }
        }

        // ---------- Menu options ----------

        private void AddTask()
        {
            Console.WriteLine("--- Add New Task ---");

            try
            {
                // Max lengths match the column widths of the table
                string title = InputHelper.ReadText("Title: ", 24);
                string assignee = InputHelper.ReadText("Assignee: ", 14);

                // Priority is asked BEFORE the date, because the automatic date depends on it
                Priority priority = InputHelper.ReadPriority();

                Console.WriteLine();
                Console.WriteLine("Tip: press Enter to get an automatic due date");
                Console.WriteLine("(High = 3 days, Medium = 7 days, Low = 14 days).");
                DateTime suggested = _taskManager.GetSuggestedDueDate(priority);
                DateTime dueDate = InputHelper.ReadNewDueDate("Due date (dd/MM/yyyy) or Enter: ", suggested);

                TaskItem task = _taskManager.CreateTask(title, assignee, dueDate, priority);
                Console.WriteLine();
                Console.WriteLine("Task created successfully! ID: " + task.Id);
                PrintWarning();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine();
                Console.WriteLine("Could not create task: " + ex.Message);
            }

            InputHelper.Pause();
        }

        private void ViewAllTasks()
        {
            Console.WriteLine("--- All Tasks ---");

            PrintTasks(_taskManager.GetAllTasks());

            InputHelper.Pause();
        }

        private void UpdateTaskStatus()
        {
            Console.WriteLine("--- Update Task Status ---");

            // Nothing to update if there are no tasks
            if (_taskManager.Count == 0)
            {
                Console.WriteLine("No tasks yet. Add a task first.");
                InputHelper.Pause();
                return;
            }

            // Show the tasks so the user can see the IDs
            PrintTasks(_taskManager.GetAllTasks());
            Console.WriteLine();

            int id = InputHelper.ReadInt("Enter the ID of the task to update: ");
            TaskItem task = _taskManager.FindById(id);

            if (task == null)
            {
                Console.WriteLine("No task found with ID " + id + ".");
                InputHelper.Pause();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Selected: " + task);
            Console.WriteLine("Current status: " + task.StatusText());

            TaskState newStatus = InputHelper.ReadStatus();

            if (newStatus == task.Status)
            {
                Console.WriteLine("The task already has that status. Nothing changed.");
            }
            else
            {
                _taskManager.UpdateStatus(id, newStatus);
                Console.WriteLine();
                Console.WriteLine("Task " + id + " is now: " + task.StatusText());
                PrintWarning();
            }

            InputHelper.Pause();
        }

        // Lets the user fix one field, or go through all fields, of an existing task
        private void EditTask()
        {
            Console.WriteLine("--- Edit Task Details ---");

            if (_taskManager.Count == 0)
            {
                Console.WriteLine("No tasks yet. Add a task first.");
                InputHelper.Pause();
                return;
            }

            PrintTasks(_taskManager.GetAllTasks());
            Console.WriteLine();

            int id = InputHelper.ReadInt("Enter the ID of the task to edit: ");
            TaskItem task = _taskManager.FindById(id);

            if (task == null)
            {
                Console.WriteLine("No task found with ID " + id + ".");
                InputHelper.Pause();
                return;
            }

            // Stay in this small menu so several mistakes can be fixed one after another
            bool editing = true;

            while (editing)
            {
                Console.Clear();
                Console.WriteLine("--- Editing Task " + task.Id + " ---");
                PrintTasks(new List<TaskItem> { task });
                Console.WriteLine();
                Console.WriteLine("What do you want to change?");
                Console.WriteLine("1. Title");
                Console.WriteLine("2. Assignee");
                Console.WriteLine("3. Due date");
                Console.WriteLine("4. Priority");
                Console.WriteLine("5. Status");
                Console.WriteLine("6. Go through all fields (Enter keeps a value)");
                Console.WriteLine("0. Finish editing");
                Console.Write("Choose: ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                // Start with the current values, then change only what the user picked
                string title = task.Title;
                string assignee = task.Assignee;
                DateTime dueDate = task.DueDate;
                Priority priority = task.Priority;
                TaskState status = task.Status;

                if (choice == "0")
                {
                    editing = false;
                    continue;
                }
                else if (choice == "1")
                {
                    title = InputHelper.ReadOptionalText("Title", task.Title, 24);
                }
                else if (choice == "2")
                {
                    assignee = InputHelper.ReadOptionalText("Assignee", task.Assignee, 14);
                }
                else if (choice == "3")
                {
                    dueDate = InputHelper.ReadOptionalDate("Due date", task.DueDate);
                }
                else if (choice == "4")
                {
                    priority = InputHelper.ReadOptionalPriority(task.Priority);
                }
                else if (choice == "5")
                {
                    status = InputHelper.ReadOptionalStatus(task.Status, task.StatusText());
                }
                else if (choice == "6")
                {
                    title = InputHelper.ReadOptionalText("Title", task.Title, 24);
                    assignee = InputHelper.ReadOptionalText("Assignee", task.Assignee, 14);
                    priority = InputHelper.ReadOptionalPriority(task.Priority);
                    dueDate = InputHelper.ReadOptionalDate("Due date", task.DueDate);
                    status = InputHelper.ReadOptionalStatus(task.Status, task.StatusText());
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                    InputHelper.Pause();
                    continue;
                }

                SaveEdit(task, title, assignee, dueDate, priority, status);
                InputHelper.Pause();
            }
        }

        // Saves an edit if something really changed, and shows the result
        private void SaveEdit(TaskItem task, string title, string assignee, DateTime dueDate,
                              Priority priority, TaskState status)
        {
            bool changed = title != task.Title
                           || assignee != task.Assignee
                           || dueDate.Date != task.DueDate.Date
                           || priority != task.Priority
                           || status != task.Status;

            if (!changed)
            {
                Console.WriteLine("Nothing changed.");
                return;
            }

            try
            {
                _taskManager.EditTask(task.Id, title, assignee, dueDate, priority, status);
                Console.WriteLine();
                Console.WriteLine("Task " + task.Id + " updated and saved.");
                PrintWarning();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine();
                Console.WriteLine("Could not update task: " + ex.Message);
            }
        }

        private void SearchTasks()
        {
            Console.WriteLine("--- Search Tasks ---");

            if (_taskManager.Count == 0)
            {
                Console.WriteLine("No tasks yet. Add a task first.");
                InputHelper.Pause();
                return;
            }

            Console.WriteLine("1. Search by ID");
            Console.WriteLine("2. Search by title or assignee");
            Console.Write("Choose: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1")
            {
                int id = InputHelper.ReadInt("Enter the task ID: ");
                TaskItem task = _taskManager.FindById(id);

                if (task == null)
                {
                    Console.WriteLine("No task found with ID " + id + ".");
                }
                else
                {
                    // PrintTasks needs a list, so put the one task in a list
                    List<TaskItem> found = new List<TaskItem>();
                    found.Add(task);
                    Console.WriteLine();
                    PrintTasks(found);
                }
            }
            else if (choice == "2")
            {
                string keyword = InputHelper.ReadText("Enter a word to search for: ", 50);
                List<TaskItem> results = _taskManager.SearchByKeyword(keyword);

                Console.WriteLine();
                Console.WriteLine(results.Count + " task(s) found.");

                if (results.Count > 0)
                {
                    Console.WriteLine();
                    PrintTasks(results);
                }
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }

            InputHelper.Pause();
        }

        private void SortTasks()
        {
            Console.WriteLine("--- Sort Tasks ---");

            if (_taskManager.Count == 0)
            {
                Console.WriteLine("No tasks yet. Add a task first.");
                InputHelper.Pause();
                return;
            }

            Console.WriteLine("1. Due date, earliest first (manual insertion sort)");
            Console.WriteLine("2. Priority, highest first (manual bubble sort)");
            Console.WriteLine("3. Due date, earliest first (built-in List.Sort)");
            Console.Write("Choose: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            List<TaskItem> sorted = null;
            string method = "";

            if (choice == "1")
            {
                ISortStrategy strategy = new SortByDueDate();
                sorted = _taskManager.SortTasks(strategy);
                method = strategy.Name;
            }
            else if (choice == "2")
            {
                ISortStrategy strategy = new SortByPriority();
                sorted = _taskManager.SortTasks(strategy);
                method = strategy.Name;
            }
            else if (choice == "3")
            {
                sorted = _taskManager.SortWithBuiltIn();
                method = "Due date, earliest first (built-in List.Sort)";
            }

            if (sorted == null)
            {
                Console.WriteLine("Invalid choice.");
            }
            else
            {
                Console.WriteLine("Sorted by: " + method);
                Console.WriteLine();
                PrintTasks(sorted);
            }

            InputHelper.Pause();
        }

        // ---------- Placeholders (coming soon) ----------

        private void ExportReport()
        {
            Console.WriteLine("[Export report] - coming soon");
            InputHelper.Pause();
        }

        private void ViewLog()
        {
            Console.WriteLine("[View activity log] - coming soon");
            InputHelper.Pause();
        }

        // ---------- Display helper ----------

        // Prints a list of tasks with a header row
        private void PrintTasks(List<TaskItem> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks yet.");
                return;
            }

            Console.WriteLine($"{"ID",-4}{"Title",-25}{"Assignee",-15}{"Due",-12}{"Priority",-10}Status");
            Console.WriteLine(new string('-', 77));

            foreach (TaskItem task in tasks)
            {
                Console.WriteLine(task);
            }
        }
    }
}