using System;
using System.Collections.Generic;
using System.Text;
using TaskForge.Domain.Entities.Abstracts;

namespace TaskForge.Domain.Entities
{
    public class TaskLabel : BaseEntity<Guid>
    {
        public Guid TaskId { get; set; }
        public Task Task { get; set; } = default!;
        public Guid LabelId { get; set; }
        public Label Label { get; set; } = default!;
    }
}
