using Backend.Models;
using Kneo.Database;
using Kneo.Database.Adapter;

namespace Backend.DB
{
    public class DepartmentRepository
    {
        private readonly DBAdapter DBAdapter;

        public DepartmentRepository(DBAdapter DBAdapter)
        {
            this.DBAdapter = DBAdapter;
        }

        public async Task<List<Department>> GetAllDepartmentsAsync()
        {
            IResponseList<Department> responseDictionary = DBAdapter.GetStoredProcedureResponseList<Department>("kn_Department_Master_CRUD");
            responseDictionary.AddString("@Action", "SELECT_ALL");
            return await Task.FromResult(responseDictionary.Execute().GetList());
        }

        public async Task AddDepartmentAsync(Department department)
        {
            IResponseDictionary responseDictionary = DBAdapter.GetStoredProcedureResponseDictionary("kn_Department_Master_CRUD");
            responseDictionary.AddString("@Action", "INSERT");
            responseDictionary.AddString("@DepartmentName", department.DepartmentName);
            // Removed extra params not present in the new simple table/SP



            await Task.FromResult(responseDictionary.Execute());
        }

        public async Task DeleteDepartmentAsync(int id)
        {
            IResponseDictionary responseDictionary = DBAdapter.GetStoredProcedureResponseDictionary("kn_Department_Master_CRUD");
            responseDictionary.AddString("@Action", "DELETE");
            responseDictionary.AddInt("@DepartmentId", id);

            await Task.FromResult(responseDictionary.Execute());
        }

    }
}
