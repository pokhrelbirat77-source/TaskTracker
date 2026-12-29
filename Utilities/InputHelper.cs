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
    /// Handles everything to do with reading input from the user.
    /// Every method keeps asking until the input is valid, so the program cannot crash.
    /// Static means we can call it without creating an object: InputHelper.ReadInt(...)
    /// </summary>
    public static class InputHelper
    {
        // Waits so the user can read the message before the screen clears
        public static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }

        // Keeps asking until the user types some text that is not too long
        public static string ReadText(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("This field cannot be empty.");
                }
                else if (input.Trim().Length > maxLength)
                {
                    Console.WriteLine("Maximum " + maxLength + " characters.");
                }
                else
                {
                    return input.Trim();
                }
            }
        }

        // Keeps asking until the user types a whole number
        public static int ReadInt(string prompt)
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
        public static DateTime ReadDate(string prompt)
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
        public static Priority ReadPriority()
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
        public static TaskState ReadStatus()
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