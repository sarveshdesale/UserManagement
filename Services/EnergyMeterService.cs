using Backend.DB;
using Backend.Models;

namespace Backend.Services
{
    public class EnergyMeterService
    {
        private readonly EnergyMeterRepository _repository;

        public EnergyMeterService(EnergyMeterRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EY_EM_CFG_MAS_Energy_Meters_Master>> GetAllEnergyMetersAsync()
        {
            return await _repository.GetAllEnergyMetersAsync();
        }

        public async Task<EY_EM_CFG_MAS_Energy_Meters_Master> GetSingleEnergyMeterAsync(long meterId)
        {
            return await _repository.GetSingleEnergyMeterAsync(meterId);
        }

        public async Task AddEnergyMeterAsync(EY_EM_CFG_MAS_Energy_Meters_Master meter)
        {
            await _repository.AddEnergyMeterAsync(meter);
        }

        public async Task UpdateEnergyMeterAsync(EY_EM_CFG_MAS_Energy_Meters_Master meter)
        {
            await _repository.UpdateEnergyMeterAsync(meter);
        }

        public async Task DeleteEnergyMeterAsync(long meterId)
        {
            await _repository.DeleteEnergyMeterAsync(meterId);
        }
    }
}