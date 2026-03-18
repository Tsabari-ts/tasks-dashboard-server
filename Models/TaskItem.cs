namespace TaskApi.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string TaskDescription { get; set; } = "";
        public int PriorityId { get; set; }
        public int StatusId { get; set; }
        public string DueDate { get; set; } = "";
    }
}