using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Xml.Linq;
using UserManagementAPI.Data;
using UserManagementAPI.DTOs;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService : IUserService

    {
        private readonly ApplicationDbContext _dbContext;

        public UserService(ApplicationDbContext dbContext)
        {
            _dbContext=dbContext;
            
        }
        public async Task<UserResponseDto> RegisterUserAsync(CreateUserDto dto)
        {
            var existingUser=await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
            if(existingUser != null)
            {
                throw new Exception("User with this email already exists.");
            }

            var user = new User()
            {
                Id=Guid.NewGuid(),
                Name= dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role=dto.Role,
            };

            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };

            //throw new NotImplementedException();
        }
    }
}
