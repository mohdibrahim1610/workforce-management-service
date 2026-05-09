using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.api.Models
{
    [Table("departmentTbl")]
    public class Department
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("departmentId")]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        [Column("departmentName")]
        public string Name { get; set; } = string.Empty;

        [Column("isActive")]
        public bool IsActive { get; set; }

        // If your controller needs a Description, add it here and add the column to DB or make it ignored.
        // public string? Description { get; set; }
    }
}