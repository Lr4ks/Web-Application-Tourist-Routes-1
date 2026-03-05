using diplom.Server.DTO;
using diplom.Server.Repositories;
using diplomServer.Models;

namespace diplom.Server.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> AddUserAsync(UserRegistrDto userDto)
        {
            var user = new User
            {
                FIO = userDto.FIO, 
                UserPassword = userDto.UserPassword, 
                UserEmail = userDto.UserEmail,
                UserPhone = userDto.UserPhone
            };

            await _userRepository.CreateAsync(user);
            return true;
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            return await _userRepository.GetByIdAsync(userId);
        }
        public async Task<bool> UpdateUserAsync(int userId, UserRegistrDto userDto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false; 
            }

            user.FIO = userDto.FIO;
            user.UserPassword = userDto.UserPassword; 
            user.UserEmail = userDto.UserEmail;
            user.UserPhone = userDto.UserPhone;


            await _userRepository.UpdateAsync(user);
            return true; 
        }
        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false; 
            }

            await _userRepository.DeleteAsync(userId);
            return true; 
        }
    }
}
