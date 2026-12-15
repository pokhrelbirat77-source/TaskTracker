using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TaskTracker.Models
{
    /// <summary>
    /// The stages a task moves through as work progresses.
    /// </summary>
    public enum TaskStatus
    {
        ToDo,
        InProgress,
        Done
    }
}