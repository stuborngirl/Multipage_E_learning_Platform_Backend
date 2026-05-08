using System.Threading.Tasks;
using AutoMapper;
using Multipage_elerning_platform_backend.DTOs;
using Multipage_elerning_platform_backend.Models;
using Multipage_elerning_platform_backend.Repositories.Interfaces;
using Multipage_elerning_platform_backend.Services.Interfaces;
using Multipage_elerning_platform_backend.Helpers;

namespace Multipage_elerning_platform_backend.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UserDto> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"User with id {id} not found");
            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> RegisterAsync(RegisterUserDto dto)
        {
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow
            };
            
            var createdUser = await _userRepository.CreateUserAsync(user);
            return _mapper.Map<UserDto>(createdUser);
        }

        public async Task UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"User with id {id} not found");
            
            user.FullName = dto.FullName;
            user.Email = dto.Email;
            
            await _userRepository.UpdateUserAsync(user);
        }

        public async Task DeleteAsync(int id)
        {
            await _userRepository.DeleteUserAsync(id);
        }
    }
}