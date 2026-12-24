using System;
using System.Collections.Generic;
using System.Text;
using TaskForge.Domain.Entities.Abstracts;

namespace TaskForge.Domain.Entities
{
    public class Task : BaseEntity<Guid>
    {
        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = default!;

        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public TaskStatus Status { get; set; }
        public DateTime DuoDate { get; set; }
        public int Priority { get; set; }
        public Guid ReporterId { get; set; }
        public User Reporter { get; set; } = default!;
        public List<TaskLabel> TaskLabels { get; set; } = default!;
        public List<TaskComment> TaskComments { get; set; } = default!;
        public List<TaskAssignments> TaskAssignments { get; set; } = default!;


    }

    public enum TaskStatus
    {
        Todo = 0,
        InProgress = 1,
        Done = 2,
        Archived = 3,
        canceled = 4

    }
    public enum TaskPriority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Urgent = 4
    }
}


