namespace CarManager.Services;

public enum ServiceStatus
{
    Ok,
    NotFound,
    Invalid,
    Conflict
}

public class ServiceResult
{
    public ServiceStatus Status { get; protected init; }
    public string? Error { get; protected init; }
    public bool IsSuccess => Status == ServiceStatus.Ok;

    public static ServiceResult Ok() => new() { Status = ServiceStatus.Ok };
    public static ServiceResult NotFound(string error) => new() { Status = ServiceStatus.NotFound, Error = error };
    public static ServiceResult Invalid(string error) => new() { Status = ServiceStatus.Invalid, Error = error };
    public static ServiceResult Conflict(string error) => new() { Status = ServiceStatus.Conflict, Error = error };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private init; }

    public static ServiceResult<T> Ok(T data) => new() { Status = ServiceStatus.Ok, Data = data };
    public static new ServiceResult<T> NotFound(string error) => new() { Status = ServiceStatus.NotFound, Error = error };
    public static new ServiceResult<T> Invalid(string error) => new() { Status = ServiceStatus.Invalid, Error = error };
    public static new ServiceResult<T> Conflict(string error) => new() { Status = ServiceStatus.Conflict, Error = error };
}
