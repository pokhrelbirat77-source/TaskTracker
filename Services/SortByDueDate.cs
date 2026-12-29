using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Models;

namespace TaskTracker
{
    /// <summary>
    /// Sorts tasks by due date (earliest first) using a manual INSERTION SORT.
    /// It uses TaskItem.CompareTo, so it gives the same order as the built-in List.Sort().
    /// </summary>
    public class SortByDueDate : ISortStrategy
    {
        public string Name => "Due date, earliest first (manual insertion sort)";

        public List<TaskItem> Sort(List<TaskItem> tasks)
        {
            // Work on a copy so the original order is kept
            List<TaskItem> sorted = new List<TaskItem>(tasks);

            for (int i = 1; i < sorted.Count; i++)
            {
                TaskItem current = sorted[i];
                int j = i - 1;

                // Move tasks that should come after "current" one place to the right
                while (j >= 0 && sorted[j].CompareTo(current) > 0)
                {
                    sorted[j + 1] = sorted[j];
                    j--;
                }

                // Put the current task in the gap
                sorted[j + 1] = current;
            }

            return sorted;
        }
    }
}