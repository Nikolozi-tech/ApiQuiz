using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetAllStudents()
    {
        var students = await _studentService.GetAllStudentsAsync();

        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Student>> GetStudentById(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);

        if (student is null)
        {
            return NotFound();
        }

        return Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<Student>> AddStudent(Student student)
    {
        try
        {
            var createdStudent = await _studentService.AddStudentAsync(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = createdStudent.Id },
                createdStudent);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateStudent(int id, Student student)
    {
        if (id != student.Id)
        {
            return BadRequest(new { message = "Route id must match the student id in the request body." });
        }

        try
        {
            var updatedStudent = await _studentService.UpdateStudentAsync(student);

            if (updatedStudent is null)
            {
                return NotFound();
            }

            return Ok(updatedStudent);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var deleted = await _studentService.DeleteStudentAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
