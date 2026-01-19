namespace Application.Features.Students.Interfaces;
using Domain.Entities;

public interface IStudentRepository
{
    Task AddAsync(Student student);
    Task<List<Student>> GetAllAsync();
}
