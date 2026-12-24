using System;
using System.Collections.Generic;
using System.Text;
using TaskForge.Domain.Entities.Abstracts;

namespace TaskForge.Domain.Entities
{
    public class ProjectMember : BaseEntity<Guid>
    {
        public Guid ProjectId { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
        public ProjectMemberRole ProjectRole { get; set; }
        public List<Project> WorkingOnProjects { get; set; }


    }

    public enum ProjectMemberRole
    {
        Admin = 0,
        Member = 1
    }
}


