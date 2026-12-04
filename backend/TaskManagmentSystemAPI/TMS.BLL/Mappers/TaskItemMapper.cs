using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Enums;
using TMS.DAL.Entities;

namespace TMS.BLL.Mappers
{
    public class TaskItemMapper
    {
        public static TaskItem ToTaskItem(CreateTaskItemDto dto,int projectId)
        {
            return new TaskItem
            {
                ProjectId =projectId,
                AssignedTo= dto.AssignedTo,
                Title = dto.Title,
                Description = dto.Description,
                Status=TaskItemStatus.Todo.ToString(),
                Priority=dto.Priority.ToString(),
                CreatedAt=DateTime.UtcNow,
                DueDate=dto.DueDate,
            };
        }

        public static TaskItemDto ToTaskItemDto(TaskItem taskItem)
        {
            return new TaskItemDto
            {
                TaskId = taskItem.TaskId,
                ProjectId = taskItem.ProjectId,
                AssignedTo = taskItem.AssignedTo,
                AssignedToName = taskItem.AssignedToNavigation.FirstName + " " + taskItem.AssignedToNavigation.LastName,
                Title = taskItem.Title,
                Description = taskItem.Description,
                Status = Enum.Parse<TaskItemStatus>(taskItem.Status),
                Priority = Enum.Parse<TaskItemPriority>(taskItem.Priority),
                CreatedAt = taskItem.CreatedAt,
                DueDate = taskItem.DueDate,
            };
        }
    }
}
