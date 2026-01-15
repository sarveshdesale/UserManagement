using System;
using Newtonsoft.Json;

namespace Backend.Models
{
    public class Department
    {
        [JsonProperty("DepartmentId")]
        public int? DepartmentId { get; set; }

        [JsonProperty("DepartmentName")]
        public string? DepartmentName { get; set; }
    }
}
