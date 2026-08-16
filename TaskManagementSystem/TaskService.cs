using TaskManagementSystem.Models;

namespace TaskManagementSystem.Services
{
    public class TaskService
    {
        private List<TaskItem> tasks = new List<TaskItem>();

        public void AddTask()
        {
            TaskItem task = new TaskItem();

            Console.Write("Task ID: ");
            task.TaskId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Title: ");
            task.Title = Console.ReadLine();

            Console.Write("Assigned To: ");
            task.AssignedTo = Console.ReadLine();

            Console.Write("Priority (High/Medium/Low): ");
            task.Priority = Console.ReadLine();

            task.Status = "Pending";

            Console.Write("Due Date (yyyy-mm-dd): ");
            task.DueDate = Convert.ToDateTime(Console.ReadLine());

            tasks.Add(task);

            Console.WriteLine("\nTask Added Successfully.");
        }

        public void ViewTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo Tasks Found.");
                return;
            }

            Console.WriteLine("\n========== TASK LIST ==========");

            foreach (var task in tasks)
            {
                Console.WriteLine($"ID : {task.TaskId}");
                Console.WriteLine($"Title : {task.Title}");
                Console.WriteLine($"Assigned To : {task.AssignedTo}");
                Console.WriteLine($"Priority : {task.Priority}");
                Console.WriteLine($"Status : {task.Status}");
                Console.WriteLine($"Due Date : {task.DueDate:dd-MM-yyyy}");
                Console.WriteLine("--------------------------------------");
            }
        }

        public void SearchTask()
        {
            Console.Write("Enter Task ID: ");

            int id = Convert.ToInt32(Console.ReadLine());

            TaskItem task = tasks.FirstOrDefault(t => t.TaskId == id);

            if (task == null)
            {
                Console.WriteLine("\nTask Not Found.");
                return;
            }

            Console.WriteLine($"Title : {task.Title}");
            Console.WriteLine($"Assigned To : {task.AssignedTo}");
            Console.WriteLine($"Priority : {task.Priority}");
            Console.WriteLine($"Status : {task.Status}");
            Console.WriteLine($"Due Date : {task.DueDate:dd-MM-yyyy}");
        }

        public void UpdateStatus()
        {
            Console.Write("Enter Task ID: ");

            int id = Convert.ToInt32(Console.ReadLine());

            TaskItem task = tasks.FirstOrDefault(t => t.TaskId == id);

            if (task == null)
            {
                Console.WriteLine("\nTask Not Found.");
                return;
            }

            Console.Write("New Status (Pending/In Progress/Completed): ");
            task.Status = Console.ReadLine();

            Console.WriteLine("\nTask Updated Successfully.");
        }

        public void DeleteTask()
        {
            Console.Write("Enter Task ID: ");

            int id = Convert.ToInt32(Console.ReadLine());

            TaskItem task = tasks.FirstOrDefault(t => t.TaskId == id);

            if (task == null)
            {
                Console.WriteLine("\nTask Not Found.");
                return;
            }

            tasks.Remove(task);

            Console.WriteLine("\nTask Deleted Successfully.");
        }
    }
}
