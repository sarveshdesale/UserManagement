using Backend.DB;
using Backend.Models;

namespace Backend.Services
{
    public class DepartmentMasterService
    {
        private readonly DepartmentMasterRepository _departmentMasterRepository;

        public DepartmentMasterService(DepartmentMasterRepository departmentMasterRepository)
        {
            _departmentMasterRepository = departmentMasterRepository;
        }

        public async Task<List<EY_COM_MAS_Department_Master>> GetAllDepartmentsAsync()
        {
            return await _departmentMasterRepository.GetAllDepartmentsAsync();
        }

        public async Task<EY_COM_MAS_Department_Master> GetSingleDepartmentAsync(int departmentId)
        {
            return await _departmentMasterRepository.GetSingleDepartmentAsync(departmentId);
        }

        public async Task AddDepartmentAsync(EY_COM_MAS_Department_Master department)
        {
            await _departmentMasterRepository.AddDepartmentAsync(department);
        }

        public async Task UpdateDepartmentAsync(EY_COM_MAS_Department_Master department)
        {
            await _departmentMasterRepository.UpdateDepartmentAsync(department);
        }

        public async Task DeleteDepartmentAsync(int departmentId)
        {
            await _departmentMasterRepository.DeleteDepartmentAsync(departmentId);
        }
    }
}
