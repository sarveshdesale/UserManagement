using Backend.Models;
using Kneo.Database;
using Kneo.Database.Adapter;

namespace Backend.DB
{
    public class EnergyMeterRepository
    {
        private readonly DBAdapter DBAdapter;

        public EnergyMeterRepository(DBAdapter DBAdapter)
        {
            this.DBAdapter = DBAdapter;
        }

        public async Task<List<EY_EM_CFG_MAS_Energy_Meters_Master>> GetAllEnergyMetersAsync()
        {
            IResponseList<EY_EM_CFG_MAS_Energy_Meters_Master> responseDictionary = DBAdapter.GetStoredProcedureResponseList<EY_EM_CFG_MAS_Energy_Meters_Master>("kn_Energy_Meters_Master_CRUD");
            responseDictionary.AddString("@Action", "SELECT_ALL");
            return await Task.FromResult(responseDictionary.Execute().GetList());
        }

        public async Task<EY_EM_CFG_MAS_Energy_Meters_Master> GetSingleEnergyMeterAsync(long meterId)
        {
            IResponseList<EY_EM_CFG_MAS_Energy_Meters_Master> responseDictionary = DBAdapter.GetStoredProcedureResponseList<EY_EM_CFG_MAS_Energy_Meters_Master>("kn_Energy_Meters_Master_CRUD");
            responseDictionary.AddString("@Action", "SELECT");
            responseDictionary.AddLong("@EECMEM_ID", meterId);
            return await Task.FromResult(responseDictionary.Execute().GetList()[0]);
        }

        public async Task AddEnergyMeterAsync(EY_EM_CFG_MAS_Energy_Meters_Master meter)
        {
            IResponseDictionary responseDictionary = DBAdapter.GetStoredProcedureResponseDictionary("kn_Energy_Meters_Master_CRUD");
            responseDictionary.AddString("@Action", "INSERT");
            responseDictionary.AddLong("@EECMEM_MakeID", meter.EECMEM_MakeID);
            responseDictionary.AddLong("@EECMEM_MachineID", meter.EECMEM_MachineID);
            responseDictionary.AddString("@EECMEM_SerialNumber", meter.EECMEM_SerialNumber);
            responseDictionary.AddDateTime("@EECMEM_InstallationDate", meter.EECMEM_InstallationDate);
            responseDictionary.AddLong("@EECMEM_ParentID", meter.EECMEM_ParentID);
            responseDictionary.AddString("@EECMEM_ParentType", meter.EECMEM_ParentType);
            responseDictionary.AddInt("@EECMEM_Organisation_ID", meter.EECMEM_Organisation_ID);
            responseDictionary.AddInt("@EECMEM_Location_ID", meter.EECMEM_Location_ID);
            responseDictionary.AddInt("@EECMEM_Plant_ID", meter.EECMEM_Plant_ID);
            responseDictionary.AddInt("@EECMEM_Area_ID", meter.EECMEM_Area_ID);
            responseDictionary.AddInt("@EECMEM_Line_ID", meter.EECMEM_Line_ID);
            responseDictionary.AddString("@EECMEM_Feeder_Type", meter.EECMEM_Feeder_Type);
            responseDictionary.AddInt("@EECMEM_Status", meter.EECMEM_Status);
            responseDictionary.AddLong("@EECMEM_DeviceConnectionID", meter.EECMEM_DeviceConnectionID);
            responseDictionary.AddDateTime("@EECMEM_CreatedAt", meter.EECMEM_CreatedAt);
            responseDictionary.AddDateTime("@EECMEM_UpdatedAt", meter.EECMEM_UpdatedAt);
            responseDictionary.AddLong("@EECMEM_UpdatedBy", meter.EECMEM_UpdatedBy);

            await Task.FromResult(responseDictionary.Execute());
        }

        public async Task UpdateEnergyMeterAsync(EY_EM_CFG_MAS_Energy_Meters_Master meter)
        {
            IResponseDictionary responseDictionary = DBAdapter.GetStoredProcedureResponseDictionary("kn_Energy_Meters_Master_CRUD");
            responseDictionary.AddString("@Action", "UPDATE");
            responseDictionary.AddLong("@EECMEM_ID", meter.EECMEM_ID);
            responseDictionary.AddLong("@EECMEM_MakeID", meter.EECMEM_MakeID);
            responseDictionary.AddLong("@EECMEM_MachineID", meter.EECMEM_MachineID);
            responseDictionary.AddString("@EECMEM_SerialNumber", meter.EECMEM_SerialNumber);
            responseDictionary.AddDateTime("@EECMEM_InstallationDate", meter.EECMEM_InstallationDate);
            responseDictionary.AddLong("@EECMEM_ParentID", meter.EECMEM_ParentID);
            responseDictionary.AddString("@EECMEM_ParentType", meter.EECMEM_ParentType);
            responseDictionary.AddInt("@EECMEM_Organisation_ID", meter.EECMEM_Organisation_ID);
            responseDictionary.AddInt("@EECMEM_Location_ID", meter.EECMEM_Location_ID);
            responseDictionary.AddInt("@EECMEM_Plant_ID", meter.EECMEM_Plant_ID);
            responseDictionary.AddInt("@EECMEM_Area_ID", meter.EECMEM_Area_ID);
            responseDictionary.AddInt("@EECMEM_Line_ID", meter.EECMEM_Line_ID);
            responseDictionary.AddString("@EECMEM_Feeder_Type", meter.EECMEM_Feeder_Type);
            responseDictionary.AddInt("@EECMEM_Status", meter.EECMEM_Status);
            responseDictionary.AddLong("@EECMEM_DeviceConnectionID", meter.EECMEM_DeviceConnectionID);
            responseDictionary.AddDateTime("@EECMEM_UpdatedAt", meter.EECMEM_UpdatedAt);
            responseDictionary.AddLong("@EECMEM_UpdatedBy", meter.EECMEM_UpdatedBy);

            await Task.FromResult(responseDictionary.Execute());
        }

        public async Task DeleteEnergyMeterAsync(long meterId)
        {
            IResponseDictionary responseDictionary = DBAdapter.GetStoredProcedureResponseDictionary("kn_Energy_Meters_Master_CRUD");
            responseDictionary.AddString("@Action", "DELETE");
            responseDictionary.AddLong("@EECMEM_ID", meterId);
            await Task.FromResult(responseDictionary.Execute());
        }
    }
}