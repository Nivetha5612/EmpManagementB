using System.ComponentModel.DataAnnotations;

public class CreateTaskDto
{
    [Required]
    public string Title { get; set; }

    [Required]
    public string Description { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public int Status { get; set; }

    [Required]
    public DateTime DueDate { get; set; }
}