namespace TaskApi.Models
{
    public class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public TaskItem? TaskItemData { get; set; }

        public static OperationResult Ok(TaskItem? TaskItemData, string message = "") => new OperationResult
        {
            Success = true,
            Message = message,
            TaskItemData = TaskItemData
        };

        public static OperationResult Fail(string message = "") => new OperationResult
        {
            Success = false,
            Message = message
        };
    }
}