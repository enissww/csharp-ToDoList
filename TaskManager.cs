using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList
{
    internal class TaskManager
    {
        Task[] tasks = new Task[100];
        int taskCount = 0;

        public void AddTask()
        {
            if (taskCount == tasks.Length)
            {
                Console.WriteLine("The tasks are full!");
                return;
            }

            Console.Write("Enter your title: ");
            string title = Console.ReadLine();
            Console.WriteLine("Enter task description:");
            string description = Console.ReadLine();
            Console.WriteLine("Enter task priority (Low, Medium, High):");
            string priority = Console.ReadLine();
            tasks[taskCount] = new Task(title, description, priority);
            taskCount++;
            Console.WriteLine("Succesfully added task!");
        }
        public void ShowTask()
        {
            if (taskCount == 0)
            {
                Console.WriteLine("No tasks found!");
                return;
            }

            for (int i = 0; i < taskCount; i++)
            {
                Console.WriteLine(tasks[i].Title);
                Console.WriteLine(tasks[i].Description);
                Console.WriteLine(tasks[i].Priority);

                if (tasks[i].IsCompleted == true)
                {
                    Console.WriteLine("Completed!");
                }
                else
                {
                    Console.WriteLine("Pending");
                }
            }
        }
        public void CompleteTask()
        {
            if (taskCount == 0)
            {
                Console.WriteLine("No tasks found!");
                return;
            }

            for(int i = 0;i < taskCount; i++)
            {
                Console.WriteLine((i + 1) + ". " + tasks[i].Title);
            }

            Console.Write("Enter your task num: ");
            int taskNum = int.Parse(Console.ReadLine());
            if (taskNum < 1 || taskNum > taskCount)
            {
                Console.WriteLine("Invalid num");
                return;
            }

            tasks[taskNum - 1].IsCompleted = true;

            Console.WriteLine("Task successfully completed!");
        }
        public void DeleteTask()
        {   
            //proverka dali ima zadachi
            if (taskCount == 0) 
            {
                Console.WriteLine("No tasks found!");
                return;
            } 

            //pokazva zadachite s nomera
            for (int i = 0; i < taskCount; i++)
            {
                Console.WriteLine(i+1 + ". " + tasks[i].Title);
            }

            Console.Write("Choose task number: ");
            int taskNum = int.Parse(Console.ReadLine());
            if (taskNum < 1 || taskNum > taskCount)
            {
                Console.WriteLine("Invalid task!");
                return;
            }
            for (int i = taskNum - 1; i < taskCount - 1; i--)
            {
                tasks[i] = tasks[i + 1];
            }
            taskCount--;
            Console.WriteLine("Task successfully deleted!");
        }
    }
}
