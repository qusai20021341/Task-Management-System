using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.DAL.Entities;

namespace TMS.DAL.Repositories.Interfaces
{
    public  interface ICommentRepository
    {
        Task<Comment?> GetByIdAsync(int commentId);
        Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId);
        Task<Comment> AddAsync(Comment comment);
        Task UpdateAsync(Comment comment);
        Task DeleteAsync(Comment comment);

    }
}
