using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Results;
using TMS.DAL.Entities;

namespace TMS.BLL.Services.Interfaces
{
    public interface ICommentService
    {
        Task<CommentDto?> GetByIdAsync(int commentId);
        Task<IEnumerable<CommentDto>> GetByTaskIdAsync(int taskId);
        Task<CommentDto> AddAsync(CreateCommentDto dto, int taskId, int userId);
        Task<ServiceResults> UpdateAsync(int commentId,UpdateCommentDto dto);
        Task<ServiceResults> DeleteAsync(int commentId);
    }
}
