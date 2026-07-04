using UserManagementAPI.DTOs;

namespace UserManagementAPI.Services
{
    public interface IUserService
    {
        Task<UserResponseDto> RegisterUserAsync(CreateUserDto dto);
    }
}
