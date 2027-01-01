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
        private const string DateFormat = "dd/MM/yyyy";

        // Waits so the user can read the message before the screen clears
        public static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }

        // ---------- Used when ADDING a task ----------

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

        // Reads a NEW due date. Past dates are rejected straight away.
        // If the user just presses Enter, the suggested (automatic) date is used.
        public static DateTime ReadNewDueDate(string prompt, DateTime suggested)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                // Enter = automatic date
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Automatic due date chosen: " + suggested.ToString(DateFormat));
                    return suggested;
                }

                DateTime date;

                if (!TryParseDate(input, out date))
                {
                    Console.WriteLine("Invalid date. Example: " + ExampleDate());
                }
                else if (date.Date < DateTime.Today)
                {
                    Console.WriteLine("That date is in the past. Enter today or a future date.");
                }
                else
                {
                    return date;
                }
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

        // ---------- Used when EDITING a task (Enter = keep the current value) ----------

        public static string ReadOptionalText(string label, string current, int maxLength)
        {
            while (true)
            {
                Console.Write(label + " [" + current + "] (Enter = keep): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    return current;
                }

                if (input.Trim().Length > maxLength)
                {
                    Console.WriteLine("Maximum " + maxLength + " characters.");
                }
                else
                {
                    return input.Trim();
                }
            }
        }

        public static DateTime ReadOptionalDate(string label, DateTime current)
        {
            while (true)
            {
                Console.Write(label + " [" + current.ToString(DateFormat) + "] (Enter = keep): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    return current;
                }

                DateTime date;

                if (!TryParseDate(input, out date))
                {
                    Console.WriteLine("Invalid date. Example: " + ExampleDate());
                }
                else if (date.Date < DateTime.Today && date.Date != current.Date)
                {
                    // Typing the same old date again is allowed, a NEW past date is not
                    Console.WriteLine("That date is in the past. Enter today or a future date.");
                }
                else
                {
                    return date;
                }
            }
        }

        public static Priority ReadOptionalPriority(Priority current)
        {
            while (true)
            {
                Console.Write("Priority [" + current + "] (1 = Low, 2 = Medium, 3 = High, Enter = keep): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) return current;
                if (input.Trim() == "1") return Priority.Low;
                if (input.Trim() == "2") return Priority.Medium;
                if (input.Trim() == "3") return Priority.High;

                Console.WriteLine("Please enter 1, 2, 3 or press Enter.");
            }
        }

        public static TaskState ReadOptionalStatus(TaskState current, string currentText)
        {
            while (true)
            {
                Console.Write("Status [" + currentText + "] (1 = To-Do, 2 = In Progress, 3 = Done, Enter = keep): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) return current;
                if (input.Trim() == "1") return TaskState.ToDo;
                if (input.Trim() == "2") return TaskState.InProgress;
                if (input.Trim() == "3") return TaskState.Done;

                Console.WriteLine("Please enter 1, 2, 3 or press Enter.");
            }
        }

        // ---------- Small private helpers ----------

        private static bool TryParseDate(string input, out DateTime date)
        {
            return DateTime.TryParseExact(input.Trim(), DateFormat, CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, out date);
        }

        // An example date one week from today, so the example is never in the past
        private static string ExampleDate()
        {
            return DateTime.Today.AddDays(7).ToString(DateFormat);
        }
    }
}