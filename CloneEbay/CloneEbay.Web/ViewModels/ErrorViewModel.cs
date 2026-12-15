namespace CloneEbay.Web.ViewModels;

public class ErrorViewModel
{
    /// <summary>Correlation id: quote it to support, it finds the log lines of this request.</summary>
    public string? RequestId { get; set; }
    public int StatusCode { get; set; } = 500;
    public bool IsClientError => StatusCode >= 400 && StatusCode < 500;
    public string Title => IsClientError ? "There is a problem with the request" : "Something went wrong on our side";
    public string Message { get; set; } = "";
}
