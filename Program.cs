using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice = 0;
            TaskManager manager = new TaskManager();
            while (choice != 5)
            {   
                Console.WriteLine("===== TO-DO LIST MANAGER =====");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. Show Tasks");
                Console.WriteLine("3. Complete Task");
                Console.WriteLine("4. Delete Task");
                Console.WriteLine("5. Exit");

                Console.Write("Choose an option: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        manager.AddTask();
                        break;
                    case 2:
                        manager.ShowTask();
                        break;
                    case 3:
                        manager.CompleteTask();
                        break;
                    case 4:
                        manager.DeleteTask();
                        break;
                    case 5:
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }
            }
        }
    }
}
