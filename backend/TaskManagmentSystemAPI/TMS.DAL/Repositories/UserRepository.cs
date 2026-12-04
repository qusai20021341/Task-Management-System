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
    public class UserRepository:IUserRepository
    {
        private readonly TMSDbContext _dbContext;
        public UserRepository(TMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _dbContext.Users.ToListAsync();
        }
        public async Task<User?> GetByIdAsync(int userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            return user;
        }
        public async Task<User?> GetByEmail(string email)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(user=>user.Email==email);
            return user;
        }

        public async Task<User> AddAsync(User user)
        {
             _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
            return user;
        }
        public async Task UpdateAsync(User user)
        {
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();
         
        }
        public async Task DeleteAsync(User user)
        {
            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<bool> ExistsAsync(string email)
        {
            bool isExists = await _dbContext.Users.AnyAsync(user => user.Email == email);
            return isExists;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(user => user.Username == username);
            return user;
        }

        public async Task<IEnumerable<User>> SearchByUsernameAsync(string username)
        {
            return await _dbContext.Users
                .Where(u => u.Username.Contains(username))
                .ToListAsync();
        }

    }
}
 