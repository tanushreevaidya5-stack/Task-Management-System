namespace TaskManagementSystem.Models
{
    public class TaskItem
    {
        public int TaskId { get; set; }

        public string Title { get; set; }

        public string AssignedTo { get; set; }

        public string Priority { get; set; }

        public string Status { get; set; }

        public DateTime DueDate { get; set; }
    }
}
