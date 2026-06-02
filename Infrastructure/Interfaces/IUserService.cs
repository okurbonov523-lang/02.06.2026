using Domain.DTO;

namespace Infrastructure.Interface;

public interface IUserService
{
    Task<List<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<bool> CreateUserAsync(CreateUserdto user);
    Task<bool> UpdateUserAsync(UpdateUserDto user);
    Task<bool> DeleteUserAsync(int id);
}