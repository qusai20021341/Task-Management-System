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
    public class CommentService:ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        public CommentService(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<CommentDto?> GetByIdAsync(int commentId)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId);
            if (comment == null)
                return null;
            return CommentMapper.ToCommentDto(comment);
        }

        public async Task<IEnumerable<CommentDto>> GetByTaskIdAsync(int taskId)
        {
            var taskComments = await _commentRepository.GetByTaskIdAsync(taskId);
            return taskComments.Select(CommentMapper.ToCommentDto);
        }
        public async Task<CommentDto> AddAsync(CreateCommentDto dto,int taskId,int userId)
        {
            var comment = CommentMapper.ToComment(dto,taskId,userId);
            await _commentRepository.AddAsync(comment);
            return CommentMapper.ToCommentDto(comment);
        }

        public async Task<ServiceResults> UpdateAsync(int commentId, UpdateCommentDto dto)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId);
            if (comment == null)
                return ServiceResults.NotFound;
            comment.Content = dto.Content;
            await _commentRepository.UpdateAsync(comment);
            return ServiceResults.Success;
        }
        public async Task<ServiceResults> DeleteAsync(int commentId)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId);
            if(comment == null)
                return ServiceResults.NotFound;
            await _commentRepository.DeleteAsync(comment);
            return ServiceResults.Success;
               

        }
    }
}
