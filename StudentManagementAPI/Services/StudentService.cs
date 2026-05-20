using StudentManagementAPI.Models;
using StudentManagementAPI.Repositories;

namespace StudentManagementAPI.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<IEnumerable<Student>> GetAllStudentsAsync()
    {
        return await _studentRepository.GetAllStudentsAsync();
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        return await _studentRepository.GetStudentByIdAsync(id);
    }

    public async Task<Student> AddStudentAsync(Student student)
    {
        ValidateStudent(student);

        return await _studentRepository.AddStudentAsync(student);
    }

    public async Task<Student?> UpdateStudentAsync(Student student)
    {
        ValidateStudent(student);

        return await _studentRepository.UpdateStudentAsync(student);
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        return await _studentRepository.DeleteStudentAsync(id);
    }

    private static void ValidateStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Name))
        {
            throw new ArgumentException("Student name cannot be empty.", nameof(student));
        }

        if (student.Age <= 0)
        {
            throw new ArgumentException("Student age must be greater than 0.", nameof(student));
        }

        if (string.IsNullOrWhiteSpace(student.Email) || !student.Email.Contains('@'))
        {
            throw new ArgumentException("Student email must contain '@'.", nameof(student));
        }
    }
}
