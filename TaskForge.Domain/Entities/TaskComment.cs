using System;
using System.Collections.Generic;
using System.Text;
using TaskForge.Domain.Entities.Abstracts;

namespace TaskForge.Domain.Entities
{
    public class TaskComment : BaseEntity<Guid>
    {
        public Guid TaskId { get; set; }
        public Task Task { get; set; } = default!;
        public string Body { get; set; } = default!;

    }
}
