using Microsoft.AspNetCore.Mvc;
using TaskApi.Models;
using TaskApi.Services;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly TaskRepositoryService _repository;
        public TasksController(TaskRepositoryService repository)
        {
            _repository = repository;
        }

        [HttpGet("GetAllTasks")]
        public IActionResult GetAllTasks()
        {
            return Ok(_repository.GetAllTasks());
        }

        [HttpPost("CreateTask")]
        public IActionResult CreateTask([FromBody] TaskItem task)
        {
            var result = _repository.CreateTask(task);

            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpPut("UpdateTask/{taskId}")]
        public IActionResult UpdateTask(int taskId, [FromBody] TaskItem task)
        {
            var result = _repository.UpdateTask(taskId, task);

            if (result.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }

        [HttpDelete("DeleteTask/{id}")]
        public IActionResult DeleteTask(int id)
        {
            var result = _repository.DeleteTask(id);

            if (result.Success)
                return Ok(result);
            else
                return NotFound(result);
        }
    }
}