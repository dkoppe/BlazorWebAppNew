using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorWebAppNew.Models
{
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required(ErrorMessage = "Full name is required")]
        [MaxLength(50)]
        public string? Fullname { get; set; }
        [Required(ErrorMessage = "Hire Date is required")]
        public DateTime? HireDate { get; set; }
        [Required(ErrorMessage = "Address is required")]
        [MaxLength(100)]
        public string? Address { get; set; }
        [Required(ErrorMessage = "Salary is required")]
        [Range(1000.00, 1000000.00, ErrorMessage = "Salary must be between 1,000.00 and 1,000,000.00")]
        public decimal? Salary { get; set; }
        [Required(ErrorMessage = "Information is required")]
        public string? Information { get; set; }
        public bool? HasDependents { get; set; }
        [Required(ErrorMessage = "Status is required")]
        [MaxLength(15)]
        public string? Status { get; set; }
    }
}
