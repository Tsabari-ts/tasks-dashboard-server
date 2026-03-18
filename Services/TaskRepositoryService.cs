using System.Text.Json;
using TaskApi.Models;

namespace TaskApi.Services
{
    public class TaskRepositoryService
    {
        private readonly IWebHostEnvironment _env;
        private readonly string _filePath;

        public TaskRepositoryService(IWebHostEnvironment env)
        {
            _env = env;
            _filePath = Path.Combine(_env.ContentRootPath, "tasks.json");
        }

        public List<TaskItem> GetAllTasks()
        {
            return ReadDataFromFile();
        }

        public OperationResult CreateTask(TaskItem taskData)
        {
            try
            {
                var tasks = ReadDataFromFile();

                taskData.Id = tasks.Any() ? tasks.Max(t => t.Id) + 1 : 1;
                tasks.Add(taskData);

                WriteDataToFile(tasks);

                return OperationResult.Ok(taskData, "Task created successfully");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Failed to create task: {ex.Message}");
            }
        }

        public OperationResult UpdateTask(int taskId, TaskItem taskData)
        {
            try
            {
                var tasks = ReadDataFromFile();
                var index = tasks.FindIndex(t => t.Id == taskId);

                if (index < 0)
                {
                    return OperationResult.Fail("Task not found");
                }

                taskData.Id = taskId;
                tasks[index] = taskData;
                WriteDataToFile(tasks);

                return OperationResult.Ok(taskData, "Task updated successfully");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Failed to update task: {ex.Message}");
            }
        }

        public OperationResult DeleteTask(int taskId)
        {
            try
            {
                var tasks = ReadDataFromFile();
                var index = tasks.FindIndex(t => t.Id == taskId);

                if (index < 0)
                    return OperationResult.Fail("Task not found");

                var deletedTask = tasks[index];
                tasks.RemoveAt(index);

                WriteDataToFile(tasks);

                return OperationResult.Ok(deletedTask, "Task deleted successfully");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Failed to update task: {ex.Message}");
            }
        }

        private List<TaskItem> ReadDataFromFile()
        {
            if (!File.Exists(_filePath))
                return new List<TaskItem>();

            var json = File.ReadAllText(_filePath);
            var data = JsonSerializer.Deserialize<TasksWrapper>(json);
            return data?.Tasks ?? new List<TaskItem>();
        }

        private void WriteDataToFile(List<TaskItem> tasks)
        {
            var wrapper = new TasksWrapper { Tasks = tasks };

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,            
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            var json = JsonSerializer.Serialize(wrapper, options);
            File.WriteAllText(_filePath, json);
        }
    }
}