using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly ILogger<TasksController> _logger;

        public TasksController(ITaskService taskService, ILogger<TasksController> logger)
        {
            _taskService = taskService;
            _logger = logger;
        }

        /// <summary>
        /// Get all tasks
        /// GET /api/tasks
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDTO>>> GetAllTasks()
        {
            try
            {
                var tasks = await _taskService.GetAllTasksAsync();
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllTasks");
                return StatusCode(500, new { message = "An error occurred while retrieving tasks" });
            }
        }

        /// <summary>
        /// Get task by ID
        /// GET /api/tasks/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDTO>> GetTaskById(int id)
        {
            try
            {
                var task = await _taskService.GetTaskByIdAsync(id);
                return Ok(task);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"Task with ID {id} not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in GetTaskById for ID {id}");
                return StatusCode(500, new { message = "An error occurred while retrieving the task" });
            }
        }

        /// <summary>
        /// Create a new task
        /// POST /api/tasks
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<TaskDTO>> CreateTask([FromBody] CreateTaskDTO createTaskDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var task = await _taskService.CreateTaskAsync(createTaskDto);
                return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateTask");
                return StatusCode(500, new { message = "An error occurred while creating the task" });
            }
        }

        /// <summary>
        /// Update an existing task
        /// PUT /api/tasks/{id}
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<TaskDTO>> UpdateTask(int id, [FromBody] UpdateTaskDTO updateTaskDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var task = await _taskService.UpdateTaskAsync(id, updateTaskDto);
                return Ok(task);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"Task with ID {id} not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in UpdateTask for ID {id}");
                return StatusCode(500, new { message = "An error occurred while updating the task" });
            }
        }

        /// <summary>
        /// Delete a task
        /// DELETE /api/tasks/{id}
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTask(int id)
        {
            try
            {
                var result = await _taskService.DeleteTaskAsync(id);
                if (result)
                {
                    return NoContent();
                }

                return NotFound(new { message = $"Task with ID {id} not found" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"Task with ID {id} not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in DeleteTask for ID {id}");
                return StatusCode(500, new { message = "An error occurred while deleting the task" });
            }
        }

        /// <summary>
        /// Toggle task status (Pending <-> Completed)
        /// PATCH /api/tasks/{id}/toggle
        /// </summary>
        [HttpPatch("{id}/toggle")]
        public async Task<ActionResult<TaskDTO>> ToggleTaskStatus(int id)
        {
            try
            {
                var task = await _taskService.ToggleTaskStatusAsync(id);
                return Ok(task);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = $"Task with ID {id} not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in ToggleTaskStatus for ID {id}");
                return StatusCode(500, new { message = "An error occurred while toggling the task status" });
            }
        }
    }
}
