namespace Sifc.MailingSvc.Services;

public class EmailResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public Exception Exception { get; set; }
}
