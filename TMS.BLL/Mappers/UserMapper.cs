using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.DAL.Entities;

namespace TMS.BLL.Mappers
{
    public class UserMapper
    {

       
        public static User ToUser(CreateUserDto dto,string passwordHash)
        {
            return new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash =passwordHash ,
                Role = "User",
                CreatedAt = DateTime.UtcNow
            };
        }
        public static UserDto ToUserDto(User user)
        {
            return new UserDto
            {
                UserId=user.UserId,
                FirstName=user.FirstName,
                LastName=user.LastName,
                Email=user.Email,
                Role=user.Role,
                CreatedAt=user.CreatedAt,

            };
        }
    }
}
