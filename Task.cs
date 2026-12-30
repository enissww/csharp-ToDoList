using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList
{
    internal class Task
    {
        public string Title;
        public string Description;
        public string Priority;
        public bool IsCompleted;
        public Task(string T, string D, string P)
        {
            Title = T;
            Description = D;
            Priority = P;
            IsCompleted = false;
        }
    }
}
