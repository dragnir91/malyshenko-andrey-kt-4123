using Microsoft.AspNetCore.Mvc;
using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Services;

namespace MalyshenkoAndreyKt4123.Controllers;

[ApiController]
[Route("[controller]")]
public class StudentsController(IStudentService service) : ServiceControllerBase
{
    [HttpPost("filter")]
    public Task<StudentDto[]> GetStudents(StudentFilter filter, CancellationToken ct) => service.GetStudentsByGroupAsync(filter, ct);

    [HttpPost("getGrades")]
    public Task<StudentGradesDto[]> GetGrades(StudentGradesFilter filter, CancellationToken ct) =>
        service.GetGradesByNameAsync(filter.FullName, ct);

    [HttpPost]
    public async Task<ActionResult<StudentDto>> Create(StudentInput input, CancellationToken ct) => ToActionResult(await service.CreateAsync(input, ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentDto>> Update(int id, StudentInput input, CancellationToken ct) => ToActionResult(await service.UpdateAsync(id, input, ct));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<StudentDto>> Delete(int id, CancellationToken ct) => ToActionResult(await service.DeleteAsync(id, ct));
}
