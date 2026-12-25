using Microsoft.EntityFrameworkCore;

namespace ToDoListTask.Models
{
    [PrimaryKey(nameof(ID))]
    public class Task
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DeadLine { get; set; }
        public string? File { get; set; }

    }
}
