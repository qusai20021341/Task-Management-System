using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Mappers;
using TMS.BLL.Results;
using TMS.BLL.Services.Interfaces;
using TMS.DAL.Repositories.Interfaces;

namespace TMS.BLL.Services
{
    public class TaskItemService:ITaskItemService
    {
        private readonly ITaskItemRepository _taskItemRepository;
        public TaskItemService(ITaskItemRepository taskItemRepository)
        {
            _taskItemRepository = taskItemRepository;
        }

        public async Task<TaskItemDto?> GetByIdAsync(int taskItemId)
        {
            var taskItem = await _taskItemRepository.GetByIdAsync(taskItemId);
            if (taskItem == null)
                return null;
            return TaskItemMapper.ToTaskItemDto(taskItem);
        }
        public async Task<IEnumerable<TaskItemDto>> GetByProjectIdAsync(int projectId)
        {
            var projectTasks = await _taskItemRepository.GetByProjectIdAsync(projectId);
            return projectTasks.Select(TaskItemMapper.ToTaskItemDto);
        }

        public async Task<IEnumerable<TaskItemDto>> GetByAssignedUserAsync(int userId)
        {
            var userTasks = await _taskItemRepository.GetByAssignedUserAsync(userId);
            return userTasks.Select(TaskItemMapper.ToTaskItemDto);

        }
        public async Task<TaskItemDto> AddAsync(int projectId,CreateTaskItemDto dto)
        {
            var taskItem = TaskItemMapper.ToTaskItem(dto, projectId);
            await _taskItemRepository.AddAsync(taskItem);
            return TaskItemMapper.ToTaskItemDto(taskItem);
        }
        public async Task<ServiceResults> UpdateAsync(int taskItemId, UpdateTaskItemDto dto)
        {
            var taskItem = await _taskItemRepository.GetByIdAsync(taskItemId);
            if (taskItem == null)
                return ServiceResults.NotFound;
            taskItem.AssignedTo = dto.AssignedTo;
            taskItem.Title=dto.Title;
            taskItem.Description=dto.Description;
            taskItem.Status=dto.Status.ToString();
            taskItem.Priority=dto.Priority.ToString();
            taskItem.DueDate=dto.DueDate;
            await _taskItemRepository.UpdateAsync(taskItem);
            return ServiceResults.Success;
        }
        public async Task<ServiceResults> DeleteAsync(int taskItemId)
        {
            var taskItem = await _taskItemRepository.GetByIdAsync(taskItemId);
            if (taskItem == null)
                return ServiceResults.NotFound;
            await _taskItemRepository.DeleteAsync(taskItem);
            return ServiceResults.Success;
        }

    }
}
