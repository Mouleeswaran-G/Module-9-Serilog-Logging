using Microsoft.AspNetCore.Mvc;
using StudentApiLogging.Models;

namespace StudentApiLogging.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ILogger<StudentsController> _logger;

    private static readonly List<Student> Students =
    [
        new() { Id = 1, Name = "Arun", Department = "Computer Science" },
        new() { Id = 2, Name = "Priya", Department = "Information Technology" },
        new() { Id = 3, Name = "Karthik", Department = "Electronics" }
    ];

    public StudentsController(ILogger<StudentsController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetAll()
    {
        _logger.LogInformation("All students were requested");
        return Ok(Students);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Student> GetById(int id)
    {
        try
        {
            Student? student = Students.FirstOrDefault(s => s.Id == id);

            if (student is null)
            {
                _logger.LogWarning("Student with ID {StudentId} was not found", id);
                return NotFound();
            }

            _logger.LogInformation(
                "Student {StudentId} was successfully retrieved", student.Id);

            return Ok(student);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception, "Unexpected error while retrieving student {StudentId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.");
        }
    }

    // Demonstration endpoint for the assignment's unexpected-error logging scenario.
    [HttpGet("test-error")]
    public IActionResult TestError()
    {
        try
        {
            throw new InvalidOperationException("Simulated unexpected operation failure.");
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unexpected error occurred in the test endpoint");
            return StatusCode(StatusCodes.Status500InternalServerError,
                "An unexpected error occurred. Check the application logs.");
        }
    }
}
