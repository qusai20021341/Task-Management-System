using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Results;

namespace TMS.BLL.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task<UserDto?> GetByEmail(string emmail);
        Task<UserDto?> GetByUsernameAsync(string username);
        Task<UserDto> AddAsync(CreateUserDto dto);
        Task<ServiceResults> UpdateAsync(int userId,UpdateUserDto dto);
        Task<ServiceResults> DeleteAsync(int id);
        Task<bool> ExistsAsync(string email);
        Task<IEnumerable<UserDto>> SearchByUsernameAsync(string username);
    }
}
