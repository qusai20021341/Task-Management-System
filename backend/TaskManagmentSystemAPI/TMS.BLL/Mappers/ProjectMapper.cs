using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Enums;
using TMS.DAL.Entities;
using TMS.DAL.Models;

namespace TMS.BLL.Mappers
{
    public class ProjectMapper
    {
        public static Project ToProject(CreateProjectDto dto,int teamId)
        {
            return new Project
            {
                TeamId = teamId,
                Name = dto.Name,
                Description = dto.Description,
                DueDate = dto.DueDate,
                CreatedAt = DateTime.UtcNow,
                Status = ProjectSatus.NotStarted.ToString()

            };
        }

        public static ProjectDto ToProjectDto(Project project)
        {
            return new ProjectDto
            {
                ProjectId=project.ProjectId,
                TeamId = project.TeamId,
                Name = project.Name,
                Description= project.Description,
                CreatedAt = project.CreatedAt,
                DueDate= project.DueDate,
                Status= Enum.Parse<ProjectSatus>(project.Status),


            };
        }

    
        public static ProjectDto ToProjectDto( ProjectWithStats project,ProjectSatus status)
        {
            return new ProjectDto
            {
                ProjectId = project.ProjectId,
                TeamId = project.TeamId,
                Name = project.Name,
                Description = project.Description,
                CreatedAt = project.CreatedAt,
                DueDate = project.DueDate,

                Status = status,

                TasksCount = project.TasksCount,
                CompletedTasksCount = project.CompletedTasksCount,
                ProgressPercentage = project.TasksCount == 0
                    ? 0
                    : (int)((double)project.CompletedTasksCount
                            / project.TasksCount * 100)
            };
        }
    }
}
