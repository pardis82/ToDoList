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
            List<string> tasks = new List<string>();
            List <bool> status = new List<bool>();
            Console.WriteLine("welcome to the to do list app");
            
            while (true)
            {
                Console.Write("write Add to add a task ,\n write show to see your list ,\n write delete to remove a task and \n write done to ckeck the task off your list or \n type exit to quit : ");
                switch (Console.ReadLine().ToLower())
                {
                    case "add":
                        AddTasks(tasks, status);
                        break;
                    case "show":
                        ShowTasks(tasks, status);
                        break;
                    case "delete":
                        if (tasks.Count== 0)
                        {
                            Console.WriteLine("Can't delete from an empty list");
                        }
                        else
                        {
                            RemoveTask(tasks, status);
                        }
                            
                        break;
                    case "done":
                        if (tasks.Count == 0)
                        {
                            Console.WriteLine("you have an empty list");
                        }
                        else
                        {
                            CompleteTasks(tasks, status);
                        }
                        break;

                    case "exit":
                        Console.WriteLine("bye! ");
                        break;

                    default:
                        Console.WriteLine("please type one of the given options");
                        break;
                }
            }
            


        }

        static void AddTasks(List<string> tasks, List<bool> status)
        {

            while (true)
            {
                Console.Write("What is your  task ? (type exit if you want to stop) ");
                string taskinput = Console.ReadLine();
                if (taskinput.ToLower().Equals("exit"))
                {
                    Console.WriteLine("exited");
                    break;

                }
                else
                {
                    tasks.Add(taskinput);
                    status.Add(false);
                }
            }
           
        }

        static void ShowTasks (List<string> tasks , List<bool> status)
        {
            Console.WriteLine("here's your to do list :");
            for (int i =0; i<tasks.Count; i++)
            {
                string completed = status[i] ? "X" : "[]";
                Console.WriteLine($"[{i+1}] {tasks[i]}  {completed}");
            }
        }

        static void RemoveTask (List<string> tasks, List<bool> status)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("empty list");
            }
            else
            {
                while (true)
                {
                    
                    ShowTasks(tasks, status);
                    Console.Write("which task to do want to remove ? type its' number or type exit to quit : ");
                    string tasknuminput = Console.ReadLine();
                    if (int.TryParse(tasknuminput, out int tasknum))
                        if (tasknum >= 1 && tasknum <= tasks.Count)
                        {
                            tasks.RemoveAt(tasknum - 1);
                            status.RemoveAt(tasknum - 1);
                            Console.WriteLine("task removed! ");
                        }
                        else
                        {
                            Console.WriteLine($"Please enter a number between 1 and {tasks.Count})");
                        }
                    else if (tasknuminput.ToLower().Equals("exit")) {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("please enter the task's number");
                    }
                }
                
            }
                
        }

        static void CompleteTasks(List<string> tasks, List<bool> status)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("empty list");
            }
            else
            {
                while (true)
                {
                    
                    ShowTasks(tasks, status);
                    Console.Write("which task to do want to mark as completed ? type its' number or type exit to quit: ");
                    string tasknuminput = Console.ReadLine();
                    if (int.TryParse(tasknuminput, out int tasknum))
                        if (tasknum >= 1 && tasknum <= tasks.Count)
                        {

                            status[tasknum - 1] = true;
                            Console.WriteLine("tasks updated ");


                        }
                        else
                        {
                            Console.WriteLine($"Please enter a number between 1 and {tasks.Count})");
                        }
                    else if (tasknuminput.ToLower().Equals("exit"))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("please enter the task's number");
                    }
                }
               
            }
                
        }
    }
}
