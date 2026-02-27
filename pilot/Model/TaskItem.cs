using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pilot.Model
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = "";
        public WorkStatus Status { get; set; } = WorkStatus.ToDo;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
