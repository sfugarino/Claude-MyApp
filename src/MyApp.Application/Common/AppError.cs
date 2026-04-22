namespace MyApp.Application.Common;

public class AppError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    public AppError(string code, string message)
    {
        Code = code;
        Message = message;
    }

    public override string ToString() => $"{Code}: {Message}";
}