using JobsApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace JobsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    // COMPONENT 1: Datos fijos escritos en el código. Todavía no hay base de datos.
    private static readonly List<Job> Jobs =
    [
        new Job
        {
            Id = 1, Title = "Senior React Developer", Type = "Full-Time",
            Description = "Buscamos un desarrollador front-end con experiencia en React.",
            Location = "Boston, MA", Salary = "$70K - $90K",
            Company = new Company { Name = "NovPak Solutions", ContactEmail = "contact@novpaksolutions.com", ContactPhone = "555-555-5555" }
        },
        new Job
        {
            Id = 2, Title = "Front-End Engineer (React & Redux)", Type = "Full-Time",
            Description = "Únete a nuestro equipo en Miami, FL.",
            Location = "Miami, FL", Salary = "$70K - $80K",
            Company = new Company { Name = "Vessor Solutions", ContactEmail = "contact@loremipsum.com", ContactPhone = "555-555-5555" }
        },
        new Job
        {
            Id = 3, Title = "React.js Dev", Type = "Part-Time",
            Description = "Proyectos interesantes en Brooklyn, NY.",
            Location = "Brooklyn, NY", Salary = "$60K - $70K",
            Company = new Company { Name = "Solar Cloud", ContactEmail = "contact@dolorsitmet.com", ContactPhone = "555-555-5555" }
        }
    ];

    // GET /api/jobs
    [HttpGet]
    public IActionResult GetAll()
    {
        // React lee la lista desde la propiedad "data"
        return Ok(new { data = Jobs });
    }

    // GET /api/jobs/1
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var job = Jobs.Find(j => j.Id == id);
        return job is null ? NotFound() : Ok(job);
    }
}