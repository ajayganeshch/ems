using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Api.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string FirstName { get; set; } = null!;
        [Required, StringLength(100)]
        public string LastName { get; set; } = null!;
        [Required, EmailAddress, StringLength(255)]
        public string Email { get; set; } = null!;
        [Phone, StringLength(50)]
        public string? Phone { get; set; }
        [StringLength(100)]
        public string? JobTitle { get; set; }
        [StringLength(100)]
        public string? Department { get; set; }
        [Column(TypeName = "date")]
        public DateTime? DateOfJoining { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Salary { get; set; }
    }
}