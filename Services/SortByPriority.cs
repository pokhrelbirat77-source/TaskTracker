using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Models;

namespace TaskTracker
{
    /// <summary>
    /// Sorts tasks by priority (High first) using a manual BUBBLE SORT.
    /// If two tasks have the same priority, the earlier due date comes first.
    /// </summary>
    public class SortByPriority : ISortStrategy
    {
        public string Name => "Priority, highest first (manual bubble sort)";

        public List<TaskItem> Sort(List<TaskItem> tasks)
        {
            List<TaskItem> sorted = new List<TaskItem>(tasks);

            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - 1 - i; j++)
                {
                    TaskItem a = sorted[j];
                    TaskItem b = sorted[j + 1];

                    // Swap if a should come AFTER b
                    bool wrongOrder = a.Priority < b.Priority
                                      || (a.Priority == b.Priority && a.DueDate > b.DueDate);

                    if (wrongOrder)
                    {
                        sorted[j] = b;
                        sorted[j + 1] = a;
                    }
                }
            }

            return sorted;
        }
    }
}
