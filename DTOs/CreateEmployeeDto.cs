using System.ComponentModel.DataAnnotations;

public class CreateEmployeeDto
{
    [Required]
    public string Name { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public int DepartmentId { get; set; }
}