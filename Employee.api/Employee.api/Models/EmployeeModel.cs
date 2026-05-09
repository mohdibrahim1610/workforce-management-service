using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.api.Models
{
    [Table("employeeTbl")]

    public class EmployeeModel
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int employeeId { get; set; }
        [Required, MaxLength(50)]
        public string name { get; set; } = string.Empty;
        [Required, MaxLength(50)]
        public string contactNo { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string email { get; set; } = string.Empty;
        public string? phone { get; set; }
        [Required]
        public string city { get; set; } = string.Empty;
        [Required]
        public string state { get; set; } = string.Empty;
        [Required]
        public string pincode { get; set; } = string.Empty;
        public string? altContactNo { get; set; } = string.Empty;
        public string address { get; set; } = string.Empty;
        [Required]
        public int designationId { get; set; }
        [Required]
        public DateTime createdDate { get; set; }
        public DateTime modifiedDate { get; set; }
        public string? role { get; set; } = string.Empty;

    }


        public class LoginRequest
        {
            [Required]
            public string email { get; set; } = string.Empty;

            [Required]
            public string password { get; set; } = string.Empty;
        }
    

}
