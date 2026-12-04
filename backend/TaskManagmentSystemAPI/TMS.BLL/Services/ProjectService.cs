using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Enums;
using TMS.BLL.Mappers;
using TMS.BLL.Results;
using TMS.BLL.Services.Interfaces;
using TMS.DAL.Repositories.Interfaces;

namespace TMS.BLL.Services
{

    public class ProjectService:IProjectService
    {
        private ProjectSatus GetProjectStatus(int tasksCount,int completedTasksCount,DateTime? dueDate)
        {
            if (tasksCount > 0 && completedTasksCount == tasksCount)
                return ProjectSatus.Completed;

            if (dueDate.HasValue && dueDate.Value < DateTime.UtcNow.Date)
                return ProjectSatus.Overdue;

            if (completedTasksCount > 0)
                return ProjectSatus.InProgress;

            return ProjectSatus.NotStarted;
        }
        private readonly IProjectRepository _projectRepository;
        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }
        public async Task<ProjectDto?> GetByIdAsync(int projectId)
        {
            var project = await _projectRepository.GetByIdWithStatsAsync(projectId);

            if (project == null)
                return null;

            var status = GetProjectStatus(
                project.TasksCount,
                project.CompletedTasksCount,
                project.DueDate
            );

            return ProjectMapper.ToProjectDto(project, status);

        }

        public async Task<IEnumerable<ProjectDto>> GetByTeamId(int teamId)
        {
            var teamProjects = await _projectRepository.GetByTeamId(teamId);

            return teamProjects.Select(project =>
            {
                var status = GetProjectStatus(
                    project.TasksCount,
                    project.CompletedTasksCount,
                    project.DueDate
                );

                return ProjectMapper.ToProjectDto(project, status);
            });
        }

        public async Task<ProjectDto> AddAsync(int teamId,CreateProjectDto dto)
        {
            var project = ProjectMapper.ToProject(dto, teamId);
            await _projectRepository.AddAsync(project);
            return ProjectMapper.ToProjectDto(project);
        }

        public async Task<ServiceResults> UpdateAsync(int projectId,UpdateProjectDto dto)
        {
            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project == null)
                return ServiceResults.NotFound;
            project.Name = dto.Name;
            project.Description=dto.Description;
            project.DueDate = dto.DueDate;
            await _projectRepository.UpdateAsync(project);
            return ServiceResults.Success;

        }
        public async Task<ServiceResults> DeleteAsync(int projectId)
        {
            var project = await _projectRepository.GetByIdAsync(projectId);
            if(project == null)
                return ServiceResults.NotFound;
            await _projectRepository.DeleteAsync(project);
            return ServiceResults.Success;
        }
    }
}
