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

        public string Description { get; set; } = "";

        public string Employee { get; set; } = "";

        public WorkStatus Status { get; set; } = WorkStatus.ToDo;

        public string Priority { get; set; } = "Средний";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime Deadline { get; set; } = DateTime.Now.AddDays(3);

        public bool IsOverdue =>
            Status != WorkStatus.Done && Deadline < DateTime.Now;
    }
}