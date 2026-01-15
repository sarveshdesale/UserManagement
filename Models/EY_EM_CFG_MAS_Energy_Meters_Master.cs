using System;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    public class EY_EM_CFG_MAS_Energy_Meters_Master
    {
        [JsonProperty("EECMEM_ID")]
        public long? EECMEM_ID { get; set; }

     
        [JsonProperty("EECMEM_MakeID")]
        public long? EECMEM_MakeID { get; set; }

     
        [JsonProperty("EECMEM_ParentID")]
        public long? EECMEM_ParentID { get; set; }

     
        [JsonProperty("EECMEM_ParentType")]
        [StringLength(100)]
        public string? EECMEM_ParentType { get; set; }

     
        [JsonProperty("EECMEM_SerialNumber")]
        [StringLength(100)]
        public string? EECMEM_SerialNumber { get; set; }

        [JsonProperty("EECMEM_InstallationDate")]
        public DateTime? EECMEM_InstallationDate { get; set; }

     
        [JsonProperty("EECMEM_Organisation_ID")]
        public int? EECMEM_Organisation_ID { get; set; }

     
        [JsonProperty("EECMEM_Location_ID")]
        public int? EECMEM_Location_ID { get; set; }

     
        [JsonProperty("EECMEM_Plant_ID")]
        public int? EECMEM_Plant_ID { get; set; }

     
        [JsonProperty("EECMEM_Area_ID")]
        public int? EECMEM_Area_ID { get; set; }

     
        [JsonProperty("EECMEM_Line_ID")]
        public int? EECMEM_Line_ID { get; set; }

     
        [JsonProperty("EECMEM_MachineID")]
        public long? EECMEM_MachineID { get; set; }

     
        [JsonProperty("EECMEM_Feeder_Type")]
        [StringLength(18)]
        public string? EECMEM_Feeder_Type { get; set; }

        [JsonProperty("EECMEM_Description")]
        [StringLength(200)]
        public string? EECMEM_Description { get; set; }

        [JsonProperty("EECMEM_Status")]
        public int? EECMEM_Status { get; set; }

        [JsonProperty("EECMEM_DeviceConnectionID")]
        public long? EECMEM_DeviceConnectionID { get; set; }

        [JsonProperty("EECMEM_CreatedAt")]
        public DateTime? EECMEM_CreatedAt { get; set; }

        [JsonProperty("EECMEM_UpdatedAt")]
        public DateTime? EECMEM_UpdatedAt { get; set; }

        [JsonProperty("EECMEM_UpdatedBy")]
        public long? EECMEM_UpdatedBy { get; set; }

     
        [JsonProperty("EECMEM_IsUsedForCalculation")]
        public bool? EECMEM_IsUsedForCalculation { get; set; }

     
        [JsonProperty("EECMEM_ShowInDashboardTable")]
        public bool? EECMEM_ShowInDashboardTable { get; set; }

     
        [JsonProperty("EECMEM_ShowInDashboardDetails")]
        public bool? EECMEM_ShowInDashboardDetails { get; set; }

    }
}
