using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.DAL.Data;
using TMS.DAL.Entities;
using TMS.DAL.Repositories.Interfaces;

namespace TMS.DAL.Repositories
{
    public class CommentRepository:ICommentRepository
    {
        private readonly TMSDbContext _dbContext;
        public CommentRepository(TMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Comment?> GetByIdAsync(int commentId)
        {
            var comment = await _dbContext.Comments.FindAsync(commentId);
            return comment;
        }

        public async Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId)
        {
            var comments = await _dbContext.Comments.Where(comment => comment.TaskId == taskId).ToListAsync();
            return comments;
        }
        public async Task<Comment> AddAsync(Comment comment)
        {
            _dbContext.Comments.Add(comment);
            await _dbContext.SaveChangesAsync();
            return comment;
        }
        public async Task UpdateAsync(Comment comment)
        {
            _dbContext.Comments.Update(comment);
            await _dbContext.SaveChangesAsync();
        }
        public async Task DeleteAsync(Comment comment)
        {
            _dbContext.Comments.Remove(comment);
            await _dbContext.SaveChangesAsync();
        }
    }
}
