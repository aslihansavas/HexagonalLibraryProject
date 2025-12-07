namespace HexagonalLibraryProject.Application.CQRS.Results;

public class BaseCommandResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
}

