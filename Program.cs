using System;

namespace TaskManagementSystem
{
    // 2. Define a struct (Value Type - allocated on the Stack)
    public struct TaskPriority
    {
        public int priorityLevel;

        public TaskPriority(int level)
        {
            priorityLevel = level;
        }
    }

    // 3. Define a class (Reference Type - allocated on the Heap)
    public class UserTask
    {
        public string TaskName { get; set; }
        public TaskPriority Priority { get; set; }

        public UserTask(string name, TaskPriority priority)
        {
            TaskName = name;
            Priority = priority;
        }
    }

    class Program
    {
        // 1. Set up the Main method as the entry point
        static void Main(string[] args)
        {
            // Use camelCase for local variables
            int initialLevel = 1;
            string taskDescription = "Complete Project Documentation";

            // Instantiating the struct (Value Type)
            TaskPriority defaultPriority = new TaskPriority(initialLevel);

            // Instantiating the class (Reference Type)
            UserTask myTask = new UserTask(taskDescription, defaultPriority);

            Console.WriteLine($"Task: {myTask.TaskName}");
            Console.WriteLine($"Priority Level: {myTask.Priority.priorityLevel}");

            // Keep console open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}