using Microsoft.AspNetCore.Mvc;
using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Services;

namespace MalyshenkoAndreyKt4123.Controllers;

[ApiController]
[Route("[controller]")]
public class SpecialitysController(ISpecialityService service) : ServiceControllerBase
{
    [HttpPost("filter")]
    public Task<SpecialityDto[]> GetSpecialitys(SpecialityFilter filter, CancellationToken ct) => service.GetAsync(filter, ct);

    [HttpPost]
    public async Task<ActionResult<SpecialityDto>> Create(SpecialityInput input, CancellationToken ct) => ToActionResult(await service.CreateAsync(input, ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SpecialityDto>> Update(int id, SpecialityInput input, CancellationToken ct) => ToActionResult(await service.UpdateAsync(id, input, ct));
}
