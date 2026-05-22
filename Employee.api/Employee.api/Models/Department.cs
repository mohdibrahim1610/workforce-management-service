using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.api.Models
{
    [Table("departmentTbl")]
    public class Department
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int departmentId { get; set; }  // ← match DB column name

        public string departmentName { get; set; } = string.Empty; // ← not "Name"

        public bool isActive { get; set; }
    }
}