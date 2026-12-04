using UserManagementApi.Models;

namespace UserManagementApi.Services;

public interface IUserService
{
    IEnumerable<UserDto> GetAll();
    UserDto? GetById(int id);
    (UserDto? User, string? Error) Create(CreateUserRequest request);
    (UserDto? User, string? Error, bool NotFound) Update(int id, UpdateUserRequest request);
    bool Delete(int id);
}