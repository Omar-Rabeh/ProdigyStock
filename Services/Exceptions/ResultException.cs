namespace Services.Exceptions;

public class ResultException(string error, string message , int statusCode) : Exception(message)
{
    public string Error  { get; set; } = error;
    public int StatusCode { get; set; } = statusCode;
}