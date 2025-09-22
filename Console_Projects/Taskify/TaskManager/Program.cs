using System;
using TaskManager.Models;

namespace TaskManger;

class Program
{

    static void Main(string[] args)
    {
        TaskModel t1 = new TaskModel(1, "Task 1", "Description for Task 1", DateTime.Now.AddDays(5), TaskPriorityLevel.High);

       


    }
}
