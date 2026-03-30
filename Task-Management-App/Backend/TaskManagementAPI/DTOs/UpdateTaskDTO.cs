using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs
{
    public class UpdateTaskDTO
    {
        [Required]
        [StringLength(200, MinimumLength = 3,
            ErrorMessage = "Task title must be between 3 and 200 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
