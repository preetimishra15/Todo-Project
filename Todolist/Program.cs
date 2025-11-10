using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todolist
{
    class Program
    {
        static List<string> tasks = new List<string>();
        static void Main(string[] args)
        {
            bool showmenu = true;
            while (showmenu)
            {
                showmenu = Mainmenu();
            }

        }

       private static bool Mainmenu()
        {
            Console.Clear();
            Console.WriteLine("choose and option:");
            Console.WriteLine("1) Add task");
            Console.WriteLine("2) Retrive task");
            Console.WriteLine("3) edit task");
            Console.WriteLine("4) delete task");
            Console.WriteLine("5) exit");
             
             switch (Console.ReadLine())
            {
                case "1":
                    Addtask();
                        return true;
                case "2":
                    Gettask();
                    return true;
                case "3":
                    EditTask();
                    return true;
                case "4":
                    DeleteTask();
                    return true;

                case "5":
                    Console.WriteLine("\nGoodBye");
                    return false;

                default: Console.WriteLine("\n Invalid option");
                    Console.WriteLine("enteranykey to continue...");
                        return true;
                    Console.ReadKey();
            }

           
        }
        public static void Addtask()
        {
            
            Console.WriteLine("=== ADD TASK ===\n");
            Console.WriteLine("enter task");

            string task = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(task))
            {
                Console.WriteLine("task cannot empty");
            }
            else { tasks.Add(task);
                Console.WriteLine("Tak added successfully");


            }

            Console.WriteLine("press any key to continue");
            Console.ReadKey();
          
        }

        private static void Gettask()
        {
            Console.Clear();
            Console.WriteLine("==Your task ==");
                if(tasks.Count ==0)
                {
                Console.WriteLine("no task found");

            }
            else
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    Console.WriteLine($"{i+1 }.{tasks[i]}");
                }

            }

            Console.WriteLine("\npress any key to continue.....");
            Console.ReadLine();
        }
        public static void EditTask()
        {
            
        }
        public static bool DeleteTask()
        {
            return true;
        }
    }
}
