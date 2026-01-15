using Backend.Models;
using Kneo.Database;
using Kneo.Database.Adapter;

namespace Backend.DB
{
    public class DepartmentMasterRepository
    {
        private readonly DBAdapter DBAdapter;

        public DepartmentMasterRepository(DBAdapter DBAdapter)
        {
            this.DBAdapter = DBAdapter;
        }

        public async Task<List<EY_COM_MAS_Department_Master>> GetAllDepartmentsAsync()
        {
            IResponseList<EY_COM_MAS_Department_Master> responseDictionary = DBAdapter.GetStoredProcedureResponseList<EY_COM_MAS_Department_Master>("sp_Get_Departments");
            return await Task.FromResult(responseDictionary.Execute().GetList());
        }

        public async Task<EY_COM_MAS_Department_Master> GetSingleDepartmentAsync(int departmentId)
        {
            IResponseList<EY_COM_MAS_Department_Master> responseDictionary = DBAdapter.GetStoredProcedureResponseList<EY_COM_MAS_Department_Master>("kn_Department_Master_CRUD");
            responseDictionary.AddString("@Action", "SELECT");
            responseDictionary.AddInt("@ECMDM_ID", departmentId);
            return await Task.FromResult(responseDictionary.Execute().GetList().FirstOrDefault());
        }

        public async Task AddDepartmentAsync(EY_COM_MAS_Department_Master department)
        {
            IResponseDictionary responseDictionary = DBAdapter.GetStoredProcedureResponseDictionary("kn_Department_Master_CRUD");
            responseDictionary.AddString("@Action", "INSERT");
            responseDictionary.AddString("@ECMDM_DepartmentName", department.ECMDM_DepartmentName);
            responseDictionary.AddInt("@ECMDM_IsActive", (department.ECMDM_IsActive ?? true) ? 1 : 0);
            responseDictionary.AddLong("@ECMDM_CreatedBy", department.ECMDM_CreatedBy ?? 0);
            responseDictionary.AddLong("@ECMDM_UpdatedBy", department.ECMDM_UpdatedBy ?? 0);

            await Task.FromResult(responseDictionary.Execute());
        }

        public async Task UpdateDepartmentAsync(EY_COM_MAS_Department_Master department)
        {
            IResponseDictionary responseDictionary = DBAdapter.GetStoredProcedureResponseDictionary("kn_Department_Master_CRUD");
            responseDictionary.AddString("@Action", "UPDATE");
            responseDictionary.AddInt("@ECMDM_ID", department.ECMDM_ID ?? 0);
            responseDictionary.AddString("@ECMDM_DepartmentName", department.ECMDM_DepartmentName);
            responseDictionary.AddInt("@ECMDM_IsActive", (department.ECMDM_IsActive ?? true) ? 1 : 0);
            responseDictionary.AddLong("@ECMDM_UpdatedBy", department.ECMDM_UpdatedBy ?? 0);

            await Task.FromResult(responseDictionary.Execute());
        }

        public async Task DeleteDepartmentAsync(int departmentId)
        {
            IResponseDictionary responseDictionary = DBAdapter.GetStoredProcedureResponseDictionary("kn_Department_Master_CRUD");
            responseDictionary.AddString("@Action", "DELETE");
            responseDictionary.AddInt("@ECMDM_ID", departmentId);
            await Task.FromResult(responseDictionary.Execute());
        }
    }
}
