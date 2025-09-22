using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Models
{
    public class TaskModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; } = null;
        public TaskPriorityLevel TaskPriorityLevel { get; set; } = TaskPriorityLevel.Normal;
        public DateTime LastModifiedAt { get; set; } = DateTime.Now;
        public string LastModifiedBy { get; set; } = "System";

        public TaskModel(int id, string title, string description, DateTime dueDate, TaskPriorityLevel priority)
        {
            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            TaskPriorityLevel = priority;
        }

        public override string ToString()
        {
            return $"""
                Task ID: {Id}
                Title: {Title}
                Description: {Description}
                Due Date: {DueDate.ToShortDateString()}
                Is Completed: {IsCompleted}
                Created At: {CreatedAt.ToShortDateString()}
                Completed At: {(CompletedAt.HasValue ? CompletedAt.Value.ToShortDateString() : "Not completed yet")}
                Priority Level: {TaskPriorityLevel}
                """;
        }
    }
}
