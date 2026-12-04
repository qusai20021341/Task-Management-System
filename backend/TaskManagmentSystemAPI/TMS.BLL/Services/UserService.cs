using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Services.Interfaces;
using TMS.DAL.Repositories.Interfaces;
using TMS.BLL.Mappers;
using TMS.BLL.Results;
namespace TMS.BLL.Services
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(UserMapper.ToUserDto);   
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user==null?null:UserMapper.ToUserDto(user);
        }

        public async Task<UserDto?> GetByUsernameAsync(string username)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            return user == null ? null : UserMapper.ToUserDto(user);
        }
        public async Task<UserDto?> GetByEmail(string email)
        {
            var user = await _userRepository.GetByEmail(email);
            return user == null ? null : UserMapper.ToUserDto(user);
        }
        public async Task<UserDto> AddAsync(CreateUserDto dto)
        {
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = UserMapper.ToUser(dto,passwordHash);
            await _userRepository.AddAsync(user);
            return UserMapper.ToUserDto(user);
        }
        public async Task<ServiceResults> UpdateAsync(int userId,UpdateUserDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user != null)
            {
                user.FirstName = dto.FirstName;
                user.LastName = dto.LastName;
                user.Email = dto.Email;

                await _userRepository.UpdateAsync(user);
                return ServiceResults.Success;
            }
            else
                return ServiceResults.NotFound;
        }

        public async Task<ServiceResults> DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if(user != null )
            {
                await _userRepository.DeleteAsync(user);
                return ServiceResults.Success;
            }else
                return ServiceResults.NotFound;
        }

        public async Task<bool> ExistsAsync(string email)
        {
            bool isExist= await _userRepository.ExistsAsync(email);
            return isExist;
        }

        public async Task<IEnumerable<UserDto>> SearchByUsernameAsync(string username)
        {
            var users = await _userRepository.SearchByUsernameAsync(username);
            return users.Select(UserMapper.ToUserDto);
        }

    }
}
