namespace Application.Features.Students.Commands;

using Domain.Entities;
using Interfaces;

public class CreateStudent
{
    private readonly IStudentRepository _repository;

    public CreateStudent(IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task Execute(string fullName, string email)
    {
        var student = new Student { FullName = fullName, Email = email };
        await _repository.AddAsync(student);
    }
}
