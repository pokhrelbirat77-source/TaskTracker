using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Models;

namespace TaskTracker
{
    /// <summary>
    /// Strategy pattern: every sorting method has the same shape,
    /// so the program can swap one for another.
    /// </summary>
    public interface ISortStrategy
    {
        // Name shown to the user
        string Name { get; }

        // Returns a new sorted list (the original list is not changed)
        List<TaskItem> Sort(List<TaskItem> tasks);
    }
}
