using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using TaskForge.Domain.Entities;

namespace TaskForge.Infrastructure.Data
{
    public class TaskForgeDbContext : DbContext
    {
        public TaskForgeDbContext(DbContextOptions<TaskForgeDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskForgeDbContext).Assembly);
        }

        public DbSet<TaskComment> Users { get; set; } = default!;
        public DbSet<TaskForge.Domain.Entities.Task> Tasks { get; set; } = default!;
        public DbSet<TaskForge.Domain.Entities.Label> Labels { get; set; } = default!;
        public DbSet<Project> Projects { get; set; } = default!;
        public DbSet<ProjectMember> ProjectsMembers { get; set; } = default!;
        public DbSet<TaskAssignments> TasksAssignments { get; set; } = default!;
        public DbSet<TaskComment> TasksComments { get; set; } = default!;
        public DbSet<TaskComment> TasksLabels { get; set; } = default!;

    }
}
