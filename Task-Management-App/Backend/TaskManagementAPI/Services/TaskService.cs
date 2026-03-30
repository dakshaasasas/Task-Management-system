using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;
using Task = TaskManagementAPI.Models.Task; // Resolve ambiguity
using TaskStatus = TaskManagementAPI.Models.TaskStatus; // Resolve ambiguity

namespace TaskManagementAPI.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDTO>> GetAllTasksAsync();
        Task<TaskDTO> GetTaskByIdAsync(int id);
        Task<TaskDTO> CreateTaskAsync(CreateTaskDTO createTaskDto);
        Task<TaskDTO> UpdateTaskAsync(int id, UpdateTaskDTO updateTaskDto);
        Task<bool> DeleteTaskAsync(int id);
        Task<TaskDTO> ToggleTaskStatusAsync(int id);
    }

    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TaskService> _logger;

        public TaskService(ApplicationDbContext context, ILogger<TaskService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<TaskDTO>> GetAllTasksAsync()
        {
            try
            {
                var tasks = await _context.Tasks
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();

                return tasks.Select<Task, TaskDTO>(MapToDto).ToList(); // Explicitly specify type arguments
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all tasks");
                throw;
            }
        }

        public async Task<TaskDTO> GetTaskByIdAsync(int id)
        {
            try
            {
                var task = await _context.Tasks.FindAsync(id);
                if (task == null)
                {
                    throw new KeyNotFoundException($"Task with ID {id} not found");
                }

                return MapToDto(task);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving task with ID {id}");
                throw;
            }
        }

        public async Task<TaskDTO> CreateTaskAsync(CreateTaskDTO createTaskDto)
        {
            try
            {
                var task = new Task
                {
                    Title = createTaskDto.Title,
                    Description = createTaskDto.Description,
                    Status = TaskStatus.Pending,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Tasks.Add(task);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Task created with ID {task.Id}");
                return MapToDto(task);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating task");
                throw;
            }
        }

        public async Task<TaskDTO> UpdateTaskAsync(int id, UpdateTaskDTO updateTaskDto)
        {
            try
            {
                var task = await _context.Tasks.FindAsync(id);
                if (task == null)
                {
                    throw new KeyNotFoundException($"Task with ID {id} not found");
                }

                task.Title = updateTaskDto.Title;
                task.Description = updateTaskDto.Description;
                task.UpdatedAt = DateTime.UtcNow;

                // Handle status change
                if (Enum.TryParse<TaskStatus>(updateTaskDto.Status, out var status))
                {
                    if (status == TaskStatus.Completed && task.Status != TaskStatus.Completed)
                    {
                        task.CompletedAt = DateTime.UtcNow;
                    }
                    else if (status == TaskStatus.Pending && task.Status == TaskStatus.Completed)
                    {
                        task.CompletedAt = null;
                    }

                    task.Status = status;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Task with ID {id} updated");
                return MapToDto(task);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating task with ID {id}");
                throw;
            }
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            try
            {
                var task = await _context.Tasks.FindAsync(id);
                if (task == null)
                {
                    throw new KeyNotFoundException($"Task with ID {id} not found");
                }

                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Task with ID {id} deleted");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting task with ID {id}");
                throw;
            }
        }

        public async Task<TaskDTO> ToggleTaskStatusAsync(int id)
        {
            try
            {
                var task = await _context.Tasks.FindAsync(id);
                if (task == null)
                {
                    throw new KeyNotFoundException($"Task with ID {id} not found");
                }

                task.Status = task.Status == TaskStatus.Pending ? TaskStatus.Completed : TaskStatus.Pending;
                task.UpdatedAt = DateTime.UtcNow;

                if (task.Status == TaskStatus.Completed)
                {
                    task.CompletedAt = DateTime.UtcNow;
                }
                else
                {
                    task.CompletedAt = null;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Task with ID {id} status toggled to {task.Status}");
                return MapToDto(task);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error toggling task status for ID {id}");
                throw;
            }
        }

        private static TaskDTO MapToDto(Task task)
        {
            return new TaskDTO
            {
                Id = task.Id,
                Title = task.Title ?? string.Empty,
                Description = task.Description ?? string.Empty,
                Status = task.Status.ToString(),
                CreatedAt = task.CreatedAt,
                CompletedAt = task.CompletedAt,
                UpdatedAt = task.UpdatedAt
            };
        }
    }
}
