using Microsoft.AspNetCore.Mvc;
using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Services;

namespace MalyshenkoAndreyKt4123.Controllers;

[ApiController]
[Route("[controller]")]
public class GroupsController(IGroupService service) : ServiceControllerBase
{
    [HttpPost("filter")]
    public Task<GroupDto[]> GetGroups(GroupFilter filter, CancellationToken ct) => service.GetGroupsAsync(filter, ct);

    [HttpPost]
    public async Task<ActionResult<GroupDto>> Create(GroupInput input, CancellationToken ct) => ToActionResult(await service.CreateAsync(input, ct));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<GroupDto>> Update(int id, GroupInput input, CancellationToken ct) => ToActionResult(await service.UpdateAsync(id, input, ct));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<GroupDto>> Delete(int id, CancellationToken ct) => ToActionResult(await service.DeleteAsync(id, ct));
}
