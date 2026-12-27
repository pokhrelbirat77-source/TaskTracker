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
    /// Shows the menu and talks to the user.
    /// The data work is done by TaskManager.
    /// </summary>
    public class MenuManager
    {
        // The object that stores all the tasks
        private TaskManager _taskManager = new TaskManager();

        // Keeps the menu running until the user chooses to exit
        public void Run()
        {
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
                        SearchTasks();
                        break;
                    case 5:
                        SortTasks();
                        break;
                    case 6:
                        ExportReport();
                        break;
                    case 7:
                        ViewLog();
                        break;
                    case 0:
                        running = false;
                        Console.WriteLine();
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine();
                        Console.WriteLine("Invalid option. Please choose a number from the menu.");
                        Pause();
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
            Console.WriteLine("4. Search tasks");
            Console.WriteLine("5. Sort tasks");
            Console.WriteLine("6. Export report (overdue / upcoming)");
            Console.WriteLine("7. View activity log");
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

        // Waits so the user can read the message before the menu clears
        private void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }

        // ---------- Menu options ----------

        private void AddTask()
        {
            Console.WriteLine("--- Add New Task ---");

            try
            {
                string title = ReadText("Title: ");
                string assignee = ReadText("Assignee: ");
                DateTime dueDate = ReadDate("Due date (dd/MM/yyyy): ");
                Priority priority = ReadPriority();

                TaskItem task = _taskManager.CreateTask(title, assignee, dueDate, priority);
                Console.WriteLine();
                Console.WriteLine("Task created successfully! ID: " + task.Id);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine();
                Console.WriteLine("Could not create task: " + ex.Message);
            }

            Pause();
        }

        private void ViewAllTasks()
        {
            Console.WriteLine("--- All Tasks ---");

            PrintTasks(_taskManager.GetAllTasks());

            Pause();
        }

        private void UpdateTaskStatus()
        {
            Console.WriteLine("--- Update Task Status ---");

            // Nothing to update if there are no tasks
            if (_taskManager.Count == 0)
            {
                Console.WriteLine("No tasks yet. Add a task first.");
                Pause();
                return;
            }

            // Show the tasks so the user can see the IDs
            PrintTasks(_taskManager.GetAllTasks());
            Console.WriteLine();

            int id = ReadInt("Enter the ID of the task to update: ");
            TaskItem task = _taskManager.FindById(id);

            if (task == null)
            {
                Console.WriteLine("No task found with ID " + id + ".");
                Pause();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Selected: " + task);
            Console.WriteLine("Current status: " + task.Status);

            TaskState newStatus = ReadStatus();

            if (newStatus == task.Status)
            {
                Console.WriteLine("The task already has that status. Nothing changed.");
            }
            else
            {
                _taskManager.UpdateStatus(id, newStatus);
                Console.WriteLine();
                Console.WriteLine("Task " + id + " is now: " + newStatus);
            }

            Pause();
        }

        private void SearchTasks()
        {
            Console.WriteLine("--- Search Tasks ---");

            if (_taskManager.Count == 0)
            {
                Console.WriteLine("No tasks yet. Add a task first.");
                Pause();
                return;
            }

            Console.WriteLine("1. Search by ID");
            Console.WriteLine("2. Search by title or assignee");
            Console.Write("Choose: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1")
            {
                int id = ReadInt("Enter the task ID: ");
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
                string keyword = ReadText("Enter a word to search for: ");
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

            Pause();
        }

        private void SortTasks()
        {
            Console.WriteLine("--- Sort Tasks ---");

            if (_taskManager.Count == 0)
            {
                Console.WriteLine("No tasks yet. Add a task first.");
                Pause();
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

            Pause();
        }

        // ---------- Placeholders (coming soon) ----------

        private void ExportReport()
        {
            Console.WriteLine("[Export report] - coming soon");
            Pause();
        }

        private void ViewLog()
        {
            Console.WriteLine("[View activity log] - coming soon");
            Pause();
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
            Console.WriteLine(new string('-', 75));

            foreach (TaskItem task in tasks)
            {
                Console.WriteLine(task);
            }
        }

        // ---------- Input helpers ----------

        // Keeps asking until the user types something (not empty)
        private string ReadText(string prompt)
        {
            string input;

            do
            {
                Console.Write(prompt);
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("This field cannot be empty.");
                }
            } while (string.IsNullOrWhiteSpace(input));

            return input;
        }

        // Keeps asking until the user types a whole number
        private int ReadInt(string prompt)
        {
            int number;

            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out number))
                {
                    return number;
                }

                Console.WriteLine("Please enter a valid number.");
            }
        }

        // Keeps asking until the user types a valid date in dd/MM/yyyy format
        private DateTime ReadDate(string prompt)
        {
            DateTime date;

            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (DateTime.TryParseExact(input, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out date))
                {
                    return date;
                }

                Console.WriteLine("Invalid date. Example: 25/12/2026");
            }
        }

        // Lets the user pick a priority by number
        private Priority ReadPriority()
        {
            while (true)
            {
                Console.WriteLine("Priority: 1 = Low, 2 = Medium, 3 = High");
                Console.Write("Choose priority: ");
                string input = Console.ReadLine();

                if (input == "1") return Priority.Low;
                if (input == "2") return Priority.Medium;
                if (input == "3") return Priority.High;

                Console.WriteLine("Please enter 1, 2 or 3.");
            }
        }

        // Lets the user pick a new status by number
        private TaskState ReadStatus()
        {
            while (true)
            {
                Console.WriteLine("New status: 1 = To-Do, 2 = In Progress, 3 = Done");
                Console.Write("Choose status: ");
                string input = Console.ReadLine();

                if (input == "1") return TaskState.ToDo;
                if (input == "2") return TaskState.InProgress;
                if (input == "3") return TaskState.Done;

                Console.WriteLine("Please enter 1, 2 or 3.");
            }
        }
    }
}