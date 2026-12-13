using Microsoft.AspNetCore.Mvc;
using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Services;

namespace MalyshenkoAndreyKt4123.Controllers;

[ApiController]
[Route("[controller]")]
public class DisciplinesController(IDisciplineService service) : ServiceControllerBase
{
    [HttpPost("filter")]
    public Task<DisciplineDto[]> GetDisciplines(DisciplineFilter filter, CancellationToken ct) => service.GetDisciplinesAsync(filter, ct);

    [HttpPost]
    public async Task<ActionResult<DisciplineDto>> Create(DisciplineInput input, CancellationToken ct) => ToActionResult(await service.CreateAsync(input, ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DisciplineDto>> Update(int id, DisciplineInput input, CancellationToken ct) => ToActionResult(await service.UpdateAsync(id, input, ct));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<DisciplineDto>> Delete(int id, CancellationToken ct) => ToActionResult(await service.DeleteAsync(id, ct));
}
