using RBACService.Models;

namespace RBACService.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetUsersAsync();
}
