using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "عنوان وظیفه الزامی است")]
        [StringLength(100)]
        public string Title { get; set; } = "";

        public string? Description { get; set; }

        public bool IsCompleted { get; set; } = false;

        public bool IsInProgress { get; set; } = false;

        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(3);

        public string Priority { get; set; } = "Medium"; // Low, Medium, High
    }
}
