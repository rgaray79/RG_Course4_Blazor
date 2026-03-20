using System.ComponentModel.DataAnnotations;

namespace RG_Course4_Blazor.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Task name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }
    }
}