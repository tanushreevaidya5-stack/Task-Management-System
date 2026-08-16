using TaskManagementSystem.Services;

TaskService service = new TaskService();

Console.WriteLine("=================================");
Console.WriteLine("     TASK MANAGEMENT SYSTEM");
Console.WriteLine("=================================");

Console.Write("Username: ");
string username = Console.ReadLine();

Console.Write("Password: ");
string password = Console.ReadLine();

if (username != "admin" || password != "1234")
{
    Console.WriteLine("\nInvalid Login.");
    return;
}

Console.WriteLine("\nLogin Successful!");

while (true)
{
    Console.WriteLine("\n===== MENU =====");
    Console.WriteLine("1. Add Task");
    Console.WriteLine("2. View Tasks");
    Console.WriteLine("3. Search Task");
    Console.WriteLine("4. Update Task Status");
    Console.WriteLine("5. Delete Task");
    Console.WriteLine("6. Exit");

    Console.Write("Enter Choice: ");

    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            service.AddTask();
            break;
        case 2:
            service.ViewTasks();
            break;
        case 3:
            service.SearchTask();
            break;
        case 4:
            service.UpdateStatus();
            break;
        case 5:
            service.DeleteTask();
            break;
        case 6:
            return;
        default:
            Console.WriteLine("Invalid Choice.");
            break;
    }
}
