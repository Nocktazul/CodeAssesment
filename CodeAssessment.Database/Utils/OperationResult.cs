namespace CodeAssessment.Database.Utils;

public class OperationResult()
{
    public required bool Success { get; set; }

    public string? Message { get; set; }

    public static OperationResult GetSuccess(string? message = null)
    {
        return new OperationResult()
        {
            Success = true,
            Message = message
        };
    }

    public static OperationResult GetFailure(string message)
    {
        return new OperationResult()
        {
            Success = false,
            Message = message
        };
    }
}

public class OperationResult<T> : OperationResult
{
    public T? Data { get; set; }

    public static OperationResult<T> GetSuccess(T data, string? message = null)
    {
        return new OperationResult<T>()
        {
            Success = true,
            Message = message,
            Data = data
        };
    }
    public static new OperationResult<T> GetFailure(string message)
    {
        return new OperationResult<T>()
        {
            Success = false,
            Message = message
        };
    }
}
