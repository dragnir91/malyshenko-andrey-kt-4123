using Microsoft.AspNetCore.Mvc;
using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Services;

namespace MalyshenkoAndreyKt4123.Controllers;

[ApiController]
[Route("[controller]")]
public class PerformanceController(IPerformanceService service) : ServiceControllerBase
{
    [HttpPost("grades/filter")]
    public Task<GradeDto[]> GetGrades(PerformanceFilter filter, CancellationToken ct) => service.GetGradesAsync(filter, ct);

    [HttpPost("credits/filter")]
    public Task<CreditDto[]> GetCredits(PerformanceFilter filter, CancellationToken ct) => service.GetCreditsAsync(filter, ct);

    [HttpPost("average")]
    public Task<AverageGradeDto> GetAverage(PerformanceFilter filter, CancellationToken ct) => service.GetAverageAsync(filter, ct);

    [HttpPost("grades")]
    public async Task<ActionResult<GradeDto>> SaveGrade(GradeInput input, CancellationToken ct) => ToActionResult(await service.SaveGradeAsync(input, ct));

    [HttpPost("credits")]
    public async Task<ActionResult<CreditDto>> SaveCredit(CreditInput input, CancellationToken ct) => ToActionResult(await service.SaveCreditAsync(input, ct));
}
