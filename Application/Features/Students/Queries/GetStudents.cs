namespace Application.Features.Students.Queries;

using Domain.Entities;
using Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

public class GetStudents
{
    private readonly IStudentRepository _repository;

    public GetStudents(IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Student>> Execute()
    {
        return await _repository.GetAllAsync();
    }
}
