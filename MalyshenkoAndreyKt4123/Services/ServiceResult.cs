namespace MalyshenkoAndreyKt4123.Services;

// Expected business errors are returned to the controller; unexpected exceptions propagate.
public record ServiceResult<T>(T? Value, int Status, string? Error)
{
    public static ServiceResult<T> Success(T value, int status = 200) => new(value, status, null);
    public static ServiceResult<T> Failure(int status, string error) => new(default, status, error);
}
