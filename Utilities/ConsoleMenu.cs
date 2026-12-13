using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTracker
{
    public class MenuManager
    {
        // Keeps the menu running until the user chooses to exit
        public void Run()
        {
            bool running = true;

            while (running)
            {
                ShowMainMenu();
                int choice = ReadChoice();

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
                        Console.WriteLine("Goodbye! Tasks will be saved here later.");
                        break;
                    default:
                        Console.WriteLine();
                        Console.WriteLine("Invalid option. Please choose a number from the menu.");
                        Pause();
                        break;
                }
            }
        }

        // Prints the main menu on the screen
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

        // Reads the user's choice safely (no crash if they type letters)
        private int ReadChoice()
        {
            Console.Write("Enter your choice: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int choice))
            {
                return choice;
            }

            // -1 will fall into the "default" case in the switch
            return -1;
        }

        // Waits for the user so they can read the message before the menu clears
        private void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }

        // ---------- Menu options (placeholders for now) ----------

        private void AddTask()
        {
            Console.WriteLine();
            Console.WriteLine("[Add task] - More will be revealed soon!");
            Pause();
        }

        private void ViewAllTasks()
        {
            Console.WriteLine();
            Console.WriteLine("[View all tasks] - More will be revealed soon!");
            Pause();
        }

        private void UpdateTaskStatus()
        {
            Console.WriteLine();
            Console.WriteLine("[Update task status] - More will be revealed soon!");
            Pause();
        }

        private void SearchTasks()
        {
            Console.WriteLine();
            Console.WriteLine("[Search tasks] - More will be revealed soon!");
            Pause();
        }

        private void SortTasks()
        {
            Console.WriteLine();
            Console.WriteLine("[Sort tasks] - More will be revealed soon!");
            Pause();
        }

        private void ExportReport()
        {
            Console.WriteLine();
            Console.WriteLine("[Export report] - More will be revealed soon!");
            Pause();
        }

        private void ViewLog()
        {
            Console.WriteLine();
            Console.WriteLine("[View activity log] - More will be revealed soon!");
            Pause();
        }
    }
}
