using Backend.Models;
using Kneo.Database;
using Kneo.Database.Adapter;

namespace Backend.DB
{
    public class UserMasterRepository
    {
        private readonly DBAdapter DBAdapter;

        public UserMasterRepository(DBAdapter DBAdapter)
        {
            this.DBAdapter = DBAdapter;
        }

        public async Task<List<EY_COM_MAS_User_Master>> GetAllUserMastersAsync()
        {
            IResponseList<EY_COM_MAS_User_Master> responseDictionary = DBAdapter.GetStoredProcedureResponseList<EY_COM_MAS_User_Master>("kn_User_Master_CRUD");
            responseDictionary.AddString("@Action", "SELECT_ALL");
            return await Task.FromResult(responseDictionary.Execute().GetList());
        }

        public async Task<EY_COM_MAS_User_Master> GetSingleUserMasterAsync(long userId)
        {
            IResponseList<EY_COM_MAS_User_Master> responseDictionary = DBAdapter.GetStoredProcedureResponseList<EY_COM_MAS_User_Master>("kn_User_Master_CRUD");
            responseDictionary.AddString("@Action", "SELECT");
            responseDictionary.AddLong("@ECMUM_ID", userId);
            return await Task.FromResult(responseDictionary.Execute().GetList().FirstOrDefault());
        }

        public async Task AddUserMasterAsync(EY_COM_MAS_User_Master user)
        {
            IResponseDictionary responseDictionary = DBAdapter.GetStoredProcedureResponseDictionary("kn_User_Master_CRUD");
            responseDictionary.AddString("@Action", "INSERT");
            responseDictionary.AddString("@ECMUM_UserName", user.ECMUM_UserName);
            responseDictionary.AddString("@ECMUM_Email", user.ECMUM_Email);
            responseDictionary.AddString("@ECMUM_Password", user.ECMUM_Password);
            responseDictionary.AddString("@ECMUM_RoleName", user.ECMUM_RoleName);
            responseDictionary.AddInt("@ECMUM_IsActive", (user.ECMUM_IsActive ?? false) ? 1 : 0);
            responseDictionary.AddLong("@ECMUM_CreatedBy", user.ECMUM_CreatedBy ?? 0);
            responseDictionary.AddLong("@ECMUM_UpdatedBy", user.ECMUM_UpdatedBy ?? 0);
            responseDictionary.AddString("@ECMUM_Remark", user.ECMUM_Remark);
            responseDictionary.AddInt("@ECMUM_DepartmentID", user.ECMUM_DepartmentID ?? 0);

            await Task.FromResult(responseDictionary.Execute());
        }

        public async Task UpdateUserMasterAsync(EY_COM_MAS_User_Master user)
        {
            IResponseDictionary responseDictionary = DBAdapter.GetStoredProcedureResponseDictionary("kn_User_Master_CRUD");
            responseDictionary.AddString("@Action", "UPDATE");
            responseDictionary.AddLong("@ECMUM_ID", user.ECMUM_ID ?? 0);
            responseDictionary.AddString("@ECMUM_UserName", user.ECMUM_UserName);
            responseDictionary.AddString("@ECMUM_Email", user.ECMUM_Email);
            responseDictionary.AddString("@ECMUM_Password", user.ECMUM_Password);
            responseDictionary.AddString("@ECMUM_RoleName", user.ECMUM_RoleName);
            responseDictionary.AddInt("@ECMUM_IsActive", (user.ECMUM_IsActive ?? false) ? 1 : 0);
            responseDictionary.AddLong("@ECMUM_UpdatedBy", user.ECMUM_UpdatedBy ?? 0);
            responseDictionary.AddString("@ECMUM_Remark", user.ECMUM_Remark);
            responseDictionary.AddInt("@ECMUM_DepartmentID", user.ECMUM_DepartmentID ?? 0);

            await Task.FromResult(responseDictionary.Execute());
        }

        public async Task DeleteUserMasterAsync(long userId)
        {
            IResponseDictionary responseDictionary = DBAdapter.GetStoredProcedureResponseDictionary("kn_User_Master_CRUD");
            responseDictionary.AddString("@Action", "DELETE");
            responseDictionary.AddLong("@ECMUM_ID", userId);
            await Task.FromResult(responseDictionary.Execute());
        }
    }
}
