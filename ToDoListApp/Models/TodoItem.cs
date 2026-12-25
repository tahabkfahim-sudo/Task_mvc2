using System.ComponentModel.DataAnnotations;

namespace ToDoListApp.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; } = "";

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime Deadline { get; set; }

        // اسم الملف بس، والملف نفسه في wwwroot/files
        // string? عشان المهمة ينفع تتحفظ من غير ملف
        [MaxLength(200)]
        public string? FilePath { get; set; }
    }
}
