using System;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    public class EY_COM_MAS_User_Master
    {
        [JsonProperty("ECMUM_ID")]
        public long? ECMUM_ID { get; set; }

        [JsonProperty("ECMUM_UserName")]
        [StringLength(100)]
        public string? ECMUM_UserName { get; set; }

        [JsonProperty("ECMUM_Email")]
        [StringLength(100)]
        public string? ECMUM_Email { get; set; }

        [JsonProperty("ECMUM_Password")]
        [StringLength(100)]
        public string? ECMUM_Password { get; set; }

        [JsonProperty("ECMUM_RoleName")]
        public string? ECMUM_RoleName { get; set; }

        [JsonProperty("ECMUM_IsActive")]
        public bool? ECMUM_IsActive { get; set; }

        [JsonProperty("ECMUM_CreatedBy")]
        public long? ECMUM_CreatedBy { get; set; }

        [JsonProperty("ECMUM_CreatedDate")]
        public DateTime? ECMUM_CreatedDate { get; set; }

        [JsonProperty("ECMUM_UpdatedBy")]
        public long? ECMUM_UpdatedBy { get; set; }

        [JsonProperty("ECMUM_UpdatedDate")]
        public DateTime? ECMUM_UpdatedDate { get; set; }


        [JsonProperty("ECMUM_Remark")]
        [StringLength(100)]
        public string? ECMUM_Remark { get; set; }

        [JsonProperty("ECMUM_DepartmentID")]
        public int? ECMUM_DepartmentID { get; set; }

        [JsonProperty("DepartmentName")]
        public string? DepartmentName { get; set; }
    }
}
