using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using TaskForge.Domain.Entities.Abstracts;

namespace TaskForge.Domain.Entities
{
    public class Project : BaseEntity<Guid>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public bool IsArchived { get; set; }
        public Guid CreatedById { get; set; } // FK => User
        public User CreatedBy { get; set; } = default!;
        public List<Task> Tasks { get; } = default!;
        public List<ProjectMember> ProjectMembers { get; set; } = default!;
        public List<Label> Labels { get; set; } = default!;
    }
}
