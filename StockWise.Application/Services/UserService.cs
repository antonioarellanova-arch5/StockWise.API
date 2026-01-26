using AutoMapper;
using StockWise.Application.DTOs.User;
using StockWise.Application.Exceptions;
using StockWise.Application.Interfaces;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;

namespace StockWise.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);  

            if(user == null)
            {
                throw new NotFoundException(nameof(User), id);
            }

            var userDto = _mapper.Map<UserDto>(user);

            return userDto;
        }

        public async Task<UserDto> UpdateUserAsync(int id, UserUpdateDto dto)
        {
            var existingUser = await _repository.GetByIdAsync(id);

            if (existingUser == null)
            {
                throw new NotFoundException(nameof(User), id);
            }

            _mapper.Map(dto, existingUser);

            existingUser.UpdatedAt = DateTime.UtcNow;

            _repository.Update(existingUser);
            await _repository.SaveChangesAsync();

            return _mapper.Map<UserDto>(existingUser);
        }

        public async Task DeleteUserAsync(int id)
        {
            var existingUser = await _repository.GetByIdAsync(id);

            if (existingUser == null)
            {
                throw new NotFoundException(nameof(User), id);
            }

            _repository.Delete(existingUser);

            await _repository.SaveChangesAsync();
        }
    }
}
