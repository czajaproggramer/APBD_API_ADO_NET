namespace APBD_06_Api_rezerwacje.DTOs;

public class ErrorResponseDto
{
    public string Message { get; set; }
    public int StatusCode { get; set; }

    public ErrorResponseDto(string msg, int code)
    {
        Message = msg;
        StatusCode = code;
    }
}