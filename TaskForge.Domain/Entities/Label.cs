using System;
using System.Collections.Generic;
using System.Text;
using TaskForge.Domain.Entities.Abstracts;

namespace TaskForge.Domain.Entities
{
    public class Label : BaseEntity<int>
    {
        public Guid ProjectId { get; set; }
        public string Name { get; set; } = default!;
        public string ColorHex { get; set; } = default!;
        public List<TaskLabel> TasksLabels { get; set; } = default!;
    }
}
