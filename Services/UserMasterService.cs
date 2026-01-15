using Backend.DB;
using Backend.Models;

namespace Backend.Services
{
    public class UserMasterService
    {
        private readonly UserMasterRepository _repository;

        public UserMasterService(UserMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EY_COM_MAS_User_Master>> GetAllUserMastersAsync()
        {
            return await _repository.GetAllUserMastersAsync();
        }

        public async Task<EY_COM_MAS_User_Master> GetSingleUserMasterAsync(long userId)
        {
            return await _repository.GetSingleUserMasterAsync(userId);
        }

        public async Task AddUserMasterAsync(EY_COM_MAS_User_Master user)
        {
            await _repository.AddUserMasterAsync(user);
        }

        public async Task UpdateUserMasterAsync(EY_COM_MAS_User_Master user)
        {
            await _repository.UpdateUserMasterAsync(user);
        }

        public async Task DeleteUserMasterAsync(long userId)
        {
            await _repository.DeleteUserMasterAsync(userId);
        }
    }
}
