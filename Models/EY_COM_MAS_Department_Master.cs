using System;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    public class EY_COM_MAS_Department_Master
    {
        [JsonProperty("ECMDM_ID")]
        public int? ECMDM_ID { get; set; }

        [JsonProperty("ECMDM_DepartmentName")]
        [StringLength(100)]
        public string? ECMDM_DepartmentName { get; set; }

        [JsonProperty("ECMDM_IsActive")]
        public bool? ECMDM_IsActive { get; set; }

        [JsonProperty("ECMDM_CreatedBy")]
        public long? ECMDM_CreatedBy { get; set; }

        [JsonProperty("ECMDM_CreatedDate")]
        public DateTime? ECMDM_CreatedDate { get; set; }

        [JsonProperty("ECMDM_UpdatedBy")]
        public long? ECMDM_UpdatedBy { get; set; }

        [JsonProperty("ECMDM_UpdatedDate")]
        public DateTime? ECMDM_UpdatedDate { get; set; }
    }
}
