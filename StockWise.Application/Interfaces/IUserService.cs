using StockWise.Application.DTOs.Catergory;
using StockWise.Application.DTOs.User;

namespace StockWise.Application.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto> GetUserByIdAsync(int id);
        Task DeleteUserAsync(int id);
        Task<UserDto> UpdateUserAsync(int id, UserUpdateDto dto);
    }
}
