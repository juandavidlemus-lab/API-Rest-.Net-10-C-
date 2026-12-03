namespace JobsApi.Models;
using System.ComponentModel.DataAnnotations;


public class Job
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = "";

    [Required]
    public string Type { get; set; } = ""; // Full-Time, Part-Time, Remote, Internship

    public string? Description { get; set; }

    [Required]
    public string Location { get; set; } = "";

    [Required]
    public string Salary { get; set; } = "";

    [Required]
    public Company Company { get; set; } = new();
}