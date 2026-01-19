using Microsoft.AspNetCore.Mvc;
using Application.Features.Students.Commands;
using Application.Features.Students.Queries;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly CreateStudent _createStudent;
    private readonly GetStudents _getStudents;

    public StudentsController(CreateStudent createStudent, GetStudents getStudents)
    {
        _createStudent = createStudent;
        _getStudents = getStudents;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentRequest request)
    {
        await _createStudent.Execute(request.FullName, request.Email);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _getStudents.Execute();
        return Ok(students);
    }
}

public record CreateStudentRequest(string FullName, string Email);
