namespace AliArshadPro.ApplicationManager.Common.Models.Responses;

public class Response<T>
{
    public bool IsSuccess { get; set; }

    public string? Message { get; set; }

    public IEnumerable<string> Errors { get; set; } = null!;

    public T Result { get; set; } = default!;

    public static Response<T> Success(T result)
    {
        return new Response<T> { IsSuccess = true, Result = result };
    }

    public static Response<T> Success(T result, string message)
    {
        return new Response<T> { IsSuccess = true, Result = result, Message = message };
    }

    public static Response<T> Fail(string message)
    {
        return new Response<T> { IsSuccess = false, Message = message };
    }
}

public class Response
{
    public bool IsSuccess { get; set; }

    public string? Message { get; set; }

    public IEnumerable<string> Errors { get; set; } = null!;

    public static Response Success()
    {
        return new Response { IsSuccess = true };
    }

    public static Response Success(string message)
    {
        return new Response { Message = message, IsSuccess = true };
    }

    public static Response Fail(string message)
    {
        return new Response { IsSuccess = false, Message = message };
    }
}