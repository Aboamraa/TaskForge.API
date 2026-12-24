using System;
using System.Collections.Generic;
using System.Text;
using TaskForge.Domain.Entities.Abstracts;

namespace TaskForge.Domain.Entities
{
    public class User : BaseEntity<Guid>
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public bool IsActive { get; set; }
        public List<Project> Projects { get; set; } = default!;
        public ProjectMember MemberAt { get; set; } = default!;
        public List<Task> UserTasks { get; set; } = default!;
        public List<TaskComment> UserComments { get; set; } = default!;
    }
}
