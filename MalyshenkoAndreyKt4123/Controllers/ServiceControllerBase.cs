using Microsoft.AspNetCore.Mvc;
using MalyshenkoAndreyKt4123.Services;

namespace MalyshenkoAndreyKt4123.Controllers;

public abstract class ServiceControllerBase : ControllerBase
{
    protected ActionResult<T> ToActionResult<T>(ServiceResult<T> result) =>
        result.Error is null ? StatusCode(result.Status, result.Value) :
            StatusCode(result.Status, new ProblemDetails { Status = result.Status, Detail = result.Error });
}
