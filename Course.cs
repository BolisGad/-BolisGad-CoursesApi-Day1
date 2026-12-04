using System.Text.Json.Serialization;

namespace CoursesApi.Models
{
    public class Course
    {
        public int ID { get; set; }
        public string? Crs_name { get; set; }   // nvarchar(50)
        public string? crs_desc { get; set; }   // nvarchar(150)
        public int? Duration { get; set; }

        public int? DepartmentID { get; set; }

        [JsonIgnore]
        public Department? Department { get; set; }
    }
}
